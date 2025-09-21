using Microsoft.EntityFrameworkCore;
using InternshipBackend.Models; // Entity sınıflarının bulunduğu namespace (User, Coin, FavoriteCoin, Log, Role, UserRole, PriceAlert, Feedback)

namespace InternshipBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<User> Users { get; set; } = default!;
        public DbSet<Coin> Coins { get; set; } = default!;
        public DbSet<FavoriteCoin> FavoriteCoins { get; set; } = default!;
        public DbSet<Log> Logs { get; set; } = default!;
        public DbSet<Role> Roles { get; set; } = default!;
        public DbSet<UserRole> UserRoles { get; set; } = default!;
        public DbSet<PriceAlert> PriceAlerts { get; set; } = default!;
        public DbSet<Feedback> Feedbacks { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Coin ---
            modelBuilder.Entity<Coin>(entity =>
            {
                entity.Property(e => e.CurrentPrice).HasPrecision(18, 6);
                entity.Property(e => e.MarketCap).HasPrecision(18, 2);
            });

            // --- FavoriteCoin (User <-> Coin M-N) ---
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

            // --- Log (User 1-N Log) ---
            modelBuilder.Entity<Log>()
                .HasOne(l => l.User)
                .WithMany(u => u.Logs)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // --- Role <-> User (M-N via UserRole) ---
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

            // Self-referencing: AssignedBy
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.AssignedByUser)
                .WithMany()
                .HasForeignKey(ur => ur.AssignedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // --- Unique Indexes ---
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // --- PriceAlert ---
            // Notlar:
            // - PriceAlert artık Coin navigation kullanmıyor
            // - CoinId, CoinGecko ID'si gibi string tutuluyor
            // - TargetPrice precision 18,6
            modelBuilder.Entity<PriceAlert>(entity =>
            {
                // User ilişkisi
                entity.HasOne(pa => pa.User)
                      .WithMany() // User tarafında PriceAlerts koleksiyonu yoksa WithMany() bırakmak güvenli
                      .HasForeignKey(pa => pa.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // CoinId zorunlu ve makul bir uzunlukta olsun (ör. "bitcoin", "ethereum" vb.)
                entity.Property(pa => pa.CoinId)
                      .HasMaxLength(100)
                      .IsRequired();

                // Eşik fiyat precision
                entity.Property(pa => pa.TargetPrice)
                      .HasPrecision(18, 6);

                // Sorgu performansı için mantıklı bir index (User + Coin bazlı aktif aramalar yapılırsa eklenebilir)
                // Eğer IsActive alanın yoksa bu indexi sadeleştirmek için yorumlayabilirsin.
                // entity.HasIndex(pa => new { pa.UserId, pa.CoinId, pa.IsActive });
            });
        }
    }
}
