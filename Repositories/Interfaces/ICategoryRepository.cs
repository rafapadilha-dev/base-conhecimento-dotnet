using BaseConhecimentoSimpliss.Models;

namespace BaseConhecimentoSimpliss.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> FindAllAsync();
        Task<Category?> FindByIdAsync(int id);
        Task AddAsync(Category categoria);
        Task Edit(Category categoria);
        Task Delete(Category categoria);
    }
}
