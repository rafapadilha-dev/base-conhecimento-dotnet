using BaseConhecimentoSimpliss.Models;

namespace BaseConhecimentoSimpliss.Services.Interfaces
{
    public interface IConhecimentoService
    {
        Task Add(Knowledge conhecimento, int idResponsavel, IEnumerable<IFormFile>? anexos);
        Task<bool> Edit(Knowledge conhecimento, List<int>? anexosRemover, List<IFormFile>? novosAnexos);
    }
}
