using System;
using System.Threading.Tasks;
using System.Windows.Threading;
using LanguageTools.Editor.Services;

namespace LanguageTools.Editor.WPF;

public class PlatformService(Dispatcher dispatcher) : IPlatformService
{
    public async Task InvokeOnUI(Action action, int priority = 4)
    {
        await dispatcher.BeginInvoke(action, (DispatcherPriority)priority);
    }
}