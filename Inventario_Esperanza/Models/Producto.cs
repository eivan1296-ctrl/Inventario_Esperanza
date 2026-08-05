namespace Inventario_Esperanza.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Productos")]
    public partial class Producto
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Producto()
        {
            Movimientos = new HashSet<Movimiento>();
        }

        public int ProductoId { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public int CategoriaId { get; set; }

        public int? ProveedorId { get; set; }

        public int Stock { get; set; }

        public int StockMinimo { get; set; }

        [StringLength(20)]
        public string UnidadMedida { get; set; }

        public decimal PrecioCompra { get; set; }

        public decimal PrecioVenta { get; set; }

        [StringLength(30)]
        public string Estado { get; set; }

        public DateTime? FechaCreacion { get; set; }

        public virtual Categoria Categoria { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Movimiento> Movimientos { get; set; }

        public virtual Proveedore Proveedore { get; set; }
    }
}
