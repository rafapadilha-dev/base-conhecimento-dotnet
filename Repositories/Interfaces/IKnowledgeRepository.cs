using BaseConhecimentoSimpliss.Models;

namespace BaseConhecimentoSimpliss.Repositories.Interfaces
{
    public interface IKnowledgeRepository
    {
        Task<List<Knowledge>> FindAllAsync(string field = "Todos", string status = "Todos", string? term = null);
        Task<Knowledge?> FindByIdAsync(int id);
        Task<List<Attachment>> FindAttachmentByKnowledge(int id);
        Task Add(Knowledge knowledge);
        Task Edit(Knowledge knowledge);
        Task Delete(Knowledge knowledge);
    }
}
