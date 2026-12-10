using System.ComponentModel.DataAnnotations;

namespace Infrastructure.WebApi.Shared.Attributes;

public sealed class NotBlankAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is string text && !string.IsNullOrWhiteSpace(text);
    }
}
