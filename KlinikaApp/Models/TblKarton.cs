using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KlinikaApp.Models;

[Table("tblKarton")]
[Index("PacijentId", Name = "UQ__tblKarto__7471C17C925DB266", IsUnique = true)]
public partial class TblKarton
{
    [Key]
    [Column("KartonID")]
    public int KartonId { get; set; }

    [Column("PacijentID")]
    public int PacijentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DatumKreiranja { get; set; }

    [StringLength(500)]
    public string? HronicneBolesti { get; set; }

    [StringLength(300)]
    public string? Alergije { get; set; }

    [StringLength(500)]
    public string? Napomena { get; set; }

    [ForeignKey("PacijentId")]
    [InverseProperty("TblKarton")]
    public virtual TblPacijent? Pacijent { get; set; }

    [InverseProperty("Karton")]
    public virtual ICollection<TblIzvestaj?> TblIzvestajs { get; set; } = new List<TblIzvestaj?>();
}
