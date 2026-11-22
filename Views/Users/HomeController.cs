using Microsoft.AspNetCore.Mvc;

namespace BaseConhecimentoSimpliss.Views.Usuario
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
