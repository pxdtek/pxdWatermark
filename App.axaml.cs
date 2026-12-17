using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using pxdWatermark.Imaging;
using pxdWatermark.Services;
using pxdWatermark.Views;

namespace pxdWatermark;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Styles.Add(pxdStandard.pxdChrome.Styles());   // caption-button hover colours of the pxd title bar
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
        {
            var settings = AppSettings.Load();
            var window = new MainWindow(settings);
            pxdStandard.pxdChrome.RememberPlacement(window, "main");
            // Store build only: the Pro add-on (pxdWatermark.Pro.dll) if it ships next to the exe.
            Extensions.ProLoader.Load(new Extensions.ProHost(window, settings));
            lifetime.MainWindow = window;

            var restoreTo = window.WindowState;
            window.PropertyChanged += (_, e) =>
            {
                if (e.Property == Avalonia.Controls.Window.WindowStateProperty && window.WindowState != Avalonia.Controls.WindowState.Minimized)
                    restoreTo = window.WindowState;
            };

            // Started again: open the photo it was given (if any) and bring this window to the front.
            var listener = SingleInstance.Listen(SingleInstance.Name(Program.AppId), args => Dispatcher.UIThread.Post(async () =>
            {
                if (window.WindowState == Avalonia.Controls.WindowState.Minimized)
                    window.WindowState = restoreTo;
                window.Activate();
                var next = args.FirstOrDefault(a => File.Exists(a) && Stamper.IsImage(a));
                if (next is not null)
                    await window.OpenPhoto(next);
            }));
            lifetime.Exit += (_, _) => listener.Dispose();

            // "Open with" / a photo dropped on the exe: open it straight away.
            var photo = lifetime.Args?.FirstOrDefault(a => File.Exists(a) && Stamper.IsImage(a));
            window.Opened += async (_, _) =>
            {
                await window.RestoreLastWatermark();
                if (photo is not null)
                    await window.OpenPhoto(photo);
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
