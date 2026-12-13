using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrderRefund.Api.Components;
using OrderRefund.Api.Domain;
using OrderRefund.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IRefundLedger, InMemoryRefundLedger>();
builder.Services.AddScoped<IRefundService, RefundService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<RefundExceptionHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapHealthChecks("/health");
app.MapGet("/api", () => Results.Ok(new { service = "OrderRefund.Api", version = "1.1.0", ui = "/" }));

app.MapPost("/api/refunds", async (
    RefundRequest request,
    IRefundService service,
    CancellationToken cancellationToken) =>
{
    var decision = await service.ProcessAsync(request, cancellationToken);
    return Results.Ok(decision);
})
.WithName("CreateRefund")
.Produces<RefundDecision>(StatusCodes.Status200OK)
.ProducesProblem(StatusCodes.Status400BadRequest)
.ProducesProblem(StatusCodes.Status404NotFound)
.ProducesProblem(StatusCodes.Status409Conflict)
.ProducesProblem(StatusCodes.Status422UnprocessableEntity);

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program { }
