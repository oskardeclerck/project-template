using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.WebApi.ErrorHandling;

public sealed class CustomProblemDetails : ProblemDetails
{
    /// <summary>
    /// Gets the extension field for the problem details object. Extension fields are never used
    /// because all supported response fields are represented explicitly.
    /// </summary>
    [JsonIgnore]
    public new IDictionary<string, object?> Extensions { get; set; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>
    /// A unique identifier for the request that produced this problem response. This value can be used to
    /// correlate the response with server-side logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyOrder(0)]
    [JsonPropertyName("traceId")]
    public string? TraceId { get; set; }

    /// <summary>
    /// A collection of request validation errors associated with this problem details response. Each key identifies the
    /// invalid input field, and each value contains one or more validation messages for that field.
    /// </summary>
    [JsonPropertyOrder(1)]
    [JsonPropertyName("errors")]
    public IReadOnlyDictionary<string, string[]>? Errors { get; set; }
}
