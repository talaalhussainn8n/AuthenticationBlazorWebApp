using AuthenticationDatabase.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationDatabase;

public class AuthenticationDb : DbContext
{
    public DbSet<RegisterLogin> RegisterLogin => Set<RegisterLogin>();

    public AuthenticationDb(DbContextOptions<AuthenticationDb> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RegisterLogin>()
            .HasIndex(u => new { u.Id, u.Benutzername })
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
}
