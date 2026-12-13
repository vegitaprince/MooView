# MooView 2.0.4

- Use image format names in Explorer and refresh existing registrations at startup without changing the default app.

# MooView 2.0.3

- Fix overlapping batch renumbering (for example, 001/002/003 → 002/003/004) corrupting the in-memory file order and collapsing the selection. Map original paths once and commit the list/selection only after the disk rename succeeds.
- Preserve the current image, multi-page grouping and Shift-selection anchor; discard thumbnails whose filenames may now identify different images.
- Add filesystem and viewer regressions for increments/decrements, nonadjacent selection, digit-width boundaries, swaps, unchanged names and transaction rollback.

## 한국어

- 기존 파일 이름과 새 번호가 겹칠 때 목록 순서와 선택 항목이 잘못 갱신되는 문제를 수정했습니다. 예: 001·002·003 → 002·003·004.
- 현재 이미지와 여러 장 보기 위치, Shift 선택 기준을 유지하고 잘못된 썸네일이 남지 않도록 했습니다.
- 번호 증가·감소, 일부 파일 선택, 자리수 경계, 이름 교환, 변경 실패 시 복구를 포함한 회귀 테스트를 추가했습니다.

# MooView 2.0.2

- Replace filename pattern entry with Title, Separator (none / underscore / hyphen), Start number and Number of digits. Titles are literal text; no `{n}` syntax is needed.
- Keep live preview, session choices, original extensions, complete confirmation and transactional rename/collision checks. Empty titles produce number-only filenames.
- Verified the full viewer UI regression suite and focused rename cases, including all separator choices and literal braces in titles.

## 한국어

- 이름 바꾸기 입력을 제목·구분자·시작 번호·숫자 자리수로 정리했습니다.
- 언더바·하이픈·구분자 없음 중에서 선택하며, 제목을 비우면 번호만 붙습니다.
- 미리보기와 최종 확인, 확장자 유지, 중복 방지 기능을 유지합니다.

# MooView 2.0.1

- Added a batch rename dialog with configurable starting number and digit width (1–12), a live sample preview, and remembered choices within the current session.
- Keep the full confirmation, original extensions and transactional rename behavior. Reject invalid integers, sequence overflow and target name collisions; numbers longer than the chosen width are never truncated.
- Added focused numbering/UI/filesystem checks, including zero start, a 99→100 boundary, twelve-digit padding, collision prevention and byte-preserving rename.

## 한국어

- 이미지 이름 바꾸기에 시작 번호와 숫자 자리수 선택을 추가했습니다.
- 설정을 바꾸면 미리보기에 바로 반영됩니다. 시작 12, 5자리라면 `Image_00012`, `Image_00013`으로 번호가 붙습니다.
- 기존 확장자와 최종 확인 단계를 유지하며 잘못된 숫자나 이름 중복을 차단합니다.

# MooView 2.0.0

- Added native A/B sliding wipe comparison: drop an image onto the current image, or toggle Compare and select B. Empty viewers accept two images together.
- Shared fit/1:1/zoom/pan and minimap; A/B replacement/swap, RGB channel selection, color/B&W, A opacity and separate brightness/contrast; reset and full-resolution PNG/JPEG comparison export. Clipboard paste replaces B. Comparison pauses folder playback and keeps fullscreen chrome behavior.
- Added EXR scanline/tiled/multipart decoding with OpenEXR 3.4.18, named RGB layers and individual channels, ±10 EV exposure, optional sRGB display transfer, channel/part metadata and Unicode filenames. Deep-only images report a controlled unsupported-preview error.
- Added PSD/PSB merged-image previews using Magick.NET 14.17.1; no Photoshop layer editing.
- Bundled both decoders in installed/portable packages, registered new extensions with Open With, and embedded required licenses (right-click the eye logo).
- EXR/PSD pixel fixtures and comparison tests cover 12 EXR compression modes, HALF/FLOAT, multipart/tiled/offset windows, layer/channel selection, RGB filtering, opacity, export, drag entry, zoom/minimap, switching modes and the existing viewer/updater regressions.

## 한국어

- 현재 이미지에 다른 이미지를 드롭하거나 비교 아이콘을 눌러 A/B 슬라이드 비교를 시작합니다.
- 확대·이동 동기화, 미니맵, A/B 교체, RGB/흑백, 불투명도, 개별 밝기·대비 조절과 비교 이미지 저장을 제공합니다.
- EXR의 파트·레이어·채널 선택과 노출 조절을 추가했습니다. PSD/PSB는 저장된 합성 이미지를 엽니다.
- 설치형·포터블에 디코더를 포함하며, 기존 업데이트 방식을 유지합니다.

# MooView 1.9.2

- The editor starts with freehand drawing selected.
- Added a vector copy button beside Save and Ctrl+C to copy the complete edited image, including strokes, text and cropping, at document resolution. Bitmap and PNG clipboard formats support common paste targets and PNG transparency. Copying leaves the document editable and does not mark it saved.
- Added localized success/retry feedback. Text-entry dialogs retain normal text copying.

