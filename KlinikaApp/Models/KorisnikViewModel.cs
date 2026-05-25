using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KlinikaApp.Models;

public class KorisnikViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Ime { get; set; }

    [Required]
    [StringLength(50)]
    public string Prezime { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [DataType(DataType.Password)]
    public string? Lozinka { get; set; } // samo za unos u formi

    [Compare("Lozinka", ErrorMessage = "Lozinke se ne poklapaju.")]
    public string? PotvrdaLozinke { get; set; }


    [StringLength(30)]
    public string? Telefon { get; set; }

    [Display(Name = "Uloga")]
    public int UlogaId { get; set; }

    // Biografija korisnika
    [MaxLength(2000)]
    public string? Biografija { get; set; }
}
