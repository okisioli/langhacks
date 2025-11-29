using System;

namespace LanguageTools.Subs.Services;

public interface IFileManagerService
{
    event Action IsFileLoadedChanged;
    
    bool IsFileLoaded { get; }

    void LoadFile(string path);
    
    string CurrentFilePath { get; }
}