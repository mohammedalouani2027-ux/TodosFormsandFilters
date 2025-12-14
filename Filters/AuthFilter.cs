using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace form_TP.Filters
{
    public class AuthFilter: ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            var isAuthenticated = context.HttpContext.Session.GetString("isAuth");
            if (isAuthenticated != "true")
            {
                //context.HttpContext.Response.Redirect("/Account/Login");
                context.Result = new RedirectResult("/Users/Login");
            }
            
        }
    }
}
