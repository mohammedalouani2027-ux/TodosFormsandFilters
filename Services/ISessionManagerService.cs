namespace form_TP.Services
{
    public interface ISessionManagerService
    {
        public void Add(String key, object obj, HttpContext context);
        public T Get<T>(String key, HttpContext context);
    }
}
