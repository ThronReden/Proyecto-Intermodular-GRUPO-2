using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("catalogos")]
[Index("EmpresaId", Name = "empresa_id")]
public partial class Catalogo
{
    [Key]
    [Column("id_catalogo")]
    public int IdCatalogo { get; set; }

    [Column("empresa_id")]
    public int EmpresaId { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [ForeignKey("EmpresaId")]
    [InverseProperty("Catalogos")]
    public virtual Empresa Empresa { get; set; } = null!;

    [InverseProperty("Catalogo")]
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
