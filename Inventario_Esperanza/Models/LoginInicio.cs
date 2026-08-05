using System.ComponentModel.DataAnnotations;

namespace Inventario_Esperanza.Models
{
    public class LoginInicio
    {
        [Required(ErrorMessage = "El usuario es requerido")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; }
    }
}