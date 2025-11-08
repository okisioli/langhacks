using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;

namespace LanguageTools.Subs.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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
                Player.Open(new Uri(dialog.FileName));
                Player.Play();
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}