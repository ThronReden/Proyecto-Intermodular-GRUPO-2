using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("administradores")]
[Index("UsuarioId", Name = "uq_administrador_usuario", IsUnique = true)]
public partial class Administrador
{
    [Key]
    [Column("id_administrador")]
    public int IdAdministrador { get; set; }

    [Column("usuario_id")]
    public int UsuarioId { get; set; }

    [ForeignKey("UsuarioId")]
    [InverseProperty("Administrador")]
    public virtual Usuario Usuario { get; set; } = null!;
}
