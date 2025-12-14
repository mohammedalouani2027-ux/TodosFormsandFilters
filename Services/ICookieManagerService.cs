namespace form_TP.Services
{
    public interface ICookieManagerService
    {
        public void Add(string key, object value, HttpContext context, int days = 7, bool httpOnly = true, bool secure = true);
        public T Get<T>(string key, HttpContext context);
        public void Delete(string key, HttpContext context);
    }
}
