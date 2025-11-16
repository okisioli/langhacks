using System.Threading.Tasks;

namespace LanguageTools.Core.Services.Interfaces;

public interface IChatService
{
    Task<string> Complete(string systemPrompt, string message);
}