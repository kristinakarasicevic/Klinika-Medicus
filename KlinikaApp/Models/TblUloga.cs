using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KlinikaApp.Models;

[Table("tblUloga")]
public partial class TblUloga : IdentityRole<int>
{
    [Key]
    [Column("UlogaID")]
    public override int Id { get; set; }

    [StringLength(50)]
    [Column("Naziv")]
    public override string Name { get; set; } //mora da se poklapa sa rolename u IdentityRole

    public override string NormalizedName { get; set; }

    public override string? ConcurrencyStamp { get; set; }

    [InverseProperty("Uloga")]
    public virtual ICollection<TblKorisnik> TblKorisniks { get; set; } = new List<TblKorisnik>();
}
