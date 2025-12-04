using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        public string Nombre { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        // El hash de contraseña.
        public string ContrasenaHash { get; set; }

        public string Telefono { get; set; }
        public bool Activo { get; set; } = true;

        public string Rol { get; set; }        // "Admin", "Cliente", etc.
        public string TipoUsuario { get; set; } // opcional según tu lógica

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}

