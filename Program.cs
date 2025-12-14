using form_TP.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<LogFilter>(); // filtre global
});

builder.Services.AddSession();
builder.Services.AddScoped<form_TP.Services.ISessionManagerService, form_TP.Services.SessionManagerService>();
builder.Services.AddScoped<form_TP.Services.ICookieManagerService, form_TP.Services.CookieManagerService>();
builder.Services.AddScoped<LogFilter>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.UseSession();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
