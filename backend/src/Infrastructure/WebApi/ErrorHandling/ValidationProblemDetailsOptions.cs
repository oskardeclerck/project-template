using System.Net.Mime;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Infrastructure.WebApi.ErrorHandling;

public sealed class ValidationProblemDetailsOptions : IConfigureOptions<ApiBehaviorOptions>
{
    public void Configure(ApiBehaviorOptions options)
    {
        const int statusCode = StatusCodes.Status400BadRequest;
        
        options.InvalidModelStateResponseFactory = c =>
        {
            Dictionary<string, string[]> errors = c.ModelState
                .Where(entry => entry.Value is not null && entry.Value.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors
                        .Select(error => error.ErrorMessage)
                        .ToArray()
                );

            CustomProblemDetails customProblemDetails = new()
            {
                Type = "about:blank",
                Title = "Request validation error",
                Status = statusCode,
                Detail = "One or more request values are invalid. See errors for more information.",
                Instance = c.HttpContext.Request.Path,
                TraceId = c.HttpContext.TraceIdentifier,
                Errors = errors
            };

            return new ObjectResult(customProblemDetails)
            {
                StatusCode = statusCode,
                ContentTypes = { MediaTypeNames.Application.ProblemJson }
            };
        };
    }
}
