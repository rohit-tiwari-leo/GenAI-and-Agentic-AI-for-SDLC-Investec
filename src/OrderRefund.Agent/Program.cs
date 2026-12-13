using System.Diagnostics;
using System.Text.Json;
using OrderRefund.Agent;

var repoRoot = FindRepositoryRoot();
var source = new ActivitySource("OrderRefund.Agents", "1.0.0");
using var activity = source.StartActivity("agent.run");
activity?.SetTag("agent.role", "Developer");
activity?.SetTag("correlation.id", Guid.NewGuid().ToString("N"));

var tools = new ReadOnlyRepositoryTools(repoRoot);
var state = new AgentRunState("ISSUE-42", 0, 6, new List<string>(), false);
Console.WriteLine("OrderRefund bounded diagnostics/developer agent");
Console.WriteLine($"Repository: {repoRoot}");
Console.WriteLine("Policy: read-only repository tools; no file writes, pushes, PRs, or deployment.");

var spec = await tools.ReadFileAsync("docs/spec.md");
state = state with { StepCount = state.StepCount + 1, FilesRead = ["docs/spec.md"] };
Console.WriteLine($"\n[Tool read_repo_file] docs/spec.md ({spec.Length} chars)");

var service = await tools.ReadFileAsync("src/OrderRefund.Api/Services/RefundService.cs");
state = state with { StepCount = state.StepCount + 1, FilesRead = ["docs/spec.md", "src/OrderRefund.Api/Services/RefundService.cs"] };
Console.WriteLine($"[Tool read_repo_file] RefundService.cs ({service.Length} chars)");

var tests = await tools.RunTestsAsync();
state = state with { StepCount = state.StepCount + 1 };
Console.WriteLine($"\n[Tool run_dotnet_test] exit={tests.ExitCode}");
Console.WriteLine(tests.Output);

var report = new DiagnosticReport(
    state.IssueId,
    state.FilesRead.ToArray(),
    [new RankedHypothesis("Inspect the exact 30-day comparison and compare it with docs/spec.md.", "High", "RefundService.cs and spec.md were read; tests were executed.")],
    "No patch was applied. Review the diff and create a regression test before changing code.",
    true,
    state.StepCount >= state.MaxSteps ? "MaxStepsReached" : "HumanApprovalRequired");

var outputPath = Path.Combine(repoRoot, "artifacts", "diagnostic-report.json");
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
await File.WriteAllTextAsync(outputPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"\nReport written to {Path.GetRelativePath(repoRoot, outputPath)}");
Console.WriteLine("Human gate: inspect evidence, then make any code changes manually.");

static string FindRepositoryRoot()
{
    var current = new DirectoryInfo(AppContext.BaseDirectory);
    while (current is not null)
    {
        if (File.Exists(Path.Combine(current.FullName, "OrderRefund.Api.sln"))) return current.FullName;
        current = current.Parent;
    }
    return Directory.GetCurrentDirectory();
}
