using BaseConhecimentoSimpliss.Models;

namespace BaseConhecimentoSimpliss.Services.Interfaces
{
    public interface IKnowledgeService
    {
        Task Add(Knowledge knowledge, int isUser, IEnumerable<IFormFile>? attachments);
        Task<bool> Edit(Knowledge conhecimento, List<int>? attachmentsToRemove, List<IFormFile>? attachmentsToAdd);
    }
}
