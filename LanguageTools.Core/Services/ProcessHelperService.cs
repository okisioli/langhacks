using System.Diagnostics;
using System.Text;
using LanguageTools.Core.Services.Interfaces;

namespace LanguageTools.Core.Services;

public class ProcessHelperService : IProcessHelperService
{
    public async Task Run(string fileName, string arguments, string? workingDirectory = null)
    {
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = workingDirectory ?? Directory.GetCurrentDirectory()
            }
        };

        var errorOutput = new StringBuilder();
        process.ErrorDataReceived += (_, e) => 
        {
            if (e.Data != null)
            {
                errorOutput.AppendLine(e.Data);
                Console.Error.WriteLine(e.Data);
            }
        };

        process.OutputDataReceived += (_, e) => 
        { 
            if (e.Data != null) 
                Console.Out.WriteLine(e.Data); 
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Process {fileName} failed with exit code {process.ExitCode}. Error output:\n{errorOutput}");
        }
    }
}
