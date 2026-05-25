using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KlinikaApp.Models
{
    [Table("tblKlinika")]
    public class TblKlinika
    {
        [Key]
        [Column("KlinikaID")]
        public int KlinikaId { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Naziv { get; set; }

        [MaxLength(1000)]
        public string? Opis { get; set; }

        [DataType(DataType.Date)]
        public DateTime DatumOsnivanja { get; set; }

        [MaxLength(200)]
        public string? Adresa { get; set; }

        [MaxLength(30)]
        public string? Telefon { get; set; }

        [MaxLength(100)]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        //TODO: promeniti da ne bude nullable, mozda i ostalo
        [MaxLength(200)]
        public string? RadnoVreme { get; set; }
    }
}
