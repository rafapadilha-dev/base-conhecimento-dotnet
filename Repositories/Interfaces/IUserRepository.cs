using BaseConhecimentoSimpliss.Models;

namespace BaseConhecimentoSimpliss.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> FindAllAsync();
        Task<User?> FindByIdAsync(int id);
        Task<User?> FindByCpfAsync(string cpf);
        Task AddAsync(User user);
        Task Edit(User user);
        Task Delete(User user);
    }
}
