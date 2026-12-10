using Infrastructure.Persistence.EntityFramework.Contexts;
using Infrastructure.WebApi.ErrorHandling;
using Main.Modules.Shared.Extensions;
using Main.Modules.WebApi.Cors;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi;

namespace Main.Modules.WebApi;

public static class WebApiModule
{
    public static IServiceCollection AddWebApiModule(
        this IServiceCollection services, 
        IConfiguration configuration,
        IWebHostEnvironment environment
    )
    {
        IReadOnlyDictionary<string, CorsPolicy> corsPolicies = BuildCorsPolicies(configuration, environment);

        services
            .AddHealthChecks()
            .AddDbContextCheck<DomainContextBase>(
                name: "database",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["readinessCheck"]
            );
        
        services
            .AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressMapClientErrors = true;
            });

        services
            .AddProblemDetails()
            .AddExceptionHandler<GlobalExceptionHandler>()
            .ConfigureOptions<ValidationProblemDetailsOptions>()
            .AddCors()
            .AddSingleton<ICorsPolicyProvider>(new CorsPolicyProvider(corsPolicies));

        if (environment.IsDevelopment())
        {
            OpenApiInfo openApiInfo = BuildOpenApiInfo(configuration);

            services
                .AddEndpointsApiExplorer()
                .AddSwaggerGen(options =>
                {
                    options.SwaggerDoc(openApiInfo.Version, openApiInfo);
                });
        }

        return services;
    }

    public static WebApplication UseWebApiModule(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages(StatusCodeProblemDetailsHandler.HandleAsync);
        app.UseCors();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();  
        }
        
        app.UseHttpsRedirection();
        app.MapHealthCheckEndpoints();
        app.MapControllers();

        return app;
    }

    private static OpenApiInfo BuildOpenApiInfo(IConfiguration configuration)
    {
        return new OpenApiInfo
        {
            Title = configuration.GetRequiredString("WebApi:OpenApi:Title"),
            Version = configuration.GetRequiredString("WebApi:OpenApi:Version"),
            Description = configuration.GetRequiredString("WebApi:OpenApi:Description")
        };
    }

    private static IReadOnlyDictionary<string, CorsPolicy> BuildCorsPolicies(
        IConfiguration configuration,
        IWebHostEnvironment environment
    )
    {
        const string configurationKey = "WebApi:Cors:Origins";

        CorsOriginConfiguration[] corsOriginConfigurations = configuration
            .GetSection(configurationKey)
            .Get<CorsOriginConfiguration[]>() ?? [];

        if (environment.IsDevelopment() && corsOriginConfigurations.Length == 0)
        {
            throw new InvalidOperationException(
                $"The Development environment requires at least one CORS origin in '{configurationKey}'."
            );
        }

        return CorsPolicyFactory.Create(corsOriginConfigurations, configurationKey);
    }

    private static void MapHealthCheckEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health/liveness", new HealthCheckOptions
        {
            Predicate = _ => false
        });

        app.MapHealthChecks("/health/readiness", new HealthCheckOptions
        {
            Predicate = healthCheck => healthCheck.Tags.Contains("readinessCheck")
        });
    }
}
