using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("participaciones")]
[Index("CategoriaId", Name = "categoria_id")]
[Index("EmpresaId", "CategoriaId", Name = "uq_empresa_categoria", IsUnique = true)]
public partial class Participacion
{
    [Key]
    [Column("id_participacion")]
    public int IdParticipacion { get; set; }

    [Column("empresa_id")]
    public int EmpresaId { get; set; }

    [Column("categoria_id")]
    public int CategoriaId { get; set; }

    [ForeignKey("CategoriaId")]
    [InverseProperty("Participaciones")]
    public virtual Categoria Categoria { get; set; } = null!;

    [ForeignKey("EmpresaId")]
    [InverseProperty("Participaciones")]
    public virtual Empresa Empresa { get; set; } = null!;

    [InverseProperty("Participacion")]
    public virtual ICollection<Evaluacion> Evaluaciones { get; set; } = new List<Evaluacion>();

    [InverseProperty("Participacion")]
    public virtual ICollection<Publicacion> Publicaciones { get; set; } = new List<Publicacion>();
}
