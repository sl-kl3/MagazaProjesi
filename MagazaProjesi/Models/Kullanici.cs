using System.ComponentModel.DataAnnotations;

namespace MagazaProjesi.Models
{
    public class Kullanici
    {
        public int KullaniciId { get; set; }

        [Required(ErrorMessage = "Ad soyad boş bırakılamaz.")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = string.Empty;

        // Şifrenin güvenli özeti
        public string SifreHash { get; set; } = string.Empty;

        // Kullanıcı yetkisi
        public string Rol { get; set; } = "Musteri";
    }
}