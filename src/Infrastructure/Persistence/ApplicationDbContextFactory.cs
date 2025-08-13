using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace IndemnitySystem.Infrastructure.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        // Use a simple, hardcoded connection string just for the design-time tools.
        // The real connection string from appsettings.json will be used at runtime.
        optionsBuilder.UseSqlite("Data Source=design_time.db");

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
