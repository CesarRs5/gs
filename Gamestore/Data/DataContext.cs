using Gamestore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Data;

public class DataContext(DbContextOptions<DataContext> options) : IdentityDbContext(options)
{
    public DbSet<Game> Games { get; set; }

    public DbSet<Genre> Genres { get; set; }

    public DbSet<Platform> Platforms { get; set; }

    public DbSet<GameGenre> GameGenres { get; set; }

    public DbSet<GamePlatform> GamePlatforms { get; set; }

    public DbSet<Publisher> Publishers { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderGame> OrderGames { get; set; }

    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Game>().
            HasIndex(b => b.Key).
            IsUnique();

        builder.Entity<Game>()
            .HasMany(gg => gg.GameGenres)
            .WithOne()
            .HasForeignKey(gg => gg.GameId);

        builder.Entity<Game>()
            .HasMany(gg => gg.GamePlatforms)
            .WithOne()
            .HasForeignKey(gg => gg.GameId);

        builder.Entity<Game>()
            .HasOne(gg => gg.Publisher)
            .WithMany(gg => gg.Games)
            .HasForeignKey(gg => gg.PublisherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Game>()
            .HasMany(g => g.OrderGames)
            .WithOne(g => g.Game)
            .HasForeignKey(gg => gg.ProductId);

        builder.Entity<Genre>()
            .HasOne(g => g.ParentGenre)
            .WithMany()
            .HasForeignKey(g => g.ParentGenreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Genre>()
            .HasMany(gg => gg.GameGenres)
            .WithOne()
            .HasForeignKey(gg => gg.GenreId);

        builder.Entity<Genre>().
            HasIndex(b => b.Name)
            .IsUnique();

        builder.Entity<Platform>().
            HasIndex(b => b.Type).
            IsUnique();

        builder.Entity<Platform>()
            .HasMany(p => p.GamePlatforms)
            .WithOne()
            .HasForeignKey(p => p.PlatformId);

        builder.Entity<GameGenre>().
            HasKey(gg => new { gg.GenreId, gg.GameId });

        builder.Entity<GameGenre>().
            HasOne(gg => gg.Game).
            WithMany(gg => gg.GameGenres).
            HasForeignKey(gg => gg.GameId);

        builder.Entity<GameGenre>()
            .HasOne(gg => gg.Genre)
            .WithMany(gg => gg.GameGenres)
            .HasForeignKey(gg => gg.GenreId);

        builder.Entity<GamePlatform>()
            .HasKey(gg => new { gg.GameId, gg.PlatformId });

        builder.Entity<GamePlatform>()
            .HasOne(gg => gg.Game)
            .WithMany(gg => gg.GamePlatforms)
            .HasForeignKey(gg => gg.GameId);

        builder.Entity<GamePlatform>()
            .HasOne(gg => gg.Platform)
            .WithMany(gg => gg.GamePlatforms)
            .HasForeignKey(gg => gg.PlatformId);

        builder.Entity<Publisher>()
            .HasIndex(p => p.Id)
            .IsUnique();

        builder.Entity<Order>()
            .HasMany(o => o.OrderGames)
            .WithOne(o => o.Order)
            .HasForeignKey(o => o.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<OrderGame>()
            .HasKey(og => new { og.OrderId, og.ProductId });

        builder.Entity<OrderGame>()
            .HasOne(og => og.Game)
            .WithMany(og => og.OrderGames)
            .HasForeignKey(og => og.ProductId);

        builder.Entity<OrderGame>()
            .HasOne(og => og.Order)
            .WithMany(og => og.OrderGames)
            .HasForeignKey(og => og.OrderId);

        builder.Entity<Comment>()
            .HasOne(c => c.Game)
            .WithMany(c => c.Comments)
            .HasForeignKey(c => c.GameId);

        builder.Entity<Comment>()
            .HasOne(c => c.Game)
            .WithMany(c => c.Comments)
            .HasForeignKey(c => c.GameId);

        builder.Entity<Comment>()
            .HasOne(c => c.ParentComment)
            .WithMany(c => c.ChildComments)
            .HasForeignKey(c => c.ParentCommentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Game>()
            .HasMany(g => g.Comments)
            .WithOne(g => g.Game)
            .HasForeignKey(g => g.GameId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
