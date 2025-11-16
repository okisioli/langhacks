using System;
using LanguageTools.Subs.WPF.Services;
using LanguageTools.Subs.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageTools.Subs.WPF;

public class Bootstrapper
{
    internal static IServiceProvider Services { get; private set; }

    internal static void RegisterServices()
    {
        var builder = new ServiceCollection();
        
        // General servuces
        builder.AddSingleton<IPlaybackService, MockPlaybackService>();

        // ViewModels
        builder.AddSingleton<MainViewModel>();

        // UI-specific services
        builder.AddSingleton(App.Current.Dispatcher);
        
        Services = builder.BuildServiceProvider();
    }
}