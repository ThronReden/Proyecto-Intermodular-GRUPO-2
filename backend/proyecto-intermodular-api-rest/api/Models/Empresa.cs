using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("empresas")]
[Index("UsuarioId", Name = "uq_empresa_usuario", IsUnique = true)]
public partial class Empresa
{
    [Key]
    [Column("id_empresa")]
    public int IdEmpresa { get; set; }

    [Column("usuario_id")]
    public int UsuarioId { get; set; }

    [Column("descripcion")]
    [StringLength(1000)]
    public string? Descripcion { get; set; }

    [Column("telefono")]
    [StringLength(20)]
    public string? Telefono { get; set; }

    [Column("logo_dir")]
    [StringLength(255)]
    public string? LogoDir { get; set; }

    [Column("video_dir")]
    [StringLength(255)]
    public string? VideoDir { get; set; }

    [Column("enlace_meet")]
    [StringLength(500)]
    public string? EnlaceMeet { get; set; }

    [InverseProperty("Empresa")]
    public virtual ICollection<Catalogo> Catalogos { get; set; } = new List<Catalogo>();

    [InverseProperty("Empresa")]
    public virtual ICollection<Participacion> Participaciones { get; set; } = new List<Participacion>();

    [ForeignKey("UsuarioId")]
    [InverseProperty("Empresa")]
    public virtual Usuario Usuario { get; set; } = null!;
}
