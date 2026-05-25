using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KlinikaApp.Models;

[Table("tblKorisnik")]
[Index("Email", Name = "UQ__tblKoris__A9D105346F3A3743", IsUnique = true)] //email mora bude jedinstven za svakog korisnika

public partial class TblKorisnik : IdentityUser<int>
{
    [Key]
    [Column("KorisnikID")]
    public override int Id { get; set; } //mora da se poklapa sa UserId u IdentityUser

    [StringLength(50)]
    public string Ime { get; set; }

    [StringLength(50)]
    public string Prezime { get; set; }

    public override string UserName { get; set; }

    [StringLength(100)]
    public override string Email { get; set; } //mora da se poklapa sa Email u IdentityUser

    [Column("NormalizedUserName")]
    public override string NormalizedUserName { get; set; }

    [Column("NormalizedEmail")]
    public override string NormalizedEmail { get; set; }

    [Column("PasswordHash")]
    public override string? PasswordHash { get; set; }

    [Column("SecurityStamp")]
    public override string? SecurityStamp { get; set; }
    [StringLength(30)]
    public string? Telefon { get; set; }

    [Column("UlogaID")]
    public int UlogaId { get; set; }

    //slika korisnika
    [Column(TypeName = "varbinary(max)")]
    public byte[]? Slika { get; set; }

    // Biografija korisnika
    [MaxLength(2000)]
    public string? Biografija { get; set; }

    [InverseProperty("Doktor")]
    public virtual ICollection<TblIzvestaj?> TblIzvestajs { get; set; } = new List<TblIzvestaj?>();

    [InverseProperty("Doktor")]
    public virtual ICollection<TblTermin?> TblTermins { get; set; } = new List<TblTermin?>();

    [ForeignKey("UlogaId")]
    [InverseProperty("TblKorisniks")]
    public virtual TblUloga? Uloga { get; set; }
    [NotMapped] public override bool EmailConfirmed { get; set; }
    [NotMapped] public override string ConcurrencyStamp { get; set; }
    [NotMapped] public override string PhoneNumber { get; set; }
    [NotMapped] public override bool PhoneNumberConfirmed { get; set; }
    [NotMapped] public override bool TwoFactorEnabled { get; set; }
    [NotMapped] public override bool LockoutEnabled { get; set; }
    [NotMapped] public override DateTimeOffset? LockoutEnd { get; set; }
    [NotMapped] public override int AccessFailedCount { get; set; }
}
