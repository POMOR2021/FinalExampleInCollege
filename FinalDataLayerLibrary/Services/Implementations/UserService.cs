using FinalDataLayerLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FinalDataLayerLibrary.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(FinalUser user) // Метод добавления пользователя
        {
            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string fullName) // Метод удаления пользователя
        {
            var user = await _context.User.FindAsync(fullName);
            if (user is not null)
            {
                _context.User.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<FinalUser>> GetAllUserAsync() // Метод получения пользователей
        {
            return await _context.User.ToListAsync();
        }

        public async Task<FinalUser> GetUserByIdAsync(string fullName) // Метод добавления пользователя по номеру
        {
            return await _context.User.FindAsync(fullName);
        }

        public async Task UpdateAsync(string fullName, FinalUser updatedUser) // Метод обновления пользователя
        {
            var user = await _context.User.FindAsync(fullName);
            if (user is not null)
            {
                user.Login = updatedUser.Login;
                user.Role = updatedUser.Role;
                user.FullName = updatedUser.FullName;
                user.Password = updatedUser.Password;
                await _context.SaveChangesAsync();
            }
        }
    }
}
