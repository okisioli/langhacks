using System.Configuration;
using System.Data;
using System.Windows;

namespace LanguageTools.Subs.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            Unosquare.FFME.Library.FFmpegDirectory = @"C:\Pcccrograms\FFmpeg-copy\";
        }
        catch (Exception ex)
        {
            
        } 
    }
}