using Main.Modules.Persistence;
using Main.Modules.UseCases;
using Main.Modules.WebApi;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services
    .AddPersistenceModule(configuration)
    .AddWebApiModule(configuration, builder.Environment)
    .AddUseCases();

var app = builder
            .Build()
            .UsePersistenceModule()
            .UseWebApiModule();

await app.RunAsync();
