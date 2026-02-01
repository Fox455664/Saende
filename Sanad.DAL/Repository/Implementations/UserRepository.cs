using Microsoft.EntityFrameworkCore;
using Sanad.DAL.Context;
using Sanad.DAL.Entities;
using Sanad.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.DAL.Repository.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly SanadDbContext _context;

        public UserRepository(SanadDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
