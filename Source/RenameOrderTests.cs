using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MooView;

internal static class RenameOrderTests
{
    internal static async Task Run(string dir, List<string> log)
    {
        var w = new MainWindow(true);
        T Field<T>(string name) => (T)typeof(MainWindow).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(w)!;
        object? Call(string name, params object[] args) => typeof(MainWindow).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(w, args);
        void Check(bool condition, string label) { if (!condition) throw new Exception("FAIL: " + label); log.Add("PASS: " + label); }
        byte Pixel(BitmapSource image) { var converted = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0); byte[] bytes = new byte[4]; converted.CopyPixels(new Int32Rect(0, 0, 1, 1), bytes, 4, 0); return bytes[0]; }
        async Task Exercise(string label, string[] names, int[] selection, RenameOptions options, string[] expectedNames, int pageSize = 1, bool swap = false, bool fail = false)
        {
            string folder = Path.Combine(dir, "rename-order-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            foreach (var (name, n) in names.Select((name, n) => (name, n)))
            {
                var bitmap = BitmapSource.Create(1, 1, 96, 96, PixelFormats.Bgra32, null, new byte[] { (byte)(n + 20), 0, 0, 255 }, 4); bitmap.Freeze();
                Imaging.Save(bitmap, Path.Combine(folder, name));
            }
            w.OpenPaths([folder]); w.PageCount.SelectedIndex = pageSize - 1; w.ImageSlider.Value = 1;
            await (Task)Call("RenderAsync", false)!;
            string[] before = Field<List<string>>("files").ToArray();
            byte[][] originalBytes = before.Select(File.ReadAllBytes).ToArray();
            var thumbnails = Field<Dictionary<string, BitmapSource>>("thumbnails");
            foreach (string path in before) thumbnails[path] = Imaging.Load(path);
            foreach (int n in selection) w.SelectBrowserPath(before[n], ModifierKeys.Control);
            int anchor = selection[^1], current = Field<int>("index"), offset = Field<int>("pageOffset");
            string[] sources = (string[])Call("Targets")!;
            string[] targets = swap ? sources.Reverse().ToArray() : Imaging.RenameNumberedTargets(sources, options.Title, options.Separator, options.Start, options.Digits);
            string[] expected = expectedNames.Select(name => Path.Combine(folder, name)).ToArray();
            if (fail) Directory.CreateDirectory(targets[^1]); // Force a failure after the disk transaction has already staged the sources.
            bool failed = false;
            try { await w.RenameFilesAsync(sources, targets); } catch (IOException) when (fail) { failed = true; }
            if (fail)
            {
                Check(failed && Field<List<string>>("files").SequenceEqual(before) && Field<HashSet<string>>("selected").SetEquals(sources), label + ": failed disk rename keeps list and selection unchanged");
                Check(before.Select((path, n) => File.ReadAllBytes(path).SequenceEqual(originalBytes[n])).All(value => value) && !Directory.GetFiles(folder, ".mooview-*.tmp").Any(), label + ": rollback restores original bytes and leaves no temporary files");
                Check(Field<int>("index") == current && Field<string>("selectionAnchor") == before[anchor], label + ": failure preserves current image and range anchor");
                return;
            }
            Check(Field<List<string>>("files").SequenceEqual(expected), label + ": viewer retains each image in its original list position");
            Check(expected.Distinct(StringComparer.OrdinalIgnoreCase).Count() == before.Length && expected.Select((path, n) => File.ReadAllBytes(path).SequenceEqual(originalBytes[n])).All(value => value), label + ": every original image appears exactly once with unchanged bytes");
            string[] selectedAfter = selection.Select(n => expected[n]).ToArray();
            Check(Field<HashSet<string>>("selected").SetEquals(selectedAfter) && ((string[])Call("Targets")!).SequenceEqual(expected.Where(path => selectedAfter.Contains(path))), label + ": selection and the next batch operation retain list order");
            Check(Field<int>("index") == current && Field<int>("pageOffset") == offset && w.Pages.Children.OfType<ImagePane>().First().FilePath == expected[current] && Pixel(w.Pages.Children.OfType<ImagePane>().First().CurrentBitmap!) == current + 20, label + ": current image and multi-page anchor retain their identity");
            Check(expected.Select((path, n) => !thumbnails.TryGetValue(path, out var bitmap) || Pixel(bitmap) == n + 20).All(value => value), label + ": reused filenames never display another image's cached thumbnail");
            Check(w.FileList.Items.Cast<ListBoxItem>().Select(row => (string)row.Tag).SequenceEqual(expected), label + ": browser rows agree with the viewer list");
            w.SelectBrowserPath(expected[^1], ModifierKeys.Shift);
            Check(Field<HashSet<string>>("selected").SetEquals(expected.Skip(anchor)), label + ": Shift selection follows the renamed anchor");
            w.ImageSlider.Value = 0; await (Task)Call("RenderAsync", false)!; Call("Move", 1); await (Task)Call("RenderAsync", false)!;
            Check(w.Pages.Children.OfType<ImagePane>().First().FilePath == expected[pageSize] && Pixel(w.Pages.Children.OfType<ImagePane>().First().CurrentBitmap!) == pageSize + 20, label + ": next page advances to the expected original image");
        }
        try
        {
            await Exercise("overlapping increment", ["Image_001.png", "Image_002.png", "Image_003.png"], [0, 1, 2], new("Image", "_", 2, 3), ["Image_002.png", "Image_003.png", "Image_004.png"], pageSize: 2);
            await Exercise("overlapping decrement", ["Image_001.png", "Image_002.png", "Image_003.png"], [0, 1, 2], new("Image", "_", 0, 3), ["Image_000.png", "Image_001.png", "Image_002.png"]);
            await Exercise("nonadjacent reverse-click selection", ["Image_000.png", "Image_001.png", "Image_002.png", "Image_003.png", "Image_008.png"], [3, 1], new("Image", "_", 3, 3), ["Image_000.png", "Image_003.png", "Image_002.png", "Image_004.png", "Image_008.png"]);
            await Exercise("digit-width boundary", ["Pic_98.png", "Pic_99.png", "Pic_100.png"], [0, 1, 2], new("Pic", "_", 99, 2), ["Pic_99.png", "Pic_100.png", "Pic_101.png"]);
            await Exercise("path swap", ["A.png", "B.png", "C.png"], [0, 1], RenameOptions.Default, ["B.png", "A.png", "C.png"], swap: true);
            await Exercise("unchanged names", ["Image_001.png", "Image_002.png", "Image_003.png"], [0, 1, 2], RenameOptions.Default, ["Image_001.png", "Image_002.png", "Image_003.png"]);
            await Exercise("transaction failure", ["Image_001.png", "Image_002.png", "Image_003.png"], [0, 1, 2], new("Blocked", "_", 1, 3), [], fail: true);
        }
        finally { w.Close(); }
    }
}
