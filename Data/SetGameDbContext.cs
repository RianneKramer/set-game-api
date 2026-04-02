using Microsoft.EntityFrameworkCore;
using SetGameApi.Models;

namespace SetGameApi.Data;

public class SetGameDbContext(DbContextOptions<SetGameDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.Username).IsUnique();
            entity.Property(user => user.Username).IsRequired();
            entity.Property(user => user.Password).IsRequired();
        });
    }
}
