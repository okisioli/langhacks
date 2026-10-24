using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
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
    /// <param name="onOutput"> Optional callback invoked for each line of standard output.</param>
    /// <param name="onError"> Optional callback invoked for each line of standard error.</param> <returns>True if the process completed successfully (exit code 0), false otherwise</returns>
    /// <exception cref="InvalidOperationException">Thrown when the process exits with a non-zero code</exception>
    public static async Task Run(
        string fileName,
        string arguments,
        string? workingDirectory = null,
        Action<string>? onOutput = null,
        Action<string>? onError = null,
        string[]? argumentList = null)
    {
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = argumentList == null ? arguments : string.Empty,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = workingDirectory ?? Directory.GetCurrentDirectory()
            }
        };

        if (argumentList != null)
        {
            foreach (string argument in argumentList)
                process.StartInfo.ArgumentList.Add(argument);
        }

        var errorOutput = new StringBuilder();

        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data != null)
            {
                errorOutput.AppendLine(e.Data);
                onError?.Invoke(e.Data);
            }
        };

        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data != null)
                onOutput?.Invoke(e.Data);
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
