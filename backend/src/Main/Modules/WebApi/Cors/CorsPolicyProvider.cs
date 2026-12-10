using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Primitives;

namespace Main.Modules.WebApi.Cors;

public sealed class CorsPolicyProvider(IReadOnlyDictionary<string, CorsPolicy> policies) : ICorsPolicyProvider
{
    public Task<CorsPolicy?> GetPolicyAsync(HttpContext context, string? policyName)
    {
        StringValues originHeader = context.Request.Headers.Origin;

        if (originHeader.Count != 1)
        {
            return Task.FromResult<CorsPolicy?>(null);
        }

        policies.TryGetValue(originHeader[0]!, out CorsPolicy? policy);

        return Task.FromResult(policy);
    }
}
