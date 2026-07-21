using System;

namespace TravelSecure.Core.Entities
{
    /// <summary>
    /// Entidad que representa un incidente reportado por un usuario.
    /// </summary>
    public enum IncidentType
    {
        Trafico,
        Accidente,
        Cierre,
        Clima
    }

    public class IncidentEntity
    {
        public int Id { get; set; }

        /// <summary>
        /// Identificador del usuario que reporta el incidente.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Tipo de incidente (Tráfico, Accidente, Cierre, Clima).
        /// </summary>
        public IncidentType Type { get; set; }

        /// <summary>
        /// Descripción opcional proporcionada por el usuario.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Coordenadas GPS donde ocurre el incidente.
        /// </summary>
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        /// <summary>
        /// Fecha y hora en que se creó el incidente (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
