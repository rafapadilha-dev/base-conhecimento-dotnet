using BaseConhecimentoSimpliss.Models;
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
            return View(user);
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

            user.Cpf = user.Cpf.Replace(".", "").Replace("-", "");

            var hasher = new PasswordHasher<User>();

            user.Password = hasher.HashPassword(user, user.Password);

            await _userRepository.AddAsync(user);

            return RedirectToAction("Index");
        }

        // POST : Users/Edit
        public async Task<IActionResult> Edit(User user)
        {
            if (!ModelState.IsValid)
            {
                return View("Details", user);
            }

            user.Cpf = user.Cpf.Replace(".", "").Replace("-", "");

            var hasher = new PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, user.Password);

            await _userRepository.Edit(user);

            return RedirectToAction("Index");
        }

        // POST : Users/Desativar
        public async Task<IActionResult> Desativar(int id)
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
        public async Task<IActionResult> Ativar(int id)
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
