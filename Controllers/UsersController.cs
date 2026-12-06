using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Models.ViewModel;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BaseConhecimentoSimpliss.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET : Users
        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.FindAllAsync();
            return View(users);
        }

        // GET : Users/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userRepository.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Name = user.Name,
                Cpf = user.Cpf,
                IsActive = user.IsActive
            };

            return View(model);
        }

        // GET : Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST : Users/Create
        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", user);
            }

            user.Name = user.Name.Trim();
            user.Cpf = user.Cpf.Replace(".", "").Replace("-", "");

            var hasher = new PasswordHasher<User>();

            user.Password = hasher.HashPassword(user, user.Password);

            try
            {
                await _userRepository.AddAsync(user);

                return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
                var businessError = new BusinessErrorViewModel
                {
                    Title = "Operação não permitida",
                    Message = "Já existe usuário com este CPF cadastrado",
                    ReturnUrl = Url.Action("Index", "Users")
                };

                return View("BusinessError", businessError);
            }
        }

        // POST : Users/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Details", model);
            }

            var cpfLimpo = model.Cpf.Trim().Replace(".", "").Replace("-", "");

            if (cpfLimpo.Length != 11 || !cpfLimpo.All(char.IsDigit))
            {
                ModelState.AddModelError("Cpf", "Informe um CPF válido com 11 dígitos numéricos.");
                return View("Details", model);
            }

            var userDb = await _userRepository.FindByIdAsync(model.Id);

            if (userDb == null)
            {
                return NotFound();
            }

            userDb.Name = model.Name.Trim();
            userDb.Cpf = cpfLimpo;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var hasher = new PasswordHasher<User>();
                userDb.Password = hasher.HashPassword(userDb, model.Password);
            }

            try
            {
                await _userRepository.Edit(userDb);

                return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
                var businessError = new BusinessErrorViewModel
                {
                    Title = "Operação não permitida",
                    Message = "Já existe usuário com este CPF cadastrado",
                    ReturnUrl = Url.Action("Index", "Users")
                };

                return View("BusinessError", businessError);
            }
        }

        // POST : Users/Desativar
        [HttpPost]
        public async Task<IActionResult> Deactivate(int id)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idClaim, out var LoggedUserId))
            {
                return Unauthorized();
            }

            if (id == LoggedUserId)
            {
                TempData["ErrorMessage"] = "Não é possível desativar o usuário que está logado";
                return RedirectToAction("Details", new { id });
            }

            var user = await _userRepository.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = false;

            await _userRepository.Edit(user);

            return RedirectToAction("Index");
        }

        // POST : Users/Ativar
        [HttpPost]
        public async Task<IActionResult> Active(int id)
        {
            var user = await _userRepository.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = true;

            await _userRepository.Edit(user);

            return RedirectToAction("Index");
        }

        // POST : Users/Delete/{id}
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idClaim, out var LoggedUserId))
            {
                return Unauthorized();
            }

            if (id == LoggedUserId)
            {
                TempData["ErrorMessage"] = "Não é possível excluir o usuário que está logado";
                return RedirectToAction("Details", new { id });
            }

            var user = await _userRepository.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            try
            {
                await _userRepository.Delete(user);

                return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
                var businessError = new BusinessErrorViewModel
                {
                    Title = "Operação não permitida",
                    Message = "Já existe conhecimentos vinculados a este usuário",
                    ReturnUrl = Url.Action("Index", "Users")
                };

                return View("BusinessError", businessError);
            }
        }
    }
}
