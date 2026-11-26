using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using Vidtuber.Core;

namespace Vidtuber;

public partial class App : Application
{
    public static AppSettings Settings { get; private set; } = new();

    private const uint SemFailCriticalErrors = 0x0001;
    private const uint SemNoOpenFileErrorBox = 0x8000;

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint uMode);

    protected override void OnStartup(StartupEventArgs e)
    {
        // No "System Error - xxx.dll was not found" message boxes: the error mode is
        // inherited by yt-dlp and by the ffmpeg it starts (the original app behaves the same).
        SetErrorMode(SetErrorMode(0) | SemFailCriticalErrors | SemNoOpenFileErrorBox);

        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;
        Loc.Init(Loc.Default);

        try
        {
            AppPaths.EnsureDirectories();
            Settings = AppSettings.Load(AppPaths.ConfFile);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(Loc.F("err.settings_load", ex.Message), Loc.T("app.error_title"),
                MessageBoxButton.OK, MessageBoxImage.Error);
            Settings = new AppSettings { DirDownload = AppPaths.DefaultDownloadDir };
        }

        Loc.Init(Settings.LocaleName);

        foreach (var arg in e.Args)
        {
            if (arg is "--auto-exit" or "-ae") Settings.AutoExit = true;
        }

        Executables.AutoDetect(Settings);
        if (!File.Exists(AppPaths.ConfFile)) SaveSettings(); // first run: create settings.json

        var main = new MainWindow();
        MainWindow = main;
        main.Show();
    }

    public static void SaveSettings()
    {
        try
        {
            Settings.Save(AppPaths.ConfFile);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(Loc.F("err.settings_save", ex.Message), Loc.T("app.error_title"),
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Starts a new instance of the program (used after a language change).</summary>
    public static void StartNewInstance()
    {
        var exe = Environment.ProcessPath;
        if (exe is null) return;
        Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = AppPaths.AppDir });
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            LogFile.Error(Path.Combine(AppPaths.LogDir, "Vidtuber.log"), $"UNHANDLED: {e.Exception}");
        }
        catch (IOException) { }

        MessageBox.Show(Loc.F("err.unexpected", e.Exception.Message), Loc.T("app.error_title"),
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
