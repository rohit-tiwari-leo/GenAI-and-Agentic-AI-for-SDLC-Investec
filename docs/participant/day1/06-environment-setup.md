# 06 — Environment Setup

## Required tools

| Tool | Purpose | Verification |
|---|---|---|
| Git | Clone and manage source changes | `git --version` |
| .NET 8 SDK | Restore, build, test and run the application | `dotnet --list-sdks` |
| Visual Studio Code | Editor and integrated terminal | `code --version` |
| C# Dev Kit | C# project navigation and debugging | Check VS Code Extensions |
| GitHub Copilot | Chat and Agent Mode assistance | Confirm Copilot access in VS Code |
| REST Client extension (recommended) | Send requests from `.http` file | Open `samples/OrderRefund.http` |

## Step 1 — Install and verify .NET

Install the .NET 8 SDK using the official Microsoft installation instructions. Then open a new terminal:

```bash
dotnet --info
dotnet --list-sdks
```

The repository contains a `global.json` requesting SDK 8.0.100 with roll-forward to a later major SDK. Verify the selected SDK with:

```bash
dotnet --version
```

If the command fails, install a compatible .NET SDK or ask the facilitator before changing `global.json`.

## Step 2 — Install VS Code extensions

In VS Code, open Extensions (`Ctrl+Shift+X`) and install:

- C# Dev Kit (Microsoft).
- GitHub Copilot.
- GitHub Copilot Chat.
- REST Client (optional but recommended).

Sign in to the GitHub account that has access to Copilot and the training repository.

## Step 3 — Clone the repository

Use the repository URL supplied by the instructor. For the public course repository:

```bash
git clone https://github.com/rohit-tiwari-leo/GenAI-and-Agentic-AI-for-SDLC-Investec.git
cd GenAI-and-Agentic-AI-for-SDLC-Investec
code .
```

If you are using a fork, clone your fork URL instead.

## Step 4 — Restore and build

```bash
dotnet restore OrderRefund.Api.sln
dotnet build OrderRefund.Api.sln --configuration Release --no-restore -warnaserror
```

## Step 5 — Check Copilot

Open Copilot Chat and confirm you can send a simple repository question:

```text
Summarise the purpose of this repository. Do not modify any files.
```

Confirm that the response references actual repository files.

## Troubleshooting

### .NET SDK not found

Run `dotnet --list-sdks`. Confirm the terminal uses the installed SDK and that `global.json` is found at the repository root.

### VS Code does not recognise the solution

Open the repository root (the folder containing `OrderRefund.Api.sln`), not only the `src` subfolder. Reload the VS Code window after installing C# Dev Kit.

### Copilot Chat is unavailable

Confirm that you are signed into the expected GitHub account, that Copilot access is active, and that the Copilot Chat extension is enabled.

### Restore fails

Read the first NuGet error, check network/proxy access and retry `dotnet restore`. Do not delete project files or change package versions as a first troubleshooting step.

## Security

Never add local `.env` files, tokens, passwords, certificates, cloud keys or personal access tokens to Git. Do not paste secrets into Copilot prompts or commit them to the repository.
