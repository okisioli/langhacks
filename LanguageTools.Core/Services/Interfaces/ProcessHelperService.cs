namespace LanguageTools.Core.Services.Interfaces;

public interface IProcessHelperService
{
    /// <summary>
    /// Runs a process with the specified executable name and arguments
    /// </summary>
    /// <param name="fileName">The name of the executable to run</param>
    /// <param name="arguments">The command line arguments</param>
    /// <param name="workingDirectory">Optional working directory for the process</param>
    /// <returns>True if the process completed successfully (exit code 0), false otherwise</returns>
    /// <exception cref="InvalidOperationException">Thrown when the process exits with a non-zero code</exception>
    Task Run(string fileName, string arguments, string? workingDirectory = null);
}
