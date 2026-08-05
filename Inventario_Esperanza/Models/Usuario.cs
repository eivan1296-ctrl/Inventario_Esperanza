namespace Inventario_Esperanza.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Usuario
    {
        public int UsuarioId { get; set; }

        [Column("Usuario")]
        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Contrasena { get; set; }

        [Required]
        [StringLength(20)]
        public string Rol { get; set; }

        [StringLength(100)]
        public string NombreCompleto { get; set; }

        public bool? Activo { get; set; }

        public DateTime? FechaCreacion { get; set; }
    }
}
