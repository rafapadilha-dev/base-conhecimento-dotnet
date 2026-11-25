using BaseConhecimentoSimpliss.Data;
using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BaseConhecimentoSimpliss.Repositories
{
    public class KnowledgeRepository : IKnowledgeRepository
    {
        private readonly AppDbContext _context;

        public KnowledgeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Knowledge>> FindAllAsync(string field = "Todos", string status = "Todos", string? term = null)
        {
            var query = _context.Knowledge.Include(c => c.Category).Include(c => c.User).AsQueryable();

            if (status == "Inativos")
            {
                query = query.Where(c => !c.IsActive);
            }
            else if (status == "Ativos")
            {
                query = query.Where(c => c.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(term))
            {
                switch (field)
                {
                    case "Titulo":
                        query = query.Where(k => k.Title.Contains(term));
                        break;
                    case "PalavrasChave":
                        query = query.Where(k => k.KeyWords.Contains(term));
                        break;
                    case "Categoria":
                        query = query.Where(k => k.Category != null && k.Category.Name.Contains(term));
                        break;
                    case "Sistema":
                        query = query.Where(k => k.RelatedSystem.Contains(term));
                        break;
                    default:
                        query = query.Where(k =>
                            k.Title.Contains(term) ||
                            k.KeyWords.Contains(term) ||
                            (k.Category != null && k.Category.Name.Contains(term)) ||
                            k.RelatedSystem.Contains(term));
                        break;
                }
            }

            return await query.ToListAsync();
        }

        public async Task<Knowledge?> FindByIdAsync(int id)
        {
            return await _context.Knowledge
                .Include(c => c.Category)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Attachment>> FindAttachmentByKnowledge(int id)
        {
            return await _context.Attachments
                .Where(a => a.IdKnowledge == id)
                .ToListAsync();
        }

        public async Task Add(Knowledge conhecimento)
        {
            await _context.Knowledge.AddAsync(conhecimento);
            await _context.SaveChangesAsync();
        }

        public async Task Edit(Knowledge conhecimento)
        {
            _context.Knowledge.Update(conhecimento);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Knowledge conhecimento)
        {
            _context.Knowledge.Remove(conhecimento);
            await _context.SaveChangesAsync();
        }
    }
}
