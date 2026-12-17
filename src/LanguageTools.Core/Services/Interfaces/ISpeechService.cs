using System;
using System.Threading.Tasks;

namespace LanguageTools.Core.Services.Interfaces;

public interface ISpeechService
{
    Task<string> TranscribeFile(string audioFilePath, bool timestamps = false);
    
    Task<BinaryData> GenerateSpeech(string text);
}
