using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelSecure.Core.Interfaces
{
    /// <summary>
    /// Interfaz que define el contrato para servicios de información meteorológica.
    /// 
    /// Esta interfaz establece la operación necesaria para obtener información climática
    /// de una ubicación específica. Proporciona una abstracción que permite cambiar la
    /// fuente de datos del clima sin afectar la lógica de la aplicación.
    /// 
    /// Responsabilidades:
    /// - Obtener datos meteorológicos en tiempo real para una ciudad específica
    /// - Proporcionar una capa de independencia respecto a la API de clima externa
    /// - Permitir la prueba unitaria mediante mocks o implementaciones alternativas
    /// 
    /// Métodos:
    /// - ObtenerClima: Consulta la información meteorológica para una ciudad y devuelve
    ///   los datos como una cadena JSON o serializada
    /// 
    /// Nota: Esta interfaz se define en Core como contrato, pero su implementación concreta
    /// se encuentra en Infrastructure (WeatherService).
    /// </summary>
    public interface IWeatherService
    {
        Task<string> ObtenerClima(string ciudad);
    }
}
