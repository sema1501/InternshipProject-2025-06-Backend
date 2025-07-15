using Microsoft.EntityFrameworkCore;
using InternshipBackend.Models;  // Make sure this matches your namespace
using System.ComponentModel.DataAnnotations.Schema;


namespace InternshipBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Coin> Coins { get; set; }
        public DbSet<FavoriteCoin> FavoriteCoins { get; set; }
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
        modelBuilder.Entity<Coin>(entity =>
{
    entity.Property(e => e.CurrentPrice)
          .HasPrecision(18, 6); // 18 digits total, 6 decimal places
    
    entity.Property(e => e.MarketCap)
          .HasPrecision(18, 2); // 18 digits total, 2 decimal places
});


            // Coin-User many-to-many through FavoriteCoin
            modelBuilder.Entity<FavoriteCoin>()
        .HasOne(fc => fc.User)
        .WithMany(u => u.FavoriteCoins)
        .HasForeignKey(fc => fc.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<FavoriteCoin>()
        .HasOne(fc => fc.Coin)
        .WithMany(c => c.FavoriteCoins)
        .HasForeignKey(fc => fc.CoinId)
        .OnDelete(DeleteBehavior.Cascade);

    // User-Logs one-to-many
    modelBuilder.Entity<Log>()
        .HasOne(l => l.User)
        .WithMany(u => u.Logs)
        .HasForeignKey(l => l.UserId)
        .OnDelete(DeleteBehavior.SetNull);
}
    }
}