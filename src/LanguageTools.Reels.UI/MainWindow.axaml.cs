using Avalonia.Controls;
using Avalonia.Input;
using LanguageTools.Reels.UI.ViewModels;

namespace LanguageTools.Reels.UI;

public sealed partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private static void DownloadItem_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Control { DataContext: DownloadItemViewModel item }
            && item.OpenCommand.CanExecute(null))
        {
            item.OpenCommand.Execute(null);
        }
    }
}
