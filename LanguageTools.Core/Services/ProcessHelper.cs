using System.Diagnostics;
using System.Text;
using LanguageTools.Core.Services.Interfaces;

namespace LanguageTools.Core.Services;

public static class ProcessHelper
{
    /// <summary>
    /// Runs a process with the specified executable name and arguments
    /// </summary>
    /// <param name="fileName">The name of the executable to run</param>
    /// <param name="arguments">The command line arguments</param>
    /// <param name="workingDirectory">Optional working directory for the process</param>
    /// <returns>True if the process completed successfully (exit code 0), false otherwise</returns>
    /// <exception cref="InvalidOperationException">Thrown when the process exits with a non-zero code</exception>
    public static async Task Run(string fileName, string arguments, string? workingDirectory = null)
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
