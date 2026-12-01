using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("visitantes")]
[Index("UsuarioId", Name = "uq_visitante_usuario", IsUnique = true)]
public partial class Visitante
{
    [Key]
    [Column("id_visitante")]
    public int IdVisitante { get; set; }

    [Column("usuario_id")]
    public int UsuarioId { get; set; }

    [StringLength(100)]
    public string Apellidos { get; set; } = null!;

    [InverseProperty("Visitante")]
    public virtual Jurado? Jurado { get; set; }

    [ForeignKey("UsuarioId")]
    [InverseProperty("Visitante")]
    public virtual Usuario Usuario { get; set; } = null!;
}
