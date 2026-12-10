namespace Infrastructure.WebApi.Controllers.Shared.Responses;

public sealed record SingleResponse<T>(T Data);
