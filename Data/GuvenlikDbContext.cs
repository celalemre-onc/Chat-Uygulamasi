using Microsoft.EntityFrameworkCore;
using Proje_455.Models;

namespace Proje_455.Data
{
    public class GuvenlikDbContext : DbContext
    {
        public GuvenlikDbContext(DbContextOptions<GuvenlikDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Mesaj> Mesajlar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mesaj>()
               .HasOne(m => m.Gonderen)
               .WithMany(k => k.GonderilenMesajlar)
               .HasForeignKey(m => m.GonderenId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mesaj>()
                .HasOne(m => m.Alici)
                .WithMany(k => k.AlinanMesajlar)
                .HasForeignKey(m => m.AliciId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
