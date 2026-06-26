using AiEmailGenerator.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AiEmailGenerator.Tests;

public abstract class TestBase
{
    protected static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}