using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelSecure.Core.Entities;

namespace TravelSecure.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<UserEntity?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(UserEntity user);
        Task UpdateAsync(UserEntity user);
        Task<UserEntity?> GetByIdAsync(int id);
    }
}
