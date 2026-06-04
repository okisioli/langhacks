using System;

namespace LanguageTools.Editor.Services;

public class FileManagerService : IFileManagerService
{
    public event Action IsFileLoadedChanged;
    
    public bool IsFileLoaded { get; private set; }
    
    public Uri CurrentFile { get; private set; }

    public void LoadFile(string path)
    {
        CurrentFile = string.IsNullOrEmpty(path)
            ? null : new Uri(path);

        IsFileLoaded = true;
        IsFileLoadedChanged?.Invoke();
    }
}