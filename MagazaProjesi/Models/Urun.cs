using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MagazaProjesi.Models
{
    public class Urun
    {
        public int UrunId { get; set; }

        [Required(ErrorMessage = "Ürün adı boş bırakılamaz.")]
        public string UrunAdi { get; set; } = string.Empty;

        // Fiyat kontrolü
        [Precision(18, 2)]
        [Range(0.0, 10000000.0, ErrorMessage = "Fiyat 0 ile 10 milyon TL arasında olmalıdır.")]
        public decimal Fiyat { get; set; }

        // Stok kontrolü
        [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz.")]
        public int Stok { get; set; }

        [Required(ErrorMessage = "Açıklama boş bırakılamaz.")]
        public string Aciklama { get; set; } = string.Empty;

        public string? Resim { get; set; }

        // Yabancı anahtar
        public int KategoriId { get; set; }

        // Kategori ilişkisi
        public Kategori Kategori { get; set; } = null!;
    }
}