using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Models.ViewModel;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using BaseConhecimentoSimpliss.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace BaseConhecimentoSimpliss.Controllers
{
    public class KnowledgeController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IKnowledgeRepository _knowledgeRepository;
        private readonly IKnowledgeService _knowledgeService;

        private const long MaxTotalRequestBytes = 25L * 1024 * 1024;

        public KnowledgeController(ICategoryRepository categoryRepository,
            IKnowledgeRepository knowledgeRepository, IKnowledgeService knowledgeService)
        {
            _categoryRepository = categoryRepository;
            _knowledgeRepository = knowledgeRepository;
            _knowledgeService = knowledgeService;
        }

        // GET : Knowledge
        public async Task<IActionResult> Index(string field = "Todos", string status = "Todos", string? term = null)
        {
            var knowledge = await _knowledgeRepository.FindAllAsync(field, status, term);

            ViewBag.Field = field;
            ViewBag.Status = status;
            ViewBag.Term = term;

            return View(knowledge);
        }

        // GET : Knowledge/Read/{id}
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

        // GET : Knowledge/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var knowledge = await _knowledgeRepository.FindByIdAsync(id);

            if (knowledge == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync(knowledge.IdCategory);

            ViewBag.Attachment = await _knowledgeRepository.FindAttachmentByKnowledge(id);

            return View(knowledge);
        }

        // GET : Knowledge/Create
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();

            return View();
        }

        // POST : Knowledge/Create
        [HttpPost]
        [RequestSizeLimit(MaxTotalRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxTotalRequestBytes)]
        public async Task<IActionResult> Create(Knowledge knowledge, List<IFormFile>? attachments)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(knowledge.IdCategory);
                return View(knowledge);
            }

            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idClaim, out var idResponsavel))
            {
                return Challenge();
            }

            try
            {
                await _knowledgeService.Add(knowledge, idResponsavel, attachments);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                return BusinessError(
                    "Limite de anexos excedido",
                    ex.Message,
                    Url.Action("Create", "Knowledge")
                );
            }
        }

        // POST : Knowledge/Edit
        [HttpPost]
        [RequestSizeLimit(MaxTotalRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxTotalRequestBytes)]
        public async Task<IActionResult> Edit(Knowledge knowledge, List<IFormFile>? attachmentsToAdd, List<int>? attachmentsIdToRemove)
        {
            if (knowledge is null)
            {
                return BusinessError(
                    "Requisição inválida ou muito grande",
                    "Não foi possível processar os dados enviados. Verifique o tamanho dos anexos e tente novamente.",
                    Url.Action("Index", "Knowledge")
                );
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userIdClaim, out var userId))
            {
                knowledge.IdUser = userId;
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(knowledge.IdCategory);
                ViewBag.Attachment = await _knowledgeRepository.FindAttachmentByKnowledge(knowledge.Id);
                return View("Details", knowledge);
            }

            try
            {
                var updated = await _knowledgeService.Edit(knowledge, attachmentsToAdd, attachmentsIdToRemove);

                if (!updated)
                {
                    return NotFound();
                }

                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                return BusinessError(
                    "Limite de anexos excedido",
                    ex.Message,
                    Url.Action("Details", "Knowledge", new { id = knowledge.Id })
                );
            }
        }

        // POST : Knowledge/Deactivate
        [HttpPost]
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

        // POST : Knowledge/Active
        [HttpPost]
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

        // POST : Knowledge/Delete/{id}
        [HttpPost]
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

        private IActionResult BusinessError(string title, string message, string? returnUrl = null)
        {
            var model = new BusinessErrorViewModel
            {
                Title = title,
                Message = message,
                ReturnUrl = returnUrl ?? Url.Action("Index", "Knowledge")
            };

            return View("BusinessError", model);
        }

        private async Task LoadCategoriesAsync(int? selectedCategoryId = null)
        {
            var categories = await _categoryRepository.FindAllAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        }
    }
}