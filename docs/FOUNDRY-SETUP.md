# Optional Microsoft Foundry setup (Day 3)

The core API, tests, local agent, and labs run without Azure. This section is for the live Foundry segment only.

## Before the session
1. Create/select a Microsoft Foundry resource and project.
2. Deploy a chat-capable model in a region/subscription where it is available.
3. Copy the **project endpoint** and exact **deployment name** from the portal.
4. Sign in locally with `az login`.
5. Confirm the signed-in identity has the required project/model inference permissions.
6. Confirm quota and content-safety settings with the Azure administrator.

## Endpoint and SDK selection
Microsoft's current SDK guidance distinguishes the Foundry project endpoint and Foundry SDK from the OpenAI-compatible `/openai/v1` endpoint. Select the SDK/API based on whether the exercise needs Foundry project operations, Responses API, or model chat completions. Do not reuse a classic Agents sample with a new Foundry project endpoint without checking compatibility.

Reference:
- https://learn.microsoft.com/azure/foundry/how-to/develop/sdk-overview
- https://learn.microsoft.com/en-us/dotnet/api/overview/azure/AI.Projects-readme

## Environment
Set:
- `FOUNDRY_PROJECT_ENDPOINT`
- `FOUNDRY_MODEL_DEPLOYMENT`

Never commit endpoint credentials, keys, tokens, or `.env`.

## Instructor note
This starter keeps the live-model adapter optional because model deployments, API versions, SDK versions, and regional availability change. The local tool-calling lab teaches the host-side security boundary without requiring every participant to have cloud quota. Add the chosen live Foundry adapter only after validating the exact current SDK/API against the target project.
