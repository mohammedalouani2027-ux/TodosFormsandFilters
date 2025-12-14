using form_TP.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace form_TP.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (vm.Username == "admin" && vm.Password == "admin")
            {
                HttpContext.Session.SetString("isAuth", "true");
                HttpContext.Session.SetString("username", vm.Username); // ➜ AJOUT
                return RedirectToAction("Index", "Todos");
            }
            ViewBag.error = "Invalid credentials";
            return View();
        }

    }
}