using System.Net.Mime;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace Infrastructure.WebApi.ErrorHandling;

public static class StatusCodeProblemDetailsHandler
{
    public static Task HandleAsync(StatusCodeContext context)
    {
        HttpContext httpContext = context.HttpContext;
        int statusCode = httpContext.Response.StatusCode;

        CustomProblemDetails customProblemDetails = new()
        {
            Type = "about:blank",
            Title = ReasonPhrases.GetReasonPhrase(statusCode),
            Status = statusCode,
            Detail = $"The request could not be completed (HTTP {statusCode}).",
            Instance = httpContext.Request.Path,
            TraceId = httpContext.TraceIdentifier,
            Errors = new Dictionary<string, string[]>()
        };

        return httpContext.Response.WriteAsJsonAsync(
            value: customProblemDetails,
            options: null,
            contentType: MediaTypeNames.Application.ProblemJson,
            cancellationToken: httpContext.RequestAborted
        );
    }
}
