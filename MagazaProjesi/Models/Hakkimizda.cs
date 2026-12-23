
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagazaProjesi.Models
{
    public class Hakkimizda
    {
        [Key]
        public int HakkimizdaId { get; set; }

        [Column("Hakkimizda")]
        public string? Aciklama { get; set; }
    }
}
