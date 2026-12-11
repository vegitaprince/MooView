namespace MooView;

public partial class MainWindow
{
    internal async Task RenameFilesAsync(string[] sources, string[] destinations)
    {
        if (sources.Length != destinations.Length) throw new ArgumentException("Each source must have one destination.");
        var replacements = sources.Zip(destinations).ToDictionary(pair => pair.First, pair => pair.Second, StringComparer.OrdinalIgnoreCase);
        string RenamePath(string path) => replacements.TryGetValue(path, out var destination) ? destination : path;

        // Read each original path once: a destination can also be another source.
        var renamedFiles = files.Select(RenamePath).ToArray();
        var renamedSelection = selected.Select(RenamePath).Concat(destinations).ToArray();
        string? renamedAnchor = selectionAnchor == null ? null : RenamePath(selectionAnchor);

        // Commit the UI state only after the filesystem transaction succeeds.
        Imaging.Rename(sources, destinations);
        files.Clear(); files.AddRange(renamedFiles);
        selected.Clear(); selected.UnionWith(renamedSelection);
        selectionAnchor = renamedAnchor;
        // Reused names may refer to different pixels after renumbering.
        ResetImageLoading(); thumbnails.Clear(); RebuildList(); await RenderAsync();
    }
}
