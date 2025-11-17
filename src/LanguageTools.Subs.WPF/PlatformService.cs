using System;
using System.Threading.Tasks;
using System.Windows.Threading;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.WPF;

public class PlatformService(Dispatcher dispatcher) : IPlatformService
{
    private readonly Dispatcher dispatcher = dispatcher;

    public async Task InvokeOnUI(Action action, int priority = 4)
    {
        await dispatcher.BeginInvoke(action, priority);
    }
}