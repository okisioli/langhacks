using System;

namespace LanguageTools.Subs.Services;

public class FileManagerService : IFileManagerService
{
    public event Action IsFileLoadedChanged;
    
    public bool IsFileLoaded { get; private set; }
    
    public string CurrentFilePath { get; private set; }

    public void LoadFile(string path)
    {
        CurrentFilePath = path;
        IsFileLoaded = true;
        IsFileLoadedChanged?.Invoke();
    }
}