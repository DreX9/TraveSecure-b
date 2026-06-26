using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelSecure.Core.Entities
{
    /// <summary>
    /// Entidad de dominio que representa un usuario en el sistema TravelSecure.
    /// 
    /// Esta entidad encapsula toda la información relacionada con un usuario, incluyendo
    /// datos personales y credenciales de autenticación. Se utiliza como base para todas
    /// las operaciones relacionadas con usuarios en la aplicación.
    /// 
    /// Responsabilidades:
    /// - Almacenar información de identidad del usuario (nombre, apellido, email)
    /// - Gestionar credenciales de autenticación (contraseña, refresh token)
    /// - Servir como modelo de datos para operaciones de persistencia
    /// 
    /// Propiedades:
    /// - Id: Identificador único del usuario en la base de datos
    /// - Name: Nombre del usuario
    /// - Lastname: Apellido del usuario
    /// - Email: Correo electrónico único del usuario (se utiliza para login)
    /// - Password: Contraseña encriptada del usuario
    /// - RefreshToken: Token JWT de refresco para renovar sesiones (nullable)
    /// </summary>
    public class UserEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
    }
}
