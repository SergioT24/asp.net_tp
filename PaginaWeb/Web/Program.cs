using Microsoft.EntityFrameworkCore;
using Web.Data;
using Web.Data.Tables;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de servicios
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSession(); 
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    // 👇 Tus llaves reales inyectadas de forma segura
    options.ClientId = "541953160395-r5vn1g955979cc77mqb5mknujj95eaed.apps.googleusercontent.com";
    options.ClientSecret = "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";
});
var app = builder.Build();

// 2. BBDD
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<Web.Data.AppDbContext>();

        // Verificar si las tablas existen
        context.Database.EnsureCreated();
    }
    catch (System.Exception ex)
    {
        System.Diagnostics.Debug.WriteLine("Error en EnsureCreated: " + ex.Message);
    }
}

// inspector o filtro
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();