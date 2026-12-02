using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Table("productos")]
[Index("CatalogoId", Name = "catalogo_id")]
[Index("Referencia", Name = "referencia", IsUnique = true)]
public partial class Producto
{
    [Key]
    [Column("id_producto")]
    public int IdProducto { get; set; }

    [Column("catalogo_id")]
    public int CatalogoId { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("foto_dir")]
    [StringLength(255)]
    public string? FotoDir { get; set; }

    [Column("precio")]
    [Precision(10)]
    public decimal Precio { get; set; }

    [Column("referencia")]
    [StringLength(50)]
    public string Referencia { get; set; } = null!;

    [ForeignKey("CatalogoId")]
    [InverseProperty("Productos")]
    public virtual Catalogo Catalogo { get; set; } = null!;
}
