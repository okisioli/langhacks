using System;
using System.Threading.Tasks;

namespace LanguageTools.Editor.Services;

public interface IPlatformService
{
    // TODO use named enum for priorities
    Task InvokeOnUI(Action action, int priority = 4); 
}