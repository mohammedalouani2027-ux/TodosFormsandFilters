using form_TP.Enums;
using form_TP.Filters;
using form_TP.Models;
using form_TP.Services;
using form_TP.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace form_TP.Controllers
{
    [TypeFilter(typeof(ThemeFilter))]
    [AuthFilter]

    public class TodosController : Controller
    {
        ISessionManagerService session;
        ICookieManagerService cookieManager;
        public TodosController(ISessionManagerService session , ICookieManagerService cookieManager) { 
        
        this.session = session;
        this.cookieManager = cookieManager;
        }
        public IActionResult Index()
        {
           List<Todo> todos= session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = todos.Count;
            Theme theme = cookieManager.Get<Theme>("theme", HttpContext);
            ViewBag.theme = theme;
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVM VM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            List<Todo> todos;
            if (HttpContext.Session.GetString("todos") == null)
            {
                 todos = new List<Todo>();
            }else
            {
               String todosJson = HttpContext.Session.GetString("todos");
                 todos = System.Text.Json.JsonSerializer.Deserialize<List<Todo>>(todosJson);
            }
            Todo todo = Mappers.TodoMapper.GetTodoFromTodoAddVM(VM);

            todos.Add(todo);
            session.Add("todos", todos, HttpContext);
            return RedirectToAction(nameof(Index));
        }
    }
}
