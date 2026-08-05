namespace Inventario_Esperanza.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Movimientos")]
    public partial class Movimiento
    {
        public int MovimientoId { get; set; }

        public int ProductoId { get; set; }

        [Required]
        [StringLength(50)]
        public string TipoMovimiento { get; set; }

        public int Cantidad { get; set; }

        public DateTime? Fecha { get; set; }

        public virtual Producto Producto { get; set; }
    }
}
