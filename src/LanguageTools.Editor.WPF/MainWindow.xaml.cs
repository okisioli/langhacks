using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using LanguageTools.Editor.ViewModels;
using Okisioli.MediaPlayback.LibVlc;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace LanguageTools.Subs.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private MainViewModel ViewModel { get; }
    
    public MainWindow()
    {
        InitializeComponent();

        ViewModel = (MainViewModel) Bootstrapper.Services!.GetService(typeof(MainViewModel))!;
        DataContext = ViewModel;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);

        switch (e.Key)
        {
            case Key.Return or Key.Enter:
            {
                bool isSilence = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
                ViewModel.CommitSegment(isSilence);
                break;
            }
            case Key.Space:
                ViewModel.PlayCommand.Execute(null);;
                break;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        ViewModel.Shutdown();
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