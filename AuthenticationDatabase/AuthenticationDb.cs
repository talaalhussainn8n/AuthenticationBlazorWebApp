using AuthenticationDatabase.Base;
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
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RegisterLogin>().HasIndex(u => u.Id);
        modelBuilder.Entity<RegisterLogin>().HasIndex(u => u.Benutzername).IsUnique();
        modelBuilder.Entity<RegisterLogin>()
            .Property(u => u.Concurrency)
            .IsConcurrencyToken();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateAuditFields();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void UpdateAuditFields()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<ModelBase>())
        {
            if (entry.State != EntityState.Added && entry.State != EntityState.Modified)
            {
                continue;
            }

            if (entry.State == EntityState.Added || entry.Entity.CreatedAt == DateTime.MinValue)
            {
                entry.Entity.CreatedAt = now;
            }

            entry.Entity.ModifiedAt = now;
            entry.Entity.Concurrency = Guid.NewGuid().ToByteArray();
        }
    }
}
