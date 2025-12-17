using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Proje455_1.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Proje455_1.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // GİRİŞ İŞLEMLERİ (LOGIN)
        // ==========================================

        [HttpGet]
        public IActionResult Login()
        {
            // Kullanıcı zaten giriş yapmışsa, rolüne göre yönlendir
            if (User.Identity!.IsAuthenticated)
            {
                if (User.IsInRole("TrafficOfficer")) return RedirectToAction("Index", "Officer");
                if (User.IsInRole("TrafficPolice")) return RedirectToAction("Index", "Police");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Girilen şifreyi Hashle (Çünkü veritabanında şifreler açık durmuyor)
                string hashedPassword = ComputeSha256Hash(model.Password);

                // 2. Kullanıcıyı ve şifreyi kontrol et
                var user = _context.Users.FirstOrDefault(u => u.Username == model.Username && u.PasswordHash == hashedPassword);

                if (user != null)
                {
                    // 3. Kimlik Kartı (Claims) Oluştur
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, user.Role.ToString()) // TrafficPolice veya TrafficOfficer
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true // Tarayıcı kapansa da oturum açık kalsın mı?
                    };

                    // 4. Sisteme Giriş Yap (Cookie Oluştur)
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    // 5. Rolüne göre sayfasına yönlendir
                    if (user.Role == UserRole.TrafficOfficer)
                        return RedirectToAction("Index", "Officer"); // Memur Paneli
                    else
                        return RedirectToAction("Index", "Police");  // Polis Paneli
                }

                // Kullanıcı bulunamazsa hata ver
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
            }
            return View(model);
        }

        // ==========================================
        // KAYIT İŞLEMLERİ (REGISTER)
        // ==========================================

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string username, string password, UserRole role)
        {
            // Basit validasyonlar
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Kullanıcı adı ve şifre boş olamaz.");
                return View();
            }

            // Aynı kullanıcı adı var mı?
            if (_context.Users.Any(u => u.Username == username))
            {
                ModelState.AddModelError("", "Bu kullanıcı adı zaten kullanılıyor.");
                return View();
            }

            // Yeni kullanıcıyı oluştur
            var newUser = new User
            {
                Username = username,
                PasswordHash = ComputeSha256Hash(password), // Şifreyi hashleyerek kaydet
                Role = role
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Kayıt başarılı! Lütfen giriş yapınız.";
            return RedirectToAction("Login");
        }

        // ==========================================
        // ÇIKIŞ VE YARDIMCI İŞLEMLER
        // ==========================================

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View(); // Views/Account/AccessDenied.cshtml oluşturulmalı veya basit bir string dönülebilir.
        }

        // Şifreleme Yardımcısı (SHA256)
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}