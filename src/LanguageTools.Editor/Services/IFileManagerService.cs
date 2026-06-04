using System;

namespace LanguageTools.Editor.Services;

public interface IFileManagerService
{
    event Action IsFileLoadedChanged;
    
    bool IsFileLoaded { get; }

    void LoadFile(string path);
    
    Uri CurrentFile { get; }
}