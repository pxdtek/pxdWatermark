# pxd Watermark

**Stamp your logo on a photo, or on a whole folder of them.** A small Windows app: open a photo and a watermark image, drag the watermark where you want it, set its size, opacity and rotation, and save. The saved file keeps the photo's full resolution. Batch mode puts the same watermark in the same spot on every image in a folder.

<p align="center">
  <img src="docs/screenshots/main.png" width="720" alt="pxd Watermark: the dark pxd title bar, a sunset photo with a SAMPLE studio logo tilted in the bottom-right corner, the toolbar above, and the side panel with size, opacity and rotation sliders and a nine-spot position picker">
</p>

## Features

- **Four steps, shown at the top.** ① Photo › ② Watermark › ③ Place it › ④ Save, each with a tick once it's done. Drop a photo anywhere on the window (or a folder, or your logo once a photo is in).
- **No logo? Use text.** Switch the watermark to **Text** and type a line such as "© 2026 Your name" (white or black, one bold font). It's placed, sized, turned and batched just like a logo.
- **One photo | A whole folder.** In folder mode, pick (or drop) a folder: its first photo is shown to place the watermark on, then **Stamp all** does every image.
- **Open folder** after saving shows the saved file (or the `watermarked` folder) in Explorer.

- **Drag to place.** Grab the watermark and move it, or click anywhere on the photo to drop it there. A dashed outline shows where it is.
- **Size, opacity and rotation** sliders, with the value next to each.
- **Nine quick spots.** Corners, edge middles or the center, a small margin in from the edge (rotation is taken into account, so a tilted logo doesn't poke out).
- **Zoom** with the mouse wheel, centered on the mouse. **Fit to window** scales the preview to the window; **100%** shows real pixels.
- **Full-resolution output.** The preview is just a preview: saving redraws the watermark onto the original pixels, whatever the zoom.
- **Placement that fits any size.** Position and size are stored relative to the photo (the watermark's width is a share of the photo's width), so a batch of landscape, portrait and square photos all get the logo in the same place.
- **Batch.** Pick a folder and every JPEG, PNG, WebP, BMP and GIF in it is stamped into a `watermarked` subfolder. The originals are never changed, and the watermark file itself is skipped if it sits in the same folder. A batch can be stopped halfway.
- **Keeps the format.** JPEG stays JPEG, PNG stays PNG, WebP stays WebP; BMP and GIF are saved as PNG, so the file name always matches what's inside.
- **Phone photos come out upright.** The EXIF orientation is applied when a photo is opened.
- **Remembers** the last folders, the watermark you used last time, and your size, opacity, rotation and position, plus the window's size, position and maximized state.
- **Send feedback** from the toolbar: report a problem, ask a question or suggest an idea without leaving the app. You get a ticket number and a page to follow it, plus an answer by email if you leave an address. Diagnostic info (app version, system and its settings) is included only if you leave it ticked, and you can read it first.
- **One copy at a time.** Starting it again (or opening a photo with it) brings the open window to the front instead of starting a second copy.
- **Works with [pxd Toolkit](https://github.com/pxdtek/pxdToolkit):** same dark title bar as the other pxd apps, installed and kept up to date from there.

## Microsoft Store version

Being prepared for the Microsoft Store: free, with an optional one-time **Pro** add-on that adds new things (advanced text with fonts, outline, shadow and fields; a tiled pattern; presets; export for the web; a watch folder). Every feature here stays free. The Store build differs only where Store rules require it: the Store updates it (no self-update). It also appears in **Open with** for JPEG, PNG, WebP, BMP and GIF. Packaging: `packaging/build-msix.ps1`; listing and privacy policy: [`docs/store`](docs/store).

## Supported systems

| System | Status | Notes |
| --- | --- | --- |
| Windows 11, x64 | **Tested** | |
| Windows 10, x64 | Should work, untested | Nothing in the app is specific to Windows 11. |
| Windows on Arm | No download | May build from source with `-r win-arm64`; untested. |
| Linux, macOS | No download | Built with Avalonia, which runs there, but only Windows is built and tested. |

## Install (Windows)

**With [pxd Toolkit](https://github.com/pxdtek/pxdToolkit):** turn on pxd Watermark there and it is downloaded and kept up to date for you.

**By hand:**

1. Install the **[.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)** (x64) if you don't have it. The plain ".NET Runtime" is enough; the ".NET Desktop Runtime" includes it, so that works too.
2. Download **`pxdWatermark-1.2.2-win-x64.zip`** from **[the latest release](https://github.com/pxdtek/pxdWatermark/releases/latest)**.
3. Unzip it somewhere permanent, for example `%USERPROFILE%\Apps\pxdWatermark`.
4. Run `pxdWatermark.exe`. It doesn't need administrator rights.

Each time it starts, it checks for a newer release (at pxdtek.com, or GitHub when pxdtek.com can't be reached) and installs it into its own folder before opening (a few seconds at most; it just opens when offline). Set `PXD_NO_UPDATE=1` to turn that off.

The exe isn't code-signed, so SmartScreen may warn the first time: choose **More info → Run anyway**.

## How to use

1. Drop a photo on the window, or click **① Photo**.
2. Drop your logo on the photo, or click **② Watermark** (a PNG with a transparent background looks best). No logo? Click **Use text** and type your name.
3. Drag the watermark into place, or click one of the nine spots. Set **Size**, **Opacity** and **Rotation**.
4. **Save stamped image…** writes a copy at full size (named `<photo>_watermarked` by default). It won't overwrite the original photo.
5. For many photos: switch to **A whole folder**, pick the folder, place the watermark on the first photo shown, then **Stamp all**. The status line shows progress; **Open folder** shows where the copies went.

| Keys | What it does |
| --- | --- |
| <kbd>Ctrl</kbd> + <kbd>O</kbd> | Open a photo |
| <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>O</kbd> | Open a watermark |
| <kbd>Ctrl</kbd> + <kbd>S</kbd> | Save the stamped image |
| <kbd>Ctrl</kbd> + <kbd>0</kbd> | Fit to window |
| <kbd>Ctrl</kbd> + <kbd>1</kbd> | 100% |
| Mouse wheel | Zoom |

You can also start it with a photo: `pxdWatermark.exe "C:\Photos\beach.jpg"` (or use *Open with*).

## Settings file

Saved as JSON in `%APPDATA%\pxdWatermark\settings.json`: the last folders used for photos, watermarks, saving and batches, the last watermark file, `Size` (watermark width as a share of the photo's width, 0.02 to 1), `Opacity` (0 to 1), `Rotation` (degrees, -180 to 180), `CenterX` and `CenterY` (the watermark's center as a share of the photo's width and height) and `FitToWindow`. The window's size, position and maximized state are kept next to it in `windows.json`. Delete the files to go back to the defaults. Settings left by the app under its former name are moved here the first time it starts. The environment variable `PXDWM_DATA` points the app at another folder instead.

## Self-test

```bat
pxdWatermark.exe --self-test C:\Temp\pxdwm-test
```

Generates a made-up photo and logo in memory (no files of yours are read), stamps them one at a time and as a batch over three generated images (JPEG, PNG and WebP of different shapes), checks every output's size, format and that the watermark landed where it should, checks EXIF orientation handling and the settings file, and writes the results to `report.txt`. It also saves `window.png` and `window-empty.png`, pictures of the main window with its title bar, checks that the window's size, position and maximized state are saved and restored (and that a spot no longer on any screen is ignored), and that starting a second copy hands over to the first. Windows are drawn with Avalonia's headless renderer, so nothing appears on your screen. Exit code 0 means everything passed. Settings go to a `data` folder inside the test folder unless `PXDWM_DATA` is set.

## Uninstall

Delete the app folder and `%APPDATA%\pxdWatermark`.

## Build from source

Windows with the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0):

```bash
git clone https://github.com/pxdtek/pxdWatermark.git
cd pxdWatermark
dotnet run
dotnet publish -c Release -r win-x64 --self-contained false -p:DebugType=none -o publish/win-x64
```

The version comes from `<Version>` in `pxdWatermark.csproj`. For a copy that doesn't need the .NET Runtime installed, use `--self-contained true` (a bigger download).

The exe's icon is `Assets/pxdWatermark.ico`, drawn by the app itself: `pxdWatermark.exe --write-icon Assets\pxdWatermark.ico` (give a `.png` path for a 256 px PNG instead).

## Code layout

| Path | What's there |
| --- | --- |
| `Program.cs` | Start-up, `--write-icon` and `--self-test` |
| `pxdStandard.cs` | The pxd title bar and remembered window placement, shared by the pxd apps |
| `Migration.cs` | Moves settings kept under the app's former name (first start after the rename) |
| `SingleInstance.cs` | Hands a second start over to the running copy |
| `App.axaml(.cs)` | Theme and opening the main window |
| `Views/MainWindow.axaml(.cs)` | The window: toolbar, side panel, zoom, saving and batch |
| `Views/StampCanvas.cs` | The live preview and dragging the watermark |
| `Imaging/Stamper.cs` | Loading (with EXIF orientation), stamping and saving with Skia |
| `Imaging/Batch.cs` | Stamping a folder |
| `Services/AppSettings.cs` | Settings |
| `AppIcon.cs` | The app icon, drawn in code |
| `SelfTest.cs` | `--self-test` |
| `SelfTestUpdate.cs` | Self-test of updating before start (a made-up release on a local server, temp folders) |
| `docs/` | The icon and the screenshot in this file |

Built with [Avalonia](https://avaloniaui.net/) 12 and SkiaSharp on .NET 10.

## Support development

If pxd Watermark is useful to you, you can support further development:

[![Donate via PayPal](https://img.shields.io/badge/Donate-PayPal-blue.svg?style=for-the-badge&logo=paypal)](https://www.paypal.com/donate/?hosted_button_id=KQWZC2DC7Z7ZW)

## License

Open source and free to use under the MIT License.
