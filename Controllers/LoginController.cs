using BaseConhecimentoSimpliss.Models;
using BaseConhecimentoSimpliss.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BaseConhecimentoSimpliss.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly IUserRepository _userRepository;

        public LoginController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET : Login
        public IActionResult Index()
        {
            // Verificar se o usuário já está autenticado no sistema.
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Knowledge");
            }

            return View();
        }

        // POST : Login
        [HttpPost]
        public async Task<IActionResult> Index(string cpf, string password)
        {
            // Verificar se CPF ou Senha estão vazios.
            if (string.IsNullOrWhiteSpace(cpf) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("error", "CPF ou Senha inválidos!");
                return View();
            }

            // Remover pontuação do CPF.
            var cpfNumber = cpf.Replace(".", "").Replace("-", "");

            // Buscar o usuário pelo CPF.
            var user = await _userRepository.FindByCpfAsync(cpfNumber);

            // Verifica se o usuário foi encontrado na base de dados.
            if (user == null)
            {
                ModelState.AddModelError("error", "CPF ou Senha inválidos!");
                return View();
            }

            // Impedir o login de usuários que estão inativados.
            if (!user.IsActive)
            {
                ModelState.AddModelError("error", "CPF ou Senha inválidos!");
                return View();
            }

            // Realizar a comparação da senha com o hash armazenado.
            var hasher = new PasswordHasher<User>();
            var resultado = hasher.VerifyHashedPassword(user, user.Password, password);

            // Verifica se ocorreu alguma falha na verificação da senha.
            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("error", "CPF ou Senha inválidos!");
                return View();
            }

            // Armazenar informações do usuário autenticado no sistema.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim("Cpf", user.Cpf)
            };

            // Criar uma identidade o usuario utilizando o mecanismo de autenticação por cookies.
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Realiza a autenticação do usuário e gera o cookie de autenticação.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity)
            );

            return RedirectToAction("Index", "Knowledge");
        }

        // POST : Login/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Encerra a sessão do usuário e remove o cookie de autenticação.
            await HttpContext.SignOutAsync();

            return RedirectToAction("Login", "Index");
        }
    }
}
