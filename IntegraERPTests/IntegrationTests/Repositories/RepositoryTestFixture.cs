using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IntegraERP.Tests.IntegrationTests.Repositories;

public class RepositoryTestFixture 
{
    public AppDbContext Context { get; private set; } = null!;

    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    public async Task DisposeAsync()
    {
        await Context.Database.EnsureDeletedAsync();
        await Context.DisposeAsync();
    }
}