using BaseConhecimentoSimpliss.Data;
using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using BaseConhecimentoSimpliss.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BaseConhecimentoSimpliss.Services
{
    public class KnowledgeService : IKnowledgeService
    {
        private readonly IKnowledgeRepository _knowledgeRepository;
        private readonly AppDbContext _context;

        public KnowledgeService(IKnowledgeRepository knowledgeRepository, AppDbContext context, IWebHostEnvironment env)
        {
            _knowledgeRepository = knowledgeRepository;
            _context = context;
        }

        public async Task Add(Knowledge knowledge, int idUser, List<IFormFile>? attachments)
        {
            knowledge.IdUser = idUser;

            await _knowledgeRepository.Add(knowledge);

            if (attachments == null)
            {
                return;
            }

            foreach (var file in attachments)
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                var base64Data = $"data:{file.ContentType};base64,{Convert.ToBase64String(ms.ToArray())}";

                await _context.AddAsync(new Attachment
                {
                    IdKnowledge = knowledge.Id,
                    Name = file.FileName,
                    Base64Data = base64Data
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> Edit(Knowledge knowledge, List<IFormFile>? attachmentsToAdd, List<int>? attachmentsIdToRemove)
        {
            var knowledgeDatabase = await _knowledgeRepository.FindByIdAsync(knowledge.Id);

            if (knowledgeDatabase == null)
                return false;

            knowledgeDatabase.IdCategory = knowledge.IdCategory;
            knowledgeDatabase.Title = knowledge.Title;
            knowledgeDatabase.ProblemDescription = knowledge.ProblemDescription;
            knowledgeDatabase.KeyWords = knowledge.KeyWords;
            knowledgeDatabase.Answer = knowledge.Answer;
            knowledgeDatabase.RelatedSystem = knowledge.RelatedSystem;
            knowledgeDatabase.Procedure = knowledge.Procedure;
            knowledgeDatabase.Route = knowledge.Route;

            await _context.SaveChangesAsync();

            if (attachmentsToAdd != null)
            {
                foreach (var file in attachmentsToAdd)
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    var base64Data = $"data:{file.ContentType};base64,{Convert.ToBase64String(ms.ToArray())}";

                    await _context.AddAsync(new Attachment
                    {
                        IdKnowledge = knowledge.Id,
                        Name = file.FileName,
                        Base64Data = base64Data
                    });

                    await _context.SaveChangesAsync();
                }
            }

            if (attachmentsIdToRemove != null)
            {
                foreach (var attachmentId in attachmentsIdToRemove)
                {
                    var attachment = await _context.Attachments
                        .FirstOrDefaultAsync(a => a.Id == attachmentId && a.IdKnowledge == knowledge.Id);

                    if (attachment != null)
                    {
                        _context.Attachments.Remove(attachment);
                    }
                }

                await _context.SaveChangesAsync();
            }

            return true;
        }
    }
}
