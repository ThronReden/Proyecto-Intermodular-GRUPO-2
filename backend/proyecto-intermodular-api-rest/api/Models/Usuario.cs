using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("usuarios")]
[Index("Email", Name = "Email", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [StringLength(255)]
    public string Contrasena { get; set; } = null!;

    [InverseProperty("Usuario")]
    public virtual Administrador? Administrador { get; set; }

    [InverseProperty("Usuario")]
    public virtual Empresa? Empresa { get; set; }

    [InverseProperty("Usuario")]
    public virtual Visitante? Visitante { get; set; }
}
