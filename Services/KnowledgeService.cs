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
        private readonly IWebHostEnvironment _env;

        public KnowledgeService(IKnowledgeRepository knowledgeRepository, AppDbContext context, IWebHostEnvironment env)
        {
            _knowledgeRepository = knowledgeRepository;
            _context = context;
            _env = env;
        }

        public async Task Add(Knowledge knowledge, int idUser, IEnumerable<IFormFile>? attachments)
        {
            knowledge.IdUser = idUser;

            await _knowledgeRepository.Add(knowledge);

            if (attachments != null && attachments.Any(a => a.Length > 0))
            {
                await SaveAttachmentsAsync(knowledge.Id, attachments);

                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> Edit(Knowledge conhecimento, List<int>? attachmentsToRemove, List<IFormFile>? attachmentsToAdd)
        {
            var knowledgeDatabase = await _knowledgeRepository.FindByIdAsync(conhecimento.Id);

            if (knowledgeDatabase == null)
                return false;

            knowledgeDatabase.IdCategory = conhecimento.IdCategory;
            knowledgeDatabase.Title = conhecimento.Title;
            knowledgeDatabase.ProblemDescription = conhecimento.ProblemDescription;
            knowledgeDatabase.KeyWords = conhecimento.KeyWords;
            knowledgeDatabase.Answer = conhecimento.Answer;
            knowledgeDatabase.RelatedSystem = conhecimento.RelatedSystem;
            knowledgeDatabase.Procedure = conhecimento.Procedure;
            knowledgeDatabase.Route = conhecimento.Route;

            if (attachmentsToRemove != null && attachmentsToRemove.Any())
            {
                await RemoveAttachmentsAsync(knowledgeDatabase.Id, attachmentsToRemove);
            }

            if (attachmentsToAdd != null && attachmentsToAdd.Any(a => a.Length > 0))
            {
                await SaveAttachmentsAsync(knowledgeDatabase.Id, attachmentsToAdd);
            }

            await _context.SaveChangesAsync();

            return true;
        }

        private string GetAttachmentsFolder()
        {
            return Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "conhecimentos");
        }


        private async Task RemoveAttachmentsAsync(int knowledgeId, List<int> attachmentIdsToRemove)
        {
            var attachmentsToRemove = await _context.Attachments
                .Where(a => a.IdKnowledge == knowledgeId && attachmentIdsToRemove.Contains(a.Id))
                .ToListAsync();

            var folder = GetAttachmentsFolder();

            foreach (var attachment in attachmentsToRemove)
            {
                var physicalFileName = Path.GetFileName(attachment.FilePath);

                if (!string.IsNullOrEmpty(physicalFileName))
                {
                    var physicalPath = Path.Combine(folder, physicalFileName);

                    if (File.Exists(physicalPath))
                    {
                        File.Delete(physicalPath);
                    }
                }

                _context.Attachments.Remove(attachment);
            }
        }


        private async Task SaveAttachmentsAsync(int knowledgeId, IEnumerable<IFormFile> attachments)
        {
            var folder = GetAttachmentsFolder();

            Directory.CreateDirectory(folder);

            foreach (var file in attachments)
            {
                if (file.Length == 0) continue;

                var generatedName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var relativePath = $"/uploads/conhecimentos/{generatedName}";

                await using var stream = File.Create(Path.Combine(folder, generatedName));
                await file.CopyToAsync(stream);

                var originalName = Path.GetFileName(file.FileName);

                await _context.Attachments.AddAsync(new Attachment
                {
                    IdKnowledge = knowledgeId,
                    Name = originalName,
                    FilePath = relativePath
                });
            }
        }
    }
}
