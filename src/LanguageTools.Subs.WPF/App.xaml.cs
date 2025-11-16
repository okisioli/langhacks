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
    }
}