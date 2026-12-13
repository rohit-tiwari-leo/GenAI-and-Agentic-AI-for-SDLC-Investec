using System.Diagnostics;

namespace OrderRefund.Agent;

public sealed class ReadOnlyRepositoryTools(string repositoryRoot)
{
    private readonly string _root = Path.GetFullPath(repositoryRoot);

    public async Task<string> ReadFileAsync(string relativePath)
    {
        var fullPath = ResolveSafePath(relativePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Repository file was not found.", relativePath);

        using var activity = new ActivitySource("OrderRefund.Agents").StartActivity("tool.execute");
        activity?.SetTag("tool.name", "read_repo_file");
        activity?.SetTag("tool.path", relativePath);
        return await File.ReadAllTextAsync(fullPath);
    }

    public async Task<(int ExitCode, string Output)> RunTestsAsync()
    {
        using var activity = new ActivitySource("OrderRefund.Agents").StartActivity("tool.execute");
        activity?.SetTag("tool.name", "run_dotnet_test");

        var start = new ProcessStartInfo("dotnet", "test OrderRefund.Api.sln --no-restore")
        {
            WorkingDirectory = _root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start dotnet test.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return (process.ExitCode, (await stdout) + Environment.NewLine + (await stderr));
    }

    private string ResolveSafePath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
            throw new UnauthorizedAccessException("Only relative repository paths are allowed.");

        var fullPath = Path.GetFullPath(Path.Combine(_root, relativePath));
        var prefix = _root.EndsWith(Path.DirectorySeparatorChar)
            ? _root
            : _root + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Path traversal is not allowed.");

        if (relativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Any(p => p == ".."))
            throw new UnauthorizedAccessException("Parent-directory traversal is not allowed.");

        return fullPath;
    }
}
