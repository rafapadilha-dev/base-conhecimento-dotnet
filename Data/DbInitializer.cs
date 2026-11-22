using BaseConhecimentoSimpliss.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BaseConhecimentoSimpliss.Data
{
    public class DbInitializer
    {
        private readonly AppDbContext _context;

        public DbInitializer(AppDbContext context)
        {
            _context = context;
        }

        public async Task InitializeAsync()
        {
            if (!await _context.Users.AnyAsync())
            {
                var hasher = new PasswordHasher<User>();

                var admin = new User
                {
                    Name = "Rafael Padilha Ferraz",
                    Cpf = "46205149850"
                };

                admin.Password = hasher.HashPassword(admin, "46205149850");

                _context.Users.Add(admin);
                await _context.SaveChangesAsync();
            }
        }
    }
}
