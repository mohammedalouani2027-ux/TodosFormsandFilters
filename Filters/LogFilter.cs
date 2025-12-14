using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace form_TP.Filters
{
    public class LogFilter : IActionFilter
    {
        private readonly IWebHostEnvironment _env;

        public LogFilter(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            string filePath = Path.Combine(_env.ContentRootPath, "logs.txt");

            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // récupérer l'utilisateur depuis la session
            var username = context.HttpContext.Session.GetString("username") ?? "Anonymous";

            string controller = context.RouteData.Values["controller"]?.ToString() ?? "Unknown";
            string action = context.RouteData.Values["action"]?.ToString() ?? "Unknown";

            string line = $"{date} - {username} - {controller} - {action}{Environment.NewLine}";

            File.AppendAllText(filePath, line, Encoding.UTF8);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Rien à faire après l'action
        }
    }
}
