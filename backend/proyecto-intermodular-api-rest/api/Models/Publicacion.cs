using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("publicaciones")]
[Index("ParticipacionId", "Plataforma", Name = "uq_participacion_plataforma", IsUnique = true)]
public partial class Publicacion
{
    [Key]
    [Column("id_publicacion")]
    public int IdPublicacion { get; set; }

    [Column("plataforma", TypeName = "enum('INSTAGRAM','TIKTOK')")]
    public string Plataforma { get; set; } = null!;

    [Column("url_video")]
    [StringLength(500)]
    public string UrlVideo { get; set; } = null!;

    [Column("participacion_id")]
    public int ParticipacionId { get; set; }

    [ForeignKey("ParticipacionId")]
    [InverseProperty("Publicaciones")]
    public virtual Participacion Participacion { get; set; } = null!;
}
