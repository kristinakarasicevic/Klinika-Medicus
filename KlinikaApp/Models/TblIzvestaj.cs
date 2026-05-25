using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KlinikaApp.Models;

[Table("tblIzvestaj")]
[Index("TerminId", Name = "UQ__tblIzves__42126CB462A5166F", IsUnique = true)]
public partial class TblIzvestaj
{
    [Key]
    [Column("IzvestajID")]
    public int IzvestajId { get; set; }

    [Column("TerminID")]
    public int TerminId { get; set; }

    [Column("DoktorID")]
    public int DoktorId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Datum { get; set; }

    [StringLength(200)]
    public string? Dijagnoza { get; set; }

    [StringLength(300)]
    public string? Terapija { get; set; }

    [StringLength(300)]
    public string? Napomena { get; set; }

    [Column("KartonID")]
    public int KartonId { get; set; }

    [ForeignKey("DoktorId")]
    [InverseProperty("TblIzvestajs")]
    public virtual TblKorisnik? Doktor { get; set; }

    [ForeignKey("KartonId")]
    [InverseProperty("TblIzvestajs")]
    public virtual TblKarton? Karton { get; set; }

    [ForeignKey("TerminId")]
    [InverseProperty("TblIzvestaj")]
    public virtual TblTermin? Termin { get; set; }
}
