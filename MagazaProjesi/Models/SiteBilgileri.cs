
using System.ComponentModel.DataAnnotations;

namespace MagazaProjesi.Models
{
    public class SiteBilgileri
    {
        [Key]
        public int SiteBilgileriId { get; set; }

        public string? Telefon { get; set; }

        public string? MailAdresi { get; set; }

        public string? Facebook { get; set; }

        public string? X { get; set; }

        public string? Instagram { get; set; }

        public string? Youtube { get; set; }
    }
}
