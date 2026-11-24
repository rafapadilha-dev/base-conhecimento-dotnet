using BaseConhecimentoSimpliss.Models;

namespace BaseConhecimentoSimpliss.Services.Interfaces
{
    public interface IKnowledgeService
    {
        Task Add(Knowledge knowledge, int isUser, List<IFormFile>? attachments);
        Task<bool> Edit(Knowledge conhecimento, List<IFormFile>? attachmentsToAdd, List<int>? attachmentsIdToRemove);
    }
}
