using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelSecure.Core
{
    /// <summary>
    /// Clase de extensión que configura la inyección de dependencias para la capa Core.
    /// 
    /// Esta clase proporciona un método de extensión que se utiliza en el Program.cs de la API
    /// para registrar los servicios y dependencias específicos de la capa Core.
    /// 
    /// Responsabilidades:
    /// - Proporcionar una forma centralizada y limpia de registrar servicios de Core
    /// - Seguir el patrón de extensión de IServiceCollection
    /// - Facilitar la organización y mantenimiento de las configuraciones de DI
    /// 
    /// Métodos:
    /// - AddCoreDI: Método de extensión que realiza el registro de servicios.
    ///   Actualmente actúa como punto de extensión para futuras configuraciones.
    /// 
    /// Nota: En la capa Core, generalmente no se registran servicios concretos aquí,
    /// ya que esta capa solo contiene interfaces y entidades. El registro de implementaciones
    /// concretas se realiza en Infrastructure y Application.
    /// </summary>
    public static class DependencyInyection
    {
        public static IServiceCollection AddCoreDI(this IServiceCollection services)
        {
            return services;
        }
    }
}
