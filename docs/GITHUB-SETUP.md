# GitHub repository and environment setup

## Repository settings
- Default branch: `main`.
- Require pull requests before merging.
- Require `build-test` status check.
- Require at least one reviewer.
- Disable force pushes and branch deletion on `main`.

## Environments
Create `staging` and `production` environments only if using Azure deployment.
- Store non-secret resource identifiers as Environment variables.
- Use OIDC federation rather than long-lived Azure client secrets.
- Add required reviewers to `production`.
- Scope Azure RBAC to the minimum resource/project.

## Optional Azure OIDC variables
The workflow's staging job is a deliberate configuration placeholder. Before adding deploy commands, configure:
- `AZURE_CLIENT_ID`
- `AZURE_TENANT_ID`
- `AZURE_SUBSCRIPTION_ID`
- App Service name and deployment package path

Create a federated credential whose issuer, subject, and audience match the actual GitHub Actions OIDC token claims. Environment-based jobs have an environment subject; branch-based jobs have a branch subject. Validate the exact subject before enabling deployment.

Do not store Azure credentials in the repository.
