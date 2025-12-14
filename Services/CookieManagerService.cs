using form_TP.Enums;
using System.Text.Json;

namespace form_TP.Services
{
    public class CookieManagerService : ICookieManagerService
    {
        public void Add(string key, object value, HttpContext context, int days = 7, bool httpOnly = true, bool secure = true)
        {

            var options = new CookieOptions
            {
                Expires = DateTime.UtcNow.AddDays(days),
                HttpOnly = httpOnly,
                Secure = secure
            };
           string SerialedValue = JsonSerializer.Serialize(value);
            context?.Response.Cookies.Append(key, SerialedValue, options);
        }

        public T? Get<T>(string key, HttpContext context)
        {
            if (!context.Request.Cookies.ContainsKey(key))
                return default; // returns null for ref types / nullable, default value for value types

            var value = context.Request.Cookies[key];
            return JsonSerializer.Deserialize<T>(value);
        }


        public void Delete(string key, HttpContext context)
        {
            context?.Response.Cookies.Delete(key);
        }
    }
}
