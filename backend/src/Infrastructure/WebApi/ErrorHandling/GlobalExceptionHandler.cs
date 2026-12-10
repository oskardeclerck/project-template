using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using Application.Shared.Exceptions;
using Domain.Shared.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.WebApi.ErrorHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private const bool ExceptionHandled = true;
    
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        int statusCode = exception switch
        {
            DomainRuleViolationException => StatusCodes.Status422UnprocessableEntity,
            ValidationException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };
        
        string title = exception switch
        {
            DomainRuleViolationException => "Domain rule violation",
            ValidationException => "Validation exception",
            NotFoundException => "Not found exception",
            _ => "Unexpected error"
        };
        
        string detail = statusCode == StatusCodes.Status500InternalServerError
            ? "Something went wrong while processing your request."
            : exception.Message;

        CustomProblemDetails customProblemDetails = new()
        {
            Type = "about:blank",
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = httpContext.Request.Path,
            TraceId = httpContext.TraceIdentifier,
            Errors = new Dictionary<string, string[]>()
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            value: customProblemDetails,
            options: null,
            contentType: MediaTypeNames.Application.ProblemJson,
            cancellationToken: cancellationToken
        );

        return ExceptionHandled;
    }
}
