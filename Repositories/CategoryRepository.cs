using BaseConhecimentoSimpliss.Data;
using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BaseConhecimentoSimpliss.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Category categoria)
        {
            await _context.Categories.AddAsync(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Category categoria)
        {
            _context.Categories.Remove(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task Edit(Category categoria)
        {
            _context.Categories.Update(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Category>> FindAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> FindByIdAsync(int id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
