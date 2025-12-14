using form_TP.Services;
using form_TP.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace form_TP.Controllers
{
    public class ViewConfigController : Controller
    {   
        ICookieManagerService cookieManager;
        public ViewConfigController(ICookieManagerService cookieManager)
        {
            this.cookieManager = cookieManager;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SetTheme()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SetTheme(SetThemeVM VM)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }
            cookieManager.Add("theme", VM.theme, HttpContext, 30, false, false);
            return RedirectToAction("Index","Todos");


        }
        
    }
}
