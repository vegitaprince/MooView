# MooView

A compact Windows image viewer with an icon-only interface, Korean/English UI, animated GIF playback, multi-image layouts, and a small layered editor.

Windows 10/11 x64. [Download the portable ZIP](https://github.com/vegitaprince/MooView/releases/download/v2.0.3/MooView-Portable-2.0.3-x64.zip), extract the entire folder, and run `MooView.exe`. The package includes .NET and the image decoders.

## Batch rename numbering

Select files in the sidebar and click Rename. Enter a **Title**, choose **Separator** (none, underscore or hyphen), **Start number** (0 or greater), and **Number of digits** (1–12). No pattern syntax is needed. The preview updates as you type. For example, title `Final`, underscore, start 12 and 5 digits produces `Final_00012`, `Final_00013`, preserving each original extension. Leave the title empty for numbers only. Digit width is a minimum: 98, 99, 100 with width 2 never truncates a number. The dialog reuses your choices during the current app session; a new session starts with `Image`, underscore, 1 and 3 digits. Continue shows the complete confirmation before any files change. Invalid numbers, sequence overflow and existing/duplicate target names are rejected.

파일 이름 바꾸기는 제목 + 구분자(없음 / 언더바 / 하이픈) + 시작 번호 + 숫자 자리수(1~12자리)를 입력합니다. 예: 제목 Final, 언더바, 시작 12, 5자리 → `Final_00012`, `Final_00013`. 제목을 비우면 번호만 붙습니다. 미리보기와 최종 확인 후 적용하며 확장자는 유지합니다.

Renumbering preserves the current image order, selection and Shift-selection anchor even when new names overlap old names (001/002/003 → 002/003/004). The viewer list changes only after the disk rename succeeds. Run `MooView.exe --rename-test` from a writable build directory for the focused rename regressions; results are written to `rename-test.txt` next to the executable.

## A/B wipe comparison

Drop a second image onto the displayed image to enter comparison immediately, or click the split-image icon beside Edit (C) and choose image B. With an empty viewer, select two files in that dialog or drop two images together. Dropping files on the sidebar or outside the actual image retains ordinary file opening. The current image becomes A; a single dropped image becomes B. GIF comparison uses its first frame.

Drag the divider to reveal A on the left and B on the right. Wheel zooms around the pointer; drag the image to pan both together. Fit/fill/width/1:1 and the zoom minimap share the same transform. Left/right adjusts the divider by 1% (Shift: 10%); Home/End reveals one side completely. C or the compare toggle returns to browsing. Escape leaves fullscreen first, then leaves comparison. Slideshow and folder seeking pause while comparing.

Comparison controls open/replace A and B, swap them, toggle color/B&W, isolate or combine RGB channels, adjust A opacity, and adjust brightness/contrast separately for A and B. Brightness/contrast range from 0–200%, initially 100%. Reset restores those four adjustments. Ctrl+V pastes an image or image file as B while comparing. EXR sources expose their own part/layer/channel selectors. The bottom bar identifies both filenames.

The save icon exports PNG/JPEG at A's original pixel dimensions, including the divider position, A opacity, channels and tone adjustments. B is contained without stretching on A's canvas; uncovered areas are black. The divider and minimap are not burned in. Pan/zoom only affect inspection; export uses the complete canvas.

## EXR and Photoshop files

Open `.exr`, `.psd` and `.psb` directly, from the file dialog or by double-clicking after choosing MooView as the default for that extension.

EXR uses OpenEXR 3.4.18 and supports flat scanline/tiled files, multipart files, HALF/FLOAT/UINT channels and named layers. Choose the RGB layer or an individual grayscale channel from the layer selector; multipart names are included. The exposure slider ranges from −10 to +10 EV, with an optional sRGB display transfer. The information panel lists every part/channel, numeric type and sampling. Tiled files preview their base resolution. Deep sample data cannot be flattened by this viewer; choose a flat part when present. Data-window size and decode-memory limits return an error rather than allocating without bounds.

EXR preview assumes linear RGB with sRGB/Rec.709 primaries; it is a display preview, not an OCIO/ACES color-managed grading tool. NaN/negative values display black and highlights clip at display white. Exposure helps inspect HDR highlights. The source file and its HDR values are never changed; edits/conversions use the currently decoded display preview.

PSD/PSB opening uses the saved merged composite (including 8/16-bit documents). Photoshop layer editing/selection is not provided. A document saved without a compatible merged preview may not display as expected. Exported images are flattened. Third-party licenses are embedded in the program; right-click the eye logo to read them.

## Updates

Use the update icon near the bottom of the left rail. The update window identifies the current copy as **Installed** or **Portable** and selects the matching stable release asset. **Check now** is always available. Automatic checks are enabled by default, run on startup when due, and are revisited while the app remains open (at most one network check per 12 hours).

**Automatically download updates and apply on app exit** is off by default. When enabled, MooView downloads the portable ZIP for a portable copy, verifies its GitHub SHA-256 digest, and prepares an independent update helper while you keep using the app. It applies only after a normal app exit and after all other MooView processes in the same folder have exited. It does not force-close windows or restart the app. Windows shutdown/restart defers application to a later normal exit. Turning the option off also prevents an already staged update from applying automatically, including when a helper is waiting for another window. Failed/cancelled/incomplete downloads never become pending updates.

Manual **Update and restart** remains available. Save edits and close other MooView windows first. A verified staged update is reused and the current image is reopened after a manual update. Automatic download progress does not interrupt fullscreen or editing with a dialog.

Portable updates stay portable: they use a manifest-bearing ZIP, replace only known program/runtime files, preserve images/settings/unrelated files in the same folder, and create no installer/uninstaller or file associations. Manifest paths, ZIP links/duplicates/expanded size, file lengths and individual SHA-256 digests are checked. Replacements use a backup transaction; ordinary file replacement errors restore the prior program files. Unchanged obsolete files tracked by the prior manifest can be removed; unrelated files are retained. The target folder must remain present and writable.

**Migration:** If you have an installed copy or portable version 1.8.0 or earlier, extract the current portable ZIP into a new writable folder and launch MooView from there. Portable versions 1.9.0 and later can use the in-app updater.

Preferences, available-release metadata and verified pending handoffs are scoped to the application folder under `%LOCALAPPDATA%\MooView`. This keeps copies in separate folders from inheriting each other's consent or packages. Existing viewer settings keep their existing location. Packages/helpers/logs are cached under `Updates` for retries and troubleshooting; interrupted Windows shutdown leaves the update pending. No GitHub login or token is required.

Distribution builds use `--package-portable` to create `MooView.files.json` plus a portable marker and an archive containing exactly the declared payload. Attach the portable ZIP to the matching stable release with its GitHub asset digest. The build checks tag/project-version consistency. SHA-256 detects damaged downloads; it does not replace publisher code signing.

## Moving the window

Drag any noninteractive UI background, including the left rail gaps, sidebar labels/empty file list, bottom-bar filenames/status, and the space around a fitted image. A normal click stays a click until the Windows drag threshold is crossed. Double-click a draggable area to maximize/restore. Buttons, inputs, dropdowns, sliders, scrollbars, the sidebar divider, file rows/checkboxes, the displayed image and zoom minimap retain their normal gestures. Fullscreen never starts a window move. The introduction still dismisses on click.

## Appearance

The interface uses neutral gray light/dark palettes. On first launch, including migration from older preferences, it follows Windows **app** light/dark mode and updates when Windows changes. Click the theme icon (or press D) to choose the opposite theme; that manual choice is remembered across restarts. Right-click the theme icon to resume following Windows. This does not change Windows settings. Drawing swatches remain colored so you can edit in color.

Rail and toolbar buttons reserve space for their complete vector glyphs. Dropdowns keep content and the arrow in separate columns, including the editable FPS field, so localized labels and arrows do not overlap.

## About and slideshow

Click the eye logo at the top left for a brief introduction. Click anywhere inside the app to dismiss it; that click is consumed so it does not trigger a menu or image gesture behind the card. Escape or activating another application also dismisses it. Korean/English and the current theme apply to the card.

Slideshow pacing uses absolute elapsed-time deadlines, requests a paint when due, and commits at most one image group per distinct WPF render. The rate can be changed during playback (0.1–30 fps). The status bar shows measured image commits / requested fps; changing the rate resets that measurement window. Hardware, image decoding and display refresh may limit presentation speed. Slow frames never cause bursts that skip image groups.

A bounded 192 MiB/256-entry decoded image cache (plus currently displayed images) shares in-flight reads, preloads upcoming images across loop boundaries, and reuses GIF data. File-list/metadata updates are decoupled from image presentation. Manual seeking pauses playback. A local benchmark with 543 small 160×120 images improved observed 30-fps presentation from about 21.4 to 29.5 image changes per second; these are measurements on this PC, not a guarantee for all images/devices.

## Features

- Window controls share the image toolbar row; no separate caption row.
- Bottom-bar filenames and a draggable image timeline. Click/drag the track to browse directly; manual seeking pauses slideshow playback.
- Cached vector icons, DPI-aware strokes, grayscale text, and consistent vector buttons/checkboxes/sliders.


- Crisp UI: Per-Monitor V2 DPI awareness, pixel-aligned layout and display text formatting; no shadow effects rasterizing whole controls.
- Drag the divider beside the file sidebar to resize it. Its width is saved between sessions.
- Integrated minimize/maximize/close buttons. Drag the blank header to move; double-click it to maximize/restore. Native edge resizing remains available.
- Multi-image navigation advances the complete visible group with no overlapping images. The last group shows only remaining images. This applies to wheel, keyboard, toolbar and slideshow.


- Drag the displayed image or selected sidebar files to Explorer and other programs. When zoomed in, Ctrl+drag exports the file; ordinary drag pans the image. The destination decides whether to copy or move; Ctrl/Shift follow its drop behavior. MooView refreshes after files move out.
- Drag the sidebar size slider from compact filenames to small or large thumbnails. Shift selects a range, Ctrl toggles individual files, Alt clears a file, and clicking a selected file again clears it after mouse release. Sweep the checkboxes to select or clear a range.
- The editor opens with freehand drawing selected. The copy icon beside Save or Ctrl+C copies the full current edit at document resolution, with strokes/text/cropping included. Bitmap and PNG clipboard formats are provided; PNG preserves transparency. Copying keeps unsaved edits intact. Text dialogs retain normal text copy.
- The editor has six muted color swatches and a shared pen/eraser diameter slider. Select text directly and use its handles to resize/rotate. Drawing a crop rectangle asks for confirmation immediately.
- Click the repeat icon to turn slideshow looping on or off.

- Wheel / Space image navigation; middle-click or F11 fullscreen, Esc to exit.
- Fullscreen controls stay hidden during keyboard navigation and appear when the mouse moves near the top edge.
- One to four images, horizontal / grid / vertical layouts, fit / fill / width / custom zoom, and a zoom minimap.
- Light and dark palettes; transparency checkerboard or automatic theme background.
- GIF frame timing, repeat counts, transparency and disposal handling, pause/resume.
- EXIF view/copy, batch conversion, and rename preview with collision checks.
- Text objects with selection, dragging, resizing, rotation, content editing and deletion. Drawing with a point eraser and undo/redo.
- Crop, image rotation/flip, levels and RGB curves.
- Korean / English toggle in the lower left rail. The file sidebar is hidden by default; Tab toggles it.

## Default image app

Use the settings icon in MooView, or right-click an image → Open with → Choose another app → MooView → Always. Windows controls the final default selection per extension.

## Editing notes

Text and strokes stay editable during the open editor session, including after saving. Exported image files contain flattened pixels; they do not store editable layers. GIF editing/conversion uses its first frame; TIFF uses its first page. Export formats: PNG, JPEG, BMP, TIFF and GIF. EXIF/ICC metadata is not copied to edited/exported images. JPEG alpha is composited over white. WebP requires a compatible Windows WIC codec. RAW and archives are not supported. Slideshow supports a target rate up to 30 fps; actual speed depends on decoding and hardware.

## Build

Install .NET 10 SDK, Visual Studio desktop C++ build tools (MSVC/x64 and CMake 3.24+) and Inno Setup 6, then run:

```powershell
./build.ps1
```

The build first compiles `MooViewExr.dll` from pinned OpenEXR source and restores Magick.NET 14.17.1. The native bridge statically links its dependencies and MSVC runtime. `./build-native.ps1` builds only that component. Run tests with `MooView.exe --ui-test`; `--advanced-test` runs EXR/PSD/comparison checks alone. Fixtures can be regenerated with the native `ExrFixtures` tool. Test files are created beside the executable. Build outputs are under `artifacts/`.

## 한국어

[포터블 ZIP](https://github.com/vegitaprince/MooView/releases/download/v2.0.1/MooView-Portable-2.0.1-x64.zip) 전체를 풀고 `MooView.exe`를 실행하세요. .NET 런타임이 포함되어 있습니다. 왼쪽 아래 언어 아이콘으로 한영 전환, Tab으로 파일 목록 표시/숨김, 휠 클릭으로 전체화면을 전환합니다.

텍스트를 추가한 뒤 선택 도구로 클릭하면 이동할 수 있습니다. 모서리 사각형은 크기, 위쪽 원은 회전을 조절합니다. 더블클릭으로 내용을 수정하고 Delete로 삭제할 수 있습니다. 지우개는 그린 선의 일부만 지우며 원본 이미지를 변경하지 않습니다.

The current binaries are not code-signed. A publisher signing certificate is not included in this project.
