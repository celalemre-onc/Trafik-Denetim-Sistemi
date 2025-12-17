using Microsoft.AspNetCore.Authentication.Cookies; // Login iþlemleri için
using Microsoft.EntityFrameworkCore;
using Proje455_1.Hubs; // Veritabaný iþlemleri için

var builder = WebApplication.CreateBuilder(args);

// --- 1. Veritabaný Baðlantýsý (MSSQL) ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// --- 2. Authentication (Giriþ/Çýkýþ) Servisi ---
// Kullanýcý giriþ yaptýðýnda tarayýcýda Cookie (Çerez) tutmasýný saðlar.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Giriþ yapmamýþ kullanýcýyý buraya yönlendirir
        options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisiz giriþ sayfasý
    });

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// --- 3. Kimlik Doðrulama ve Yetkilendirme Sýralamasý ---
// Bu ikisinin sýrasý ve yeri çok önemlidir.
app.UseAuthentication(); // Önce kimlik doðrula (Bu kim?)
app.UseAuthorization();  // Sonra yetki kontrolü yap (Bunu yapabilir mi?)

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();
app.MapHub<TrafficHub>("/trafficHub");
app.Run();