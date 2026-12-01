using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("categorias")]
[Index("Identificador", Name = "identificador", IsUnique = true)]
public partial class Categoria
{
    [Key]
    [Column("id_categoria")]
    public int IdCategoria { get; set; }

    [Column("identificador", TypeName = "enum('PITCH','BEHIND','SPOT','SOCIO')")]
    public string Identificador { get; set; } = null!;

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("hashtag")]
    [StringLength(50)]
    public string Hashtag { get; set; } = null!;

    [Column("tipo_evaluacion", TypeName = "enum('METRICAS','JURADO')")]
    public string TipoEvaluacion { get; set; } = null!;

    [InverseProperty("Categoria")]
    public virtual ICollection<Participacion> Participaciones { get; set; } = new List<Participacion>();
}
