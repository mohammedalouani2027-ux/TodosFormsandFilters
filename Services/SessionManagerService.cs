using form_TP.Models;
using System.Text.Json;

namespace form_TP.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add(String key,object obj,HttpContext context)
        {
            context.Session.SetString(key,JsonSerializer.Serialize(obj));

        }
        public T Get<T>(String key,HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }
    }
}
