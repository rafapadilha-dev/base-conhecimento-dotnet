using BaseConhecimentoSimpliss.Data;
using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using BaseConhecimentoSimpliss.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BaseConhecimentoSimpliss.Services
{
    public class KnowledgeService : IKnowledgeService
    {
        private const long MaxAttachmentSizeBytes = 10L * 1024 * 1024;

        private readonly IKnowledgeRepository _knowledgeRepository;
        private readonly AppDbContext _context;

        public KnowledgeService(IKnowledgeRepository knowledgeRepository, AppDbContext context, IWebHostEnvironment env)
        {
            _knowledgeRepository = knowledgeRepository;
            _context = context;
        }

        public async Task Add(Knowledge knowledge, int idUser, List<IFormFile>? attachments)
        {
            ValidateAttachments(attachments);

            knowledge.IdUser = idUser;
            TrimKnowledgeFields(knowledge);

            await _knowledgeRepository.Add(knowledge);

            if (attachments != null)
            {
                await AddAttachmentsAsync(knowledge.Id, attachments);
            }
        }

        public async Task<bool> Edit(Knowledge knowledge, List<IFormFile>? attachmentsToAdd, List<int>? attachmentsIdToRemove)
        {
            ValidateAttachments(attachmentsToAdd);

            var knowledgeDatabase = await _knowledgeRepository.FindByIdAsync(knowledge.Id);

            if (knowledgeDatabase == null)
                return false;

            TrimKnowledgeFields(knowledge);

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
                await AddAttachmentsAsync(knowledge.Id, attachmentsToAdd);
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

        private static void ValidateAttachments(IEnumerable<IFormFile>? attachments)
        {
            var validFiles = attachments?.Where(f => f is { Length: > 0 }).ToList();
            if (validFiles is not { Count: > 0 }) return;

            if (validFiles.Any(f => f.Length > MaxAttachmentSizeBytes))
                throw new InvalidOperationException("Cada anexo deve ter no máximo 10 MB.");

            if (validFiles.Sum(f => f.Length) > MaxAttachmentSizeBytes)
                throw new InvalidOperationException("O tamanho total dos anexos não pode ultrapassar 10 MB.");
        }

        private async Task AddAttachmentsAsync(int knowledgeId, IEnumerable<IFormFile> files)
        {
            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                var base64Data = $"data:{file.ContentType};base64,{Convert.ToBase64String(ms.ToArray())}";

                await _context.AddAsync(new Attachment
                {
                    IdKnowledge = knowledgeId,
                    Name = file.FileName?.Trim() ?? string.Empty,
                    Base64Data = base64Data
                });

                await _context.SaveChangesAsync();
            }
        }

        private static void TrimKnowledgeFields(Knowledge knowledge)
        {
            knowledge.Title = knowledge.Title?.Trim() ?? string.Empty;
            knowledge.ProblemDescription = knowledge.ProblemDescription?.Trim() ?? string.Empty;
            knowledge.KeyWords = knowledge.KeyWords?.Trim() ?? string.Empty;
            knowledge.Answer = knowledge.Answer?.Trim() ?? string.Empty;
            knowledge.RelatedSystem = knowledge.RelatedSystem?.Trim() ?? string.Empty;
            knowledge.Procedure = knowledge.Procedure?.Trim() ?? string.Empty;
            knowledge.Route = knowledge.Route?.Trim() ?? string.Empty;
        }
    }
}