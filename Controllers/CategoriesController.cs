using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Models.ViewModel;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaseConhecimentoSimpliss.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // GET : Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.FindAllAsync();

            return View(categories);
        }

        // GET : Categories/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryRepository.FindByIdAsync(id);

            return View(category);
        }

        // GET : Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST : Categories/Create
        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            category.Name = category.Name.Trim();
            category.Description = category.Description?.Trim();

            try
            {
                await _categoryRepository.AddAsync(category);

                return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
                var businessError = new BusinessErrorViewModel
                {
                    Title = "Operação não permitida",
                    Message = "Já existe está categoria cadastrada",
                    ReturnUrl = Url.Action("Index", "Categories")
                };

                return View("BusinessError", businessError);
            }
        }

        // POST : Categories/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View("Details", category);
            }

            category.Name = category.Name.Trim();
            category.Description = category.Description?.Trim();

            try
            {
                await _categoryRepository.Edit(category);

                return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
                var businessError = new BusinessErrorViewModel
                {
                    Title = "Operação não permitida",
                    Message = "Já existe está categoria cadastrada",
                    ReturnUrl = Url.Action("Index", "Categories")
                };

                return View("BusinessError", businessError);
            }
        }

        // POST : Categories/Delete/{id}
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.FindByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            try
            {
                await _categoryRepository.Delete(category);

                return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
                var businessError = new BusinessErrorViewModel
                {
                    Title = "Operação não permitida",
                    Message = "Já existe conhecimentos vinculados a está categoria",
                    ReturnUrl = Url.Action("Index", "Categories")
                };

                return View("BusinessError", businessError);
            }
        }
    }
}
