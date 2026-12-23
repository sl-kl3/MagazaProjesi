
using Microsoft.EntityFrameworkCore;

namespace MagazaProjesi.Models
{
    public class DatabaseConnection : DbContext
    {
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "server=(localdb)\\MSSQLLocalDB; database=MagazaProjesiDB; integrated security=true; TrustServerCertificate=true;");
        }

        public DbSet<Urun> Urunler { get; set; }

        public DbSet<Kategori> Kategoriler { get; set; }

        public DbSet<Kullanici> Kullanicilar { get; set; }

        public DbSet<Hakkimizda> Hakkimizdalar { get; set; }

        public DbSet<Iletisim> Iletisimler { get; set; }

        public DbSet<SiteBilgileri> SiteBilgiler { get; set; }
    }
}
