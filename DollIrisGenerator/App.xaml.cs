using System.Windows;
using DollIrisGenerator.Services;

namespace DollIrisGenerator;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private SingleInstanceGuard? _singleInstance;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // One window only: a second copy would overwrite the first copy's favorites and presets (see SingleInstanceGuard).
        // A second launch brings the running window forward and exits before reading or writing anything.
        _singleInstance = SingleInstanceGuard.TryAcquire();
        if (_singleInstance == null)
        {
            Shutdown();
            return;
        }

        // The eyes on screen and in PNG / PDF are drawn by resvg.dll (inside the exe); say so at once if it
        // cannot be used (the preview then shows no eyes)
        if (!ResvgRasterizer.TryCheck(out string? error))
        {
            MessageBox.Show(
                "画像を描く部品 (resvg.dll) を読み込めませんでした。目のプレビューと、PNG・PDF の書き出しはできません。\n" +
                "アプリを入れ直してください。\n\n" + error,
                "resvg.dll を読み込めません", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        var window = new MainWindow();
        MainWindow = window;
        window.Show();

        _singleInstance.ListenForActivation(() => Dispatcher.BeginInvoke(BringMainWindowForward));
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _singleInstance?.Dispose();
        base.OnExit(e);
    }

    private void BringMainWindowForward()
    {
        if (MainWindow is not { } window) return;
        // SC_RESTORE returns a minimized window to maximized if it was maximized before
        if (window.WindowState == WindowState.Minimized) SystemCommands.RestoreWindow(window);
        window.Activate();
    }
}
