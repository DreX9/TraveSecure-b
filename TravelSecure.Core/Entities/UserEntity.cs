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
    /// Esta entidad encapsula la información relacionada con un usuario necesaria para
    /// autenticación y registro. Se ha estandarizado el nombre completo en una sola
    /// propiedad "Name" y se han añadido atributos requeridos para conducción y empresa.
    /// 
    /// Propiedades relevantes:
    /// - Id: Identificador único del usuario en la base de datos
    /// - Name: Nombre completo del usuario (se elimina Lastname)
    /// - Email: Correo electrónico único del usuario (se usa para login)
    /// - Password: Contraseña encriptada del usuario
    /// - Dni: Documento nacional de identidad (8 dígitos)
    /// - License: Categoría de licencia de conducir (enum)
    /// - TransportCompany: Empresa de transporte a la que pertenece el usuario
    /// - RefreshToken: Token JWT de refresco para renovar sesiones (nullable)
    /// </summary>
    public enum LicenseCategory
    {
        MotoMototaxi,
        AutoCamioneta,
        CamionMediano,
        Semiarticulado,
        CombinadoConvoy
    }

    public class UserEntity
    {
        public int Id { get; set; }

        // Nombre completo del usuario. Se utiliza en lugar de separar nombre/apellidos.
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Contraseña (almacenada de forma segura/encriptada fuera de esta entidad).
        public string Password { get; set; } = string.Empty;

        // DNI: 8 dígitos. Mantener como string para preservar ceros iniciales si los hubiera.
        public string Dni { get; set; } = string.Empty;

        // Categoría de licencia de conducir. Nullable por compatibilidad con usuarios sin licencia.
        public LicenseCategory? License { get; set; }

        // Empresa de transporte a la que pertenece el usuario (si aplica).
        public string TransportCompany { get; set; } = string.Empty;

        // Token de refresco para renovación de sesiones. Se mantiene sin cambios.
        public string? RefreshToken { get; set; }
    }
}
