namespace OrderRefund.Agent;

public sealed record AgentRunState(
    string IssueId,
    int StepCount,
    int MaxSteps,
    List<string> FilesRead,
    bool RequiresApproval);

public sealed record RankedHypothesis(string Hypothesis, string Confidence, string Evidence);

public sealed record DiagnosticReport(
    string IncidentId,
    string[] EvidenceCollected,
    RankedHypothesis[] Hypotheses,
    string RecommendedAction,
    bool RequiresHumanEscalation,
    string StopReason);
