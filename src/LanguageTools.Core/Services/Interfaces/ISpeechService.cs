using System;
using System.Threading.Tasks;

namespace LanguageTools.Core.Services.Interfaces;

public interface ISpeechService
{
    bool Timestamps { get; set; }
    
    Task<string> TranscribeFile(string audioFilePath);
    
    Task<BinaryData> GenerateSpeech(string text);
}