using Domaincrafters.Application;

namespace UnitTests.Application.Shared.Fakes;

public sealed class FakeUnitOfWork : IUnitOfWork
{
    public async Task Do(Func<Task>? action = null)
    {
        if (action is not null)
        {
            await action();
        }
    }
}