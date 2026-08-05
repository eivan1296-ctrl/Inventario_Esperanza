namespace Inventario_Esperanza.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Proveedore
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Proveedore()
        {
            Productos = new HashSet<Producto>();
        }

        [Key]
        public int ProveedorId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreEmpresa { get; set; }

        [StringLength(100)]
        public string Contacto { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        [StringLength(100)]
        public string CorreoElectronico { get; set; }

        public int? CategoriaId { get; set; }

        [StringLength(250)]
        public string Direccion { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public virtual Categoria Categoria { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Producto> Productos { get; set; }
    }
}
