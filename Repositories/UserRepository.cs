using BaseConhecimentoSimpliss.Data;
using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BaseConhecimentoSimpliss.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task Edit(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<List<User>> FindAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> FindByCpfAsync(string cpf)
        {
            return await _context.Users.FirstOrDefaultAsync(c => c.Cpf == cpf);
        }

        public async Task<User?> FindByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