## 한국어

- 편집 모드 진입 시 자유 그리기가 기본으로 선택됩니다.
- 저장 옆 복사 아이콘과 Ctrl+C로 현재 편집 결과를 클립보드에 복사합니다. PNG 투명도를 보존하며 복사 후에도 편집과 저장 상태를 유지합니다.

# MooView 1.9.1

- Expanded window dragging from the top toolbar to all noninteractive UI backgrounds: left rail gaps, sidebar labels/empty list, footer filename/status, placeholder, and image letterboxing.
- Hit-test the actual displayed image rectangle, including zoom and scrolling, so file export and image panning remain available on the image. The minimap, controls, list rows/checks and sidebar divider keep their own interactions.
- Begin moving only after the system drag threshold; keep double-click maximize/restore, fullscreen behavior and introduction click dismissal.

## 한국어

- 상단뿐 아니라 버튼·입력 영역·실제 이미지 외의 빈 UI 공간을 드래그해 창을 이동할 수 있습니다.
- 이미지 주변 여백도 이동에 사용할 수 있으며, 이미지 드래그·확대 이동·파일 선택·슬라이더 동작은 유지합니다.
# MooView 1.9.0

- Portable updates now select verified manifest-bearing ZIPs and retain portable mode. Only declared program/runtime files are replaced; user images/settings/unrelated files remain intact. No installer, shortcuts or file-association registration is invoked by the portable updater.
- Added opt-in automatic download and apply on normal app exit, off by default. Packages, portable payloads and the independent helper are prepared while the app runs. Other windows are awaited without force closing. Automatic application does not restart the app; manual update-and-restart remains available.
- Revalidate the latest consent after all windows exit, so disabling the option also stops an already waiting helper. Windows shutdown/restart defers application. Folder-scoped preferences/pending state prevent cross-updates between separate copies; verified staging survives app restarts.
- Added ZIP traversal/link/duplicate/size/file-hash checks, same-volume backup transactions and rollback for replacement failures. Only unchanged obsolete files tracked by the previous manifest are removed.
- Packaging generates the payload manifest and portable marker automatically. The installer excludes/removes that marker and accepts the project version from the build script; release tag/version mismatches fail the build.

## 한국어

- 포터블은 ZIP으로 프로그램 파일만 교체하며 포터블로 유지합니다. 사진·설정·기타 사용자 파일은 보존합니다.
- 업데이트 창에서 자동 다운로드·종료 시 적용을 켤 수 있습니다. 기본은 꺼짐이며, 종료 후 적용해도 앱을 자동으로 다시 열지 않습니다.
- 다른 창이 남아 있으면 기다리고, 자동 업데이트를 끄거나 Windows가 종료 중이면 적용을 보류합니다. 수동 업데이트 및 다시 시작도 유지합니다.
- 1.8.0 이하 포터블은 이번 1.9.0 ZIP으로 한 번 교체해야 이후 포터블 업데이트가 가능합니다.
# MooView 1.8.0

- Replaced the top-left image/import lookalike with a vector eye logo. Clicking it opens a brief localized introduction. Any mouse button inside dismisses and consumes the click/release; Escape or clicking another application also closes it.
- Replaced drifting slideshow intervals with absolute deadlines and paint-driven image presentation, with a wake-up pulse for an idle visual tree. One group is committed per distinct render; stalls do not burst through or skip groups.
- Added immediate live FPS changes and measured/requested playback FPS in the status bar. File-list and metadata work is decoupled from per-frame image updates.
- Added shared in-flight bitmap/GIF decodes, lookahead across looping folders, and a bounded decoded-image cache. Repeated GIF navigation reuses decoded data.
- Small-image benchmark: 30-fps observed presentation improved from about 21.4 to 29.5 image changes/s on this PC with 543 160×120 images. Actual rates depend on hardware and files.

## 한국어

- 좌상단 눈 아이콘을 클릭하면 MooView 소개가 표시됩니다. 아무 곳이나 클릭하거나 Esc를 누르면 닫히며 뒤쪽 메뉴가 함께 실행되지 않습니다.
- 자동 재생의 타이머 지연과 파일 목록 갱신 부담을 줄이고, 이미지가 실제로 그려지는 시점에 맞춰 넘기도록 수정했습니다.
- 재생 중 FPS 변경을 즉시 반영하고, 하단에 실제 측정 FPS / 설정 FPS를 표시합니다. 큰 이미지에서 느려져도 이미지를 건너뛰지 않습니다.
# MooView 1.7.0

- Fixed clipped rail, toolbar and window-control icons by giving glyphs enough content space and including stroke widths inside their viewport.
- Separated dropdown labels/icons and arrows into dedicated columns, including the editable FPS field. Korean and English labels have room at narrow window widths.
- Replaced the green tint with neutral grayscale light/dark palettes across controls, checkerboards, minimaps, crop/selection overlays and the tone graph. Drawing colors remain available.
- Default to Windows app appearance and respond to system theme changes. Click the theme icon or press D for a remembered manual override; right-click the icon to follow Windows again. Legacy settings start in system mode.

