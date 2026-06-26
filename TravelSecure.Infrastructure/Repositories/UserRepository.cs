using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;
using TravelSecure.Infrastructure.Data;

namespace TravelSecure.Infrastructure.Repositories
{
    /// <summary>
    /// Implementación del repositorio de usuarios. Gestiona todas las operaciones de acceso a datos
    /// para la entidad UserEntity, interactuando directamente con la base de datos a través de Entity Framework.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await _context.UserEntity.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.UserEntity.AnyAsync(u => u.Email == email);
        }

        public async Task AddAsync(UserEntity user)
        {
            await _context.UserEntity.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UserEntity user)
        {
            _context.UserEntity.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<UserEntity?> GetByIdAsync(int id)
        {
            return await _context.UserEntity.FindAsync(id);
        }
    }
}
