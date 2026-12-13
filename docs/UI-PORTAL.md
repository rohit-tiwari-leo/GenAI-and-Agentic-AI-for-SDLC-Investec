# OrderRefund interactive portal

## Run

```bash
dotnet restore OrderRefund.Api.sln
dotnet build OrderRefund.Api.sln --configuration Release --no-restore -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release --no-build
dotnet run --project src/OrderRefund.Api
```

Open the URL printed by Kestrel (typically `http://localhost:5000/`). The portal has Overview, Orders, and Process a refund pages. The API endpoints remain available at `/health` and `/api/refunds`.

## Design boundaries

- Blazor Interactive Server is used; UI components and event handlers are C#/.NET.
- Refund decisions call the existing `IRefundService` directly; the UI does not duplicate domain policy.
- Order catalogue rows mirror the seeded in-memory order repository and are training presentation data.
- Dashboard KPI cards are explicitly illustrative, not calculated production analytics.
- The in-memory ledger is not durable and resets on application restart. This is a training app, not production payment infrastructure.
