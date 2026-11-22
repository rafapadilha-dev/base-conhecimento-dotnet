using BaseConhecimentoSimpliss.Data;
using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using BaseConhecimentoSimpliss.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace BaseConhecimentoSimpliss.Controllers
{
    public class KnowledgeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IKnowledgeRepository _knowledgeRepository;
        private readonly IConhecimentoService _knowledgeService;

        public KnowledgeController(AppDbContext context, ICategoryRepository categoryRepository,
            IKnowledgeRepository knowledgeRepository, IConhecimentoService knowledgeService)
        {
            _context = context;
            _categoryRepository = categoryRepository;
            _knowledgeRepository = knowledgeRepository;
            _knowledgeService = knowledgeService;
        }

        // GET : Conhecimentos
        public async Task<IActionResult> Index(string field = "Todos", string status = "Todos", string? term = null)
        {
            var knowledge = await _knowledgeRepository.FindAllAsync(field, status, term);

            ViewBag.Field = field;
            ViewBag.Status = status;
            ViewBag.Term = term;

            return View(knowledge);
        }

        // GET : Conhecimentos/Read/{id}
        public async Task<IActionResult> Read(int id)
        {
            var knowledge = await _knowledgeRepository.FindByIdAsync(id);

            if (knowledge == null)
            {
                return NotFound();
            }

            ViewBag.CategoryName = knowledge.Category?.Name;

            ViewBag.UserName = knowledge.User?.Name;

            ViewBag.Attachments = await _knowledgeRepository.FindAttachmentByKnowledge(id);

            return View(knowledge);
        }

        // GET : Conhecimentos/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var knowledge = await _knowledgeRepository.FindByIdAsync(id);

            if (knowledge == null)
            {
                return NotFound();
            }

            var categories = await _categoryRepository.FindAllAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", knowledge.IdCategory);

            ViewBag.Attachment = await _knowledgeRepository.FindAttachmentByKnowledge(id);

            return View(knowledge);
        }

        // GET : Conhecimentos/Create
        public async Task<IActionResult> Create()
        {
            await CarregarCategoriasAsync();

            return View();
        }

        // POST : Conhecimentos/Create
        [HttpPost]
        public async Task<IActionResult> Create(Knowledge knowledge, List<IFormFile>? anexos)
        {
            if (!ModelState.IsValid)
            {
                await CarregarCategoriasAsync();
                return View(knowledge);
            }

            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idClaim, out var idResponsavel))
            {
                return Challenge();
            }

            await _knowledgeService.Add(knowledge, idResponsavel, anexos);

            return RedirectToAction("Index");
        }

        // POST : Conhecimentos/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(Knowledge knowledge, List<IFormFile>? novosAnexos, List<int>? anexosRemover)
        {
            if (!ModelState.IsValid)
            {
                await CarregarCategoriasAsync(knowledge.Id);
                return View(knowledge);
            }

            var atualizado = await _knowledgeService.Edit(knowledge, anexosRemover, novosAnexos);

            if (!atualizado)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }

        // POST : Conhecimentos/Desativar
        public async Task<IActionResult> Deactivate(int id)
        {
            var knowledge = await _knowledgeRepository.FindByIdAsync(id);

            if (knowledge == null)
            {
                return NotFound();
            }

            knowledge.IsActive = false;

            await _knowledgeRepository.Edit(knowledge);

            return RedirectToAction("Index");
        }

        // POST : Conhecimentos/Ativar
        public async Task<IActionResult> Active(int id)
        {
            var knowledge = await _knowledgeRepository.FindByIdAsync(id);

            if (knowledge == null)
            {
                return NotFound();
            }

            knowledge.IsActive = true;

            await _knowledgeRepository.Edit(knowledge);

            return RedirectToAction("Index");
        }

        // POST : Conhecimentos/Delete/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var knowledge = await _knowledgeRepository.FindByIdAsync(id);

            if (knowledge == null)
            {
                return NotFound();
            }

            await _knowledgeRepository.Delete(knowledge);

            return RedirectToAction("Index");
        }

        private async Task CarregarCategoriasAsync(int? selectedCategoryId = null)
        {
            var categories = await _categoryRepository.FindAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        }
    }
}
