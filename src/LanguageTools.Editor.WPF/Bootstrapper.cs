using System;
using System.Windows;
using LanguageTools.Editor.Services;
using LanguageTools.Editor.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageTools.Editor.WPF;

public static class Bootstrapper
{
    internal static IServiceProvider Services { get; private set; }

    internal static void RegisterServices()
    {
        var builder = new ServiceCollection();
        
        // General servuces
        var mockPlaybackService = new MockPlaybackService(TimeSpan.FromSeconds(5));
        builder.AddSingleton<IPlaybackService>(mockPlaybackService);
        builder.AddSingleton<IFileManagerService, FileManagerService>();
        builder.AddSingleton<SegmentManagerBase, MockSegmentManager>();

        // ViewModels
        builder.AddSingleton<MainViewModel>();
        builder.AddSingleton<TimelineViewModel>();

        // UI-specific services
        builder.AddSingleton(Application.Current.Dispatcher);
        builder.AddSingleton<IPlatformService, PlatformService>();
        
        Services = builder.BuildServiceProvider();
    }
}