## 한국어

- 왼쪽 메뉴·툴바·창 버튼의 아이콘 잘림을 수정하고 드롭다운 글자와 화살표 영역을 분리했습니다.
- UI의 녹색 기운을 제거하고 무채색 라이트·다크 테마로 바꿨습니다.
- 기본값은 Windows 앱 모드를 따릅니다. 테마 아이콘 클릭/D로 수동 전환하고, 우클릭으로 Windows 연동을 복원합니다. 직접 선택한 테마는 저장됩니다.
# MooView 1.6.0

- Added an icon-only update entry, startup update checks with a 12-hour interval, an opt-out preference, and manual checks. Fullscreen, inactive windows, and modal editing defer automatic notices.
- Added Korean/English release notes, download progress and cancellation. Only newer stable MooView GitHub installers with valid SHA-256 asset digests are accepted; failed or cancelled downloads cannot install.
- Update and restart uses a separate bundled helper, waits for the viewer to exit, installs into the existing folder without force-closing applications, and reopens the current image. Other MooView windows must be closed first.

## 한국어

- 왼쪽 하단 다운로드 화살표 아이콘에서 업데이트를 수동 확인하거나 시작 시 자동 확인을 켜고 끌 수 있습니다.
- 자동 확인은 12시간 간격이며 전체화면·편집 중에는 알림을 미룹니다. 업데이트를 누르면 다운로드와 SHA-256 검증 후 설치하고 현재 이미지로 다시 시작합니다.
- 1.5.0 이하 버전은 이번 설치 파일로 한 번 업데이트해야 합니다. 이후 버전부터 앱 안에서 업데이트할 수 있습니다.
# MooView 1.5.0

- Moved minimize/maximize/close onto the image toolbar row and removed the separate empty caption row. Blank toolbar space still drags the window.
- Added filenames to the bottom bar, including all visible filenames in multi-image views and a full-name tooltip.
- Added a draggable image timeline. Click or drag anywhere on its track to browse folder images. Seeking pauses slideshow playback, coalesces rapid requests, and keeps names/counters synchronized. Normal next/previous navigation still advances full image groups.
- Reworked icons as cached vector geometries with DPI-aware strokes and axis guidelines. Button borders, dropdown chevrons, checkboxes and slider thumbs use a consistent vector style. Grayscale text avoids RGB color fringing.

## 한국어

- 창 버튼을 메뉴와 같은 줄 우측으로 이동하고 별도의 빈 상단 줄을 제거했습니다.
- 하단 바에 파일명을 표시하며 여러 장 보기에서는 표시 중인 파일 이름을 함께 보여줍니다.
- 하단 탐색 슬라이더를 클릭하거나 드래그하면 폴더의 이미지를 바로 탐색합니다. 수동 탐색을 시작하면 자동 재생은 정지합니다.
- 아이콘의 벡터 도형, 선 굵기와 픽셀 정렬을 다듬고 버튼·체크박스·슬라이더 스타일을 통일했습니다.

# MooView 1.4.0

- Sharper UI: Per-Monitor V2 DPI awareness, layout pixel rounding, display text formatting, and removal of whole-container shadow effects.
- Resize the file sidebar by dragging its divider. The chosen width is remembered when hiding the panel, leaving fullscreen, and restarting.
- Integrated minimize, maximize/restore, and close controls replace the native main-window title bar. Drag the blank header to move; double-click it to maximize/restore. Native border resizing is retained.
- Multi-image navigation replaces an entire group at a time across wheel, keyboard, toolbar and slideshow. Partial first/last groups remain separate and do not mix images from the previous view.

## Included changes since the public 1.2.0 release

- Drag images and selected files to Explorer and other programs; refresh the viewer after source files move.
- A slider changes the file list into resizable thumbnails.
- Shift/Ctrl/Alt selection, click-to-deselect, and checkbox sweep selection.
- Six muted editor color swatches and a shared pen/eraser diameter slider.
- Direct text selection with move/resize/rotation handles; simplified editor controls.
- Crop confirmation immediately after selecting a rectangle.
- A repeat icon toggle replaces the slideshow loop checkbox.

## 한국어

- UI 전체를 흐리게 만들 수 있는 그림자 효과를 제거하고 화면 배율별 픽셀 정렬을 적용했습니다.
- 파일 탐색 패널과 이미지 영역 사이의 구분선을 끌어 패널 너비를 조절합니다. 너비는 다음 실행에도 유지됩니다.
- 메인 창 타이틀 바를 없애고 우상단에 최소화·최대화/복원·종료 버튼을 통합했습니다. 빈 상단을 드래그하면 창 이동, 더블클릭하면 최대화/복원합니다.
- 3장 보기의 1·2·3 다음은 4·5·6입니다. 마지막에 남은 장수만 표시하며 휠·키보드·버튼·자동 재생에 동일하게 적용됩니다.

The installer includes the .NET runtime. Binaries are not code-signed. GIF editing exports its first frame; saved images contain flattened layers. See README.md for the supported formats and other editing notes.
