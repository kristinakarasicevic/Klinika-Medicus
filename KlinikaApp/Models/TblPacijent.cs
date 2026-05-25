using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KlinikaApp.Models;

[Table("tblPacijent")]
[Index("Jmbg", Name = "UQ__tblPacij__07FF7DCCB5F6E4B9", IsUnique = true)]
public partial class TblPacijent
{
    [Key]
    [Column("PacijentID")]
    public int PacijentId { get; set; }

    [Column("JMBG")]
    [StringLength(13)]
    public string Jmbg { get; set; } = null!;

    //TODO: Promeniti da ne bude null
    [StringLength(100)]
    public string? Ime { get; set; }

    //TODO: Promeniti da ne bude null   
    [StringLength(100)]
    public string? Prezime { get; set; }

    public DateOnly DatumRodjenja { get; set; }

    [StringLength(150)]
    public string? Adresa { get; set; }

    [InverseProperty("Pacijent")]
    public virtual TblKarton? TblKarton { get; set; }

    [InverseProperty("Pacijent")]
    public virtual ICollection<TblTermin?> TblTermins { get; set; } = new List<TblTermin?>();
}
