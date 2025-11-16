using System;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using Okisioli.MediaPlayback.LibVlc;

namespace LanguageTools.Subs.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // var provider = new VlcNativePlayerProvider();
        // var wrapper = new VlcPlayerWrapper();
        // var vlcPlayer = provider.GetNativePlayer(wrapper);
        // TODO add vlcPlayer as a child to LibVLC WPF controls
    }

    private void Player_OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left)
            return;
        
        var dialog = new OpenFileDialog();
        var result = dialog.ShowDialog();

        if (result == System.Windows.Forms.DialogResult.OK)
        {
            try
            {
                // TODO load video
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}