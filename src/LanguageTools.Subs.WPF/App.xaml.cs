using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using Application = System.Windows.Application;

namespace LanguageTools.Subs.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Bootstrapper.RegisterServices();

        // UI thread exceptions
        DispatcherUnhandledException += (sender, args) =>
        {
            Log(args.Exception, "DispatcherUnhandledException");
            args.Handled = true; // Prevents auto-termination
        };

        // Non-UI thread exceptions
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            Log(args.ExceptionObject as Exception, "AppDomain.UnhandledException");
        };

        // Task-based async exceptions
        TaskScheduler.UnobservedTaskException += (sender, args) =>
        {
            Log(args.Exception, "TaskScheduler.UnobservedTaskException");
            args.SetObserved();
        };
    }

    private void Log(Exception ex, string source)
    {
        try
        {
            Console.WriteLine($"{source}: {ex}");
            Debugger.Break();
        }
        catch { /* fail silently */ }
    }
}