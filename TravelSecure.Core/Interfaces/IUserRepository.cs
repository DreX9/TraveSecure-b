using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelSecure.Core.Entities;

namespace TravelSecure.Core.Interfaces
{
    /// <summary>
    /// Interfaz que define el contrato del repositorio de usuarios.
    /// 
    /// Esta interfaz establece todas las operaciones de acceso a datos relacionadas con
    /// la entidad UserEntity. Implementa el patrón Repository para abstraer la lógica
    /// de persistencia y proporcionar una capa de independencia entre la lógica de negocio
    /// y el acceso a datos.
    /// 
    /// Responsabilidades:
    /// - Consultar usuarios por email o ID
    /// - Verificar existencia de usuarios
    /// - Crear nuevos usuarios en la base de datos
    /// - Actualizar información de usuarios existentes
    /// 
    /// Métodos:
    /// - GetByEmailAsync: Obtiene un usuario por su dirección de correo electrónico
    /// - EmailExistsAsync: Verifica si un email ya está registrado en el sistema
    /// - AddAsync: Guarda un nuevo usuario en la base de datos
    /// - UpdateAsync: Actualiza un usuario existente
    /// - GetByIdAsync: Obtiene un usuario por su identificador único
    /// 
    /// Nota: Esta interfaz se define en Core como contrato, pero su implementación concreta
    /// se encuentra en Infrastructure (UserRepository).
    /// </summary>
    public interface IUserRepository
    {
        Task<UserEntity?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(UserEntity user);
        Task UpdateAsync(UserEntity user);
        Task<UserEntity?> GetByIdAsync(int id);
    }
}
