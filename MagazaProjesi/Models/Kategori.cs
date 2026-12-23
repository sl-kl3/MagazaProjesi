
namespace MagazaProjesi.Models
{
    public class Kategori
    {
        // Kategori kimlik numarası
        public int KategoriId { get; set; }

        // Kategori adı
        public string KategoriAdi { get; set; } = string.Empty;

        // Kategoriye ait ürünler
        public List<Urun> Urunler { get; set; } = new List<Urun>();
    }
}
