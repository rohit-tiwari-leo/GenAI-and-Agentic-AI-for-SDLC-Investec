
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace OrderRefund.Api.Services;

public sealed class RefundExceptionHandler(
    ILogger<RefundExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            ArgumentException => (
                StatusCodes.Status400BadRequest,
                "Invalid refund request"),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "Resource not found"),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred")
        };

        if (status >= 500)
        {
            logger.LogError(
                exception,
                "An unexpected error occurred while processing the request.");
        }
        else
        {
            logger.LogWarning(
                "Refund request rejected: {Message}",
                exception.Message);
        }

        var problemDetails = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status >= 500
                ? "The request could not be completed."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = status;
        httpContext.Response.ContentType = "application/problem+json";

        await JsonSerializer.SerializeAsync(
            httpContext.Response.Body,
            problemDetails,
            cancellationToken: cancellationToken);

        return true;
    }
}
