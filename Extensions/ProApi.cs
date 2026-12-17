using System.Reflection;
using Avalonia.Controls;
using pxdWatermark.Imaging;
using pxdWatermark.Services;
using pxdWatermark.Views;
using SkiaSharp;

namespace pxdWatermark.Extensions;

/// <summary>
/// An add-on that brings extra features. The public app has none; the Microsoft Store build ships
/// pxdWatermark.Pro.dll next to the exe, which is found and attached at start-up. Add-ons only add things: everything in
/// the public app works the same with or without one. Stamping hooks: <see cref="Stamper.Custom"/>,
/// <see cref="Stamper.BeforeSave"/>, <see cref="Stamper.Quality"/>, <see cref="Stamper.ForceExtension"/>.
/// </summary>
public interface IProModule
{
    /// <summary>Called once, on the UI thread, after the main window is built.</summary>
    void Attach(ProHost host);
}

/// <summary>What an add-on can use: the window, its side panel, the current photo, watermark and placement.</summary>
public sealed class ProHost
{
    private readonly MainWindow _w;

    internal ProHost(MainWindow w, AppSettings settings)
    {
        _w = w;
        Settings = settings;
    }

    public Window Window => _w;
    public AppSettings Settings { get; }

    /// <summary>The app's data folder (%APPDATA%\pxdWatermark).</summary>
    public string DataFolder => AppSettings.Folder;

    public bool IsPackaged => Platform.Packaged.IsPackaged;

    /// <summary>The photo on screen and its file (null when none).</summary>
    public (SKBitmap? Photo, string? Path) Photo => _w.CurrentPhoto;

    /// <summary>The watermark (a logo, or the rendered text) and its file (null for text).</summary>
    public (SKBitmap? Watermark, string? Path) Watermark => _w.CurrentWatermark;

    public Placement Placement => _w.CurrentPlacement;

    /// <summary>Uses <paramref name="watermark"/> as the watermark (e.g. advanced text rendered by the add-on).</summary>
    public void SetWatermark(SKBitmap watermark, string name, string info) => _w.SetCustomWatermark(watermark, name, info);

    /// <summary>Redraws the preview (after a stamping hook changed).</summary>
    public void RefreshPreview() => _w.RefreshOverlay();

    /// <summary>Adds a card to the side panel, under the watermark card.</summary>
    public void AddSideCard(Control card) => _w.AddSideCard(card);

    /// <summary>A control to the right of the step strip (e.g. a Presets menu).</summary>
    public void AddToolbar(Control c) => _w.AddToolbar(c);

    public void SetStatus(string text) => _w.SetStatus(text);

    /// <summary>The window handle (for the Store purchase dialog).</summary>
    public IntPtr Hwnd => _w.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;

    /// <summary>Raised when the photo, the watermark or the placement changes.</summary>
    public event Action? Changed
    {
        add => _w.StampChanged += value;
        remove => _w.StampChanged -= value;
    }
}

/// <summary>Finds pxdWatermark.Pro.dll next to the exe and attaches it. Never fails the app.</summary>
public static class ProLoader
{
    public const string FileName = "pxdWatermark.Pro.dll";

    public static List<IProModule> Loaded { get; } = new();
    public static string? Error { get; private set; }

    public static void Load(ProHost host, string? dir = null)
    {
        var path = Path.Combine(dir ?? AppContext.BaseDirectory, FileName);
        if (!File.Exists(path))
            return;
        try
        {
            var asm = Assembly.LoadFrom(path);
            foreach (var type in asm.GetExportedTypes().Where(t => typeof(IProModule).IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false }))
            {
                var module = (IProModule)Activator.CreateInstance(type)!;
                module.Attach(host);
                Loaded.Add(module);
            }
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }
    }
}
