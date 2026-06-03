using Microsoft.AspNetCore.Mvc;
using YemekTarifleri.Data;
using YemekTarifleri.Models;
using YemekTarifleri.Helpers; // Şifreleme dosyamı kullanabilmek için ekledim.
using Microsoft.AspNetCore.Http;

namespace YemekTarifleri.Controllers
{
    public class UserController : Controller
    {
        // Veritabanı köprümü bu Controller'ın içine alıyorum.
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Kayıt ol sayfasını ekrana getirme.
        // Kullanıcı siteye girip "Kayıt Ol" linkine tıkladığında sadece boş formu gösterir.
        
        public IActionResult Register()
        {
            return View();
        }

        // 2. Kayıt ol butonuna basıldığında çalışacak kod.
        // Kullanıcı formu doldurup "Kaydet" dediğinde veriler buraya düşer.
      
        [HttpPost]
        public IActionResult Register(User model)
        {
            // Kullanıcı adı var mı, e-posta formatı doğru mu diye Models içindeki kuralları kontrol ediyorum.
            if (!ModelState.IsValid)
            {
                return View(model); // Hata varsa aynı sayfayı hatalarla birlikte geri gösteriyorum.
            }

            // Bu e-posta veya kullanıcı adı veritabanında zaten var mı?
            bool userExists = _context.Users.Any(u => u.Email == model.Email || u.Username == model.Username);
            if (userExists)
            {
                // Varsa ekrana kırmızı bir hata mesajı göndermek için ViewBag kullanıyorum.
                ViewBag.ErrorMessage = "Bu e-posta veya kullanıcı adı zaten sistemde kayıtlı!";
                return View(model);
            }

            // Şifreleme yapıyorum.
            // Kullanıcının girdiği düz şifreyi alıp karmaşık hale çeviriyorum.

            model.PasswordHash = HashHelper.HashPassword(model.PasswordHash);

            // Her şey kusursuzsa kullanıcıyı veritabanına ekliyor ve kaydediyorum.
            _context.Users.Add(model);
            _context.SaveChanges();

            // Başarıyla kayıt olduysa, onu "Giriş Yap" sayfasına yönlendiriyorum.
            return RedirectToAction("Login");
        }

        // 3. Giriş Yap sayfasını ekrana getirme.
        // Kullanıcı Giriş Yap linkine tıkladığında boş formu gösterir.
       
        public IActionResult Login()
        {
            return View();
        }

        // 4. Giriş Yap butonuna basıldığında çalışacak kod.
        
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // Veritabanındaki şifreler hashli olduğu için, kullanıcının girdiği normal şifreyi de aynı makineye sokup dönüştürüyorum ki eşleşsinler.
         
            string hashedPassword = HashHelper.HashPassword(password);

            // Veritabanında bu e-postaya ve bu dönüştürülmüş şifreye sahip biri var mı diye bakıyorum.
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == hashedPassword);

            if (user != null) // Eğer kullanıcıyı bulduysa
            {
                // Session 
                // Sistemin not defterine bu kullanıcının ID'sini ve Adını yazıyorum.
                // Artık sitede hangi sayfaya giderse gitsin, sistem onun kim olduğunu hatırlayacak.
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);

                // Giriş başarılı, onu ana sayfaya gönderiyorum.
                return RedirectToAction("Index", "Home");
            }

            // Eğer eşleşme bulamadıysa (şifre veya mail yanlışsa) kırmızı hata mesajı verir.
            ViewBag.ErrorMessage = "E-posta veya şifre hatalı!";
            return View();
        }

        // 5. Çıkış Yapma İşlemi 
        
        public IActionResult Logout()
        {
            // Kullanıcı çıkış yap dediğinde, Session içindeki tüm bilgileri sil.
            HttpContext.Session.Clear();

            // Onu tekrar giriş sayfasına yönlendir.
            return RedirectToAction("Login");
        }

    }
}