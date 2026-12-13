# Sample incident — Azure OIDC federated credential mismatch

**Symptom:** `azure/login` reports `AADSTS700213` / no matching federated identity record for a GitHub Environment subject.

**Likely class:** Azure identity federation configuration, not C# code.

**Evidence to collect:**
- exact OIDC subject from the failing log;
- GitHub repository owner/name;
- workflow `environment:` name;
- Entra federated credential issuer, subject, and audience;
- tenant/subscription variables (never print secrets).

**Remediation:** Align the Entra federated credential subject with the actual GitHub Actions context. If the job uses `environment: production`, the subject commonly includes `repo:<owner>/<repo>:environment:production`; if it uses a branch context, it differs. Verify against the actual token claims and current Microsoft documentation before changing the credential.

**Safety:** Do not paste ID tokens, client secrets, or access tokens into issues or Copilot.
