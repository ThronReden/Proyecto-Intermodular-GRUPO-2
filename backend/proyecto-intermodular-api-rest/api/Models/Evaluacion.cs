using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("evaluaciones")]
[Index("JuradoId", Name = "jurado_id")]
[Index("ParticipacionId", "JuradoId", Name = "uq_evaluador_participacion", IsUnique = true)]
public partial class Evaluacion
{
    [Key]
    [Column("id_evaluacion")]
    public int IdEvaluacion { get; set; }

    [Column("participacion_id")]
    public int ParticipacionId { get; set; }

    [Column("jurado_id")]
    public int JuradoId { get; set; }

    [Column("nota_mensaje")]
    [Precision(4)]
    public decimal NotaMensaje { get; set; }

    [Column("nota_creatividad")]
    [Precision(4)]
    public decimal NotaCreatividad { get; set; }

    [Column("nota_audiovisual")]
    [Precision(4)]
    public decimal NotaAudiovisual { get; set; }

    [Column("nota_final")]
    [Precision(4)]
    public decimal? NotaFinal { get; set; }

    [ForeignKey("JuradoId")]
    [InverseProperty("Evaluaciones")]
    public virtual Jurado Jurado { get; set; } = null!;

    [ForeignKey("ParticipacionId")]
    [InverseProperty("Evaluaciones")]
    public virtual Participacion Participacion { get; set; } = null!;
}
