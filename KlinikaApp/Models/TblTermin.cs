using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KlinikaApp.Models;

[Table("tblTermin")]
public partial class TblTermin
{
    [Key]
    [Column("TerminID")]
    public int TerminId { get; set; }

    [Column("PacijentID")]
    public int PacijentId { get; set; }

    [Column("DoktorID")]
    public int DoktorId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime VremePocetka { get; set; }

    public int TrajanjeMinuta { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [ForeignKey("DoktorId")]
    [InverseProperty("TblTermins")]
    public virtual TblKorisnik? Doktor { get; set; }

    [ForeignKey("PacijentId")]
    [InverseProperty("TblTermins")]
    public virtual TblPacijent? Pacijent { get; set; }

    [InverseProperty("Termin")]
    public virtual TblIzvestaj? TblIzvestaj { get; set; }
}
