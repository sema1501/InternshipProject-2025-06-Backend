using Microsoft.EntityFrameworkCore;
using InternshipBackend.Models;  // Make sure this matches your namespace
using System.ComponentModel.DataAnnotations.Schema;
using InternshipBackend.Services;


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
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<PriceAlert> PriceAlerts { get; set; }

        public DbSet<Feedback> Feedbacks { get; set; }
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

            // Role-User many-to-many through UserRole
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Self-referencing relationship for AssignedBy
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.AssignedByUser)
                .WithMany()
                .HasForeignKey(ur => ur.AssignedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Role name unique constraint
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Name)
                .IsUnique();

            // User email and username unique constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // PriceAlert relationships
            modelBuilder.Entity<PriceAlert>()
                .HasOne(pa => pa.User)
                .WithMany()
                .HasForeignKey(pa => pa.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // PriceAlert artık Coin ile navigation property kullanmıyor
            // CoinId string olarak CoinGecko ID'sini tutuyor

            // PriceAlert precision for TargetPrice
            modelBuilder.Entity<PriceAlert>(entity =>
            {
                entity.Property(e => e.TargetPrice)
                      .HasPrecision(18, 6);
            });
        }
    }
}