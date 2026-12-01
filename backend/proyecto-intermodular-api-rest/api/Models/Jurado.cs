using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("jurados")]
[Index("VisitanteId", Name = "uq_jurado_visitante", IsUnique = true)]
public partial class Jurado
{
    [Key]
    [Column("id_jurado")]
    public int IdJurado { get; set; }

    [Column("visitante_id")]
    public int VisitanteId { get; set; }

    [InverseProperty("Jurado")]
    public virtual ICollection<Evaluacion> Evaluaciones { get; set; } = new List<Evaluacion>();

    [ForeignKey("VisitanteId")]
    [InverseProperty("Jurado")]
    public virtual Visitante Visitante { get; set; } = null!;
}
