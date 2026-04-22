using Microsoft.EntityFrameworkCore;
using SetGameApi.Models;

namespace SetGameApi.Data;

public class SetGameDbContext(DbContextOptions<SetGameDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Game> Games { get; set; }
    public DbSet<GameCard> GameCards { get; set; }
    public DbSet<FoundSet> FoundSets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            
            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.Property(u => u.Password)
                .IsRequired();
        });
        
        // User -> Game (1:N)
        modelBuilder.Entity<Game>()
            .HasOne(g => g.User)
            .WithMany(u => u.Games)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Game -> GameCards (1:N)
        modelBuilder.Entity<GameCard>()
            .HasOne(gc => gc.Game)
            .WithMany(g => g.Cards)
            .HasForeignKey(gc => gc.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Game -> FoundSets (1:N)
        modelBuilder.Entity<FoundSet>()
            .HasOne(fs => fs.Game)
            .WithMany(g => g.FoundSets)
            .HasForeignKey(fs => fs.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Enum opslaan als string
        modelBuilder.Entity<GameCard>()
            .Property(gc => gc.Location)
            .HasConversion<String>();
        
        // Index voor performance
        modelBuilder.Entity<GameCard>()
            .HasIndex(gc => new { gc.GameId, gc.Location });
        
        // Unique constraint: een kaart mag maar 1x bestaan
        modelBuilder.Entity<GameCard>()
            .HasIndex(gc => new { gc.GameId, gc.CardId })
            .IsUnique();
    }
}
