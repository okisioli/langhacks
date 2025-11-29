using System;
using System.Windows;
using LanguageTools.Subs.Services;
using LanguageTools.Subs.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageTools.Subs.WPF;

public static class Bootstrapper
{
    internal static IServiceProvider Services { get; private set; }

    internal static void RegisterServices()
    {
        var builder = new ServiceCollection();
        
        // General servuces
        var mockPlaybackService = new MockPlaybackService(TimeSpan.FromSeconds(30));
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