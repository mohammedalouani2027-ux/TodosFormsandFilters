using form_TP.Enums;
using form_TP.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace form_TP.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        ICookieManagerService cookieManager;
        public ThemeFilter(ICookieManagerService _cookieManager)
        {
            cookieManager = _cookieManager;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            if (cookieManager.Get<Theme>("theme", context.HttpContext) == null)
            {
                cookieManager.Add("theme", Theme.Light, context.HttpContext, 30, false, false);

            }
            
        }
    }
}
