using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelSecure.Core.Entities
{
    /// <summary>
    /// Entidad de dominio que representa información meteorológica de una ubicación.
    /// 
    /// Esta entidad encapsula todos los datos climáticos obtenidos de una API de clima
    /// (como OpenWeatherMap) para una ciudad específica. Se utiliza para consultas de
    /// información meteorológica en tiempo real dentro de la aplicación TravelSecure.
    /// 
    /// Responsabilidades:
    /// - Almacenar información detallada del clima para una ubicación específica
    /// - Proporcionar datos geográficos (coordenadas, país, zona horaria)
    /// - Servir como modelo de transferencia de datos (DTO) desde servicios externos
    /// 
    /// Propiedades:
    /// - Name: Nombre de la ciudad
    /// - Country: Código del país (ISO 3166-1 alpha-2)
    /// - Temp: Temperatura actual en grados Celsius
    /// - FeelsLike: Sensación térmica en grados Celsius
    /// - Humidity: Humedad relativa en porcentaje
    /// - Description: Descripción textual del estado del clima
    /// - WindSpeed: Velocidad del viento en m/s
    /// - Pressure: Presión atmosférica en hPa
    /// - Visibility: Visibilidad en metros
    /// - Timezone: Zona horaria en segundos respecto a UTC
    /// - Latitude: Latitud de la ubicación
    /// - Longitude: Longitud de la ubicación
    /// </summary>
    public class WeatherEntity
    {

            public string Name { get; set; } = null!;

            public string Country { get; set; } = null!;

            public decimal Temp { get; set; }

            public decimal FeelsLike { get; set; }

            public int Humidity { get; set; }

            public string Description { get; set; } = null!;

            public decimal WindSpeed { get; set; }

            public int Pressure { get; set; }

            public int Visibility { get; set; }

            public int Timezone { get; set; }

            public double Latitude { get; set; }

            public double Longitude { get; set; }

    }
}
