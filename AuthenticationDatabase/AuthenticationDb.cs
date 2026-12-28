using Microsoft.EntityFrameworkCore;

namespace AuthenticationDatabase;

public class AuthenticationDb : DbContext
{
    public DbSet<AuthenticationLogin> AuthenticationLogins => Set<AuthenticationLogin>();

    public AuthenticationDb(DbContextOptions<AuthenticationDb> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

}
