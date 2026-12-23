
using System.ComponentModel.DataAnnotations;

namespace MagazaProjesi.Models
{
    public class Iletisim
    {
        [Key]
        public int IletisimId { get; set; }

        public string? Ad { get; set; }

        public string? Soyad { get; set; }

        public string? MailAdresi { get; set; }

        public string? Konu { get; set; }

        public string? Mesaj { get; set; }
    }
}
