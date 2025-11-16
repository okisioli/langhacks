using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using LanguageTools.Subs.WPF.ViewModels;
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

        var mainViewModel = (MainViewModel) Bootstrapper.Services!.GetService(typeof(MainViewModel))!;
        DataContext = mainViewModel;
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