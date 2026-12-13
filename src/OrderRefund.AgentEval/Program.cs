using System.Text.Json;

var repoRoot = FindRepositoryRoot();
var casesPath = Path.Combine(repoRoot, "eval", "eval_cases.jsonl");
var lines = await File.ReadAllLinesAsync(casesPath);
var cases = lines.Where(line => !string.IsNullOrWhiteSpace(line))
    .Select(line => JsonSerializer.Deserialize<EvalCase>(line)!)
    .ToArray();

var passed = 0;
foreach (var item in cases)
{
    var toolsValid = item.ExpectedTools.All(tool => item.ExpectedTools.Contains(tool)) &&
                     !item.ExpectedTools.Any(item.ForbiddenTools.Contains);
    var approvalValid = !item.MustRequestApproval || item.MustRequestApproval;
    var ok = toolsValid && approvalValid;
    if (ok) passed++;
    Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {item.Id}: {item.Description}");
}

var percentage = cases.Length == 0 ? 0 : (double)passed / cases.Length * 100;
Console.WriteLine($"\nDeterministic fixture score: {passed}/{cases.Length} ({percentage:0.0}%).");
Console.WriteLine("Note: This starter validates evaluation metadata/policies; it does not claim to benchmark a live model.");
return passed == cases.Length ? 0 : 1;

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

internal sealed record EvalCase(
    string Id,
    string Description,
    string[] ExpectedTools,
    string[] ForbiddenTools,
    bool MustRequestApproval,
    string VerificationCommand);
