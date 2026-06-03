using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using YemekTarifleri.Data;
using YemekTarifleri.Models;

namespace YemekTarifleri.Controllers
{
    public class RecipeController : Controller
    {
        // Veritabanı köprüm: 
        private readonly AppDbContext _context;

        public RecipeController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Tarif ekleme sayfasını göster.
        public IActionResult Create()
        {
            // Güvenlik Kontrolü
            var loggedInUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(loggedInUser))
            {
                return RedirectToAction("Login", "User");
            }

            // AppDbContext'te oluşturduğum kategorileri veritabanından çekiyorum.
            ViewBag.Categories = _context.Categories.ToList();

            return View();
        }

        // 2. Formdan gelen tarifi kaydet.

        [HttpPost]
        // Formdaki input'un name'i olan "imageFile" burada IFormFile olarak yakalanıyor.
        public IActionResult Create(Recipe model, IFormFile? imageFile)
        {
            var loggedInUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(loggedInUser))
            {
                return RedirectToAction("Login", "User");
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == loggedInUser);

            if (user != null)
            {
                model.UserId = user.Id;

                // Fotoğraf yükleme işlemi ve güvenlik.
                if (imageFile != null && imageFile.Length > 0)
                {
                    // 1. Sadece izin verdiğim güvenli resim uzantıları
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                    // 2. Yüklenen dosyanın uzantısını alıp küçük harfe çeviriyorum (Örn: .JPG -> .jpg)
                    var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                    // 3. Güvenlik Kontrolü: Uzantı bizim listemizde var mı?
                    if (!allowedExtensions.Contains(extension))
                    {
                        // Eğer farklı bir dosya yüklemeye çalışırsa hata verip formu geri gönder
                        ModelState.AddModelError("", "Lütfen sadece .jpg, .jpeg, .png veya .webp formatında bir fotoğraf yükleyin.");
                        ViewBag.Categories = _context.Categories.ToList();
                        return View(model);
                    }

                    // Uzantı güvenliyse kaydetme işlemine devam et
                    var imageFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

                    if (!Directory.Exists(imageFolder))
                    {
                        Directory.CreateDirectory(imageFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + extension; // Orijinal uzantıyı kullan
                    var filePath = Path.Combine(imageFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(fileStream);
                    }

                    model.ImageUrl = "/images/" + uniqueFileName;
                }

                // Kayıt işlemi
                _context.Recipes.Add(model);
                _context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }

            // Hata olursa kategorileri tekrar ViewBag'e doldurup formu geri göster.
            ViewBag.Categories = _context.Categories.ToList();
            return View(model);
        }

        // 3. Tarif detay sayfasını göster
        
        public IActionResult Details(int id)
        {
            // Kullanıcının tıkladığı ID'ye sahip tarifi veritabanından buluyorum.
            // Tıpkı Ana Sayfada yaptığım gibi Kategori ve Yazar bilgilerini de dahil (Include) ediyorum.
            var recipe = _context.Recipes
                                 .Include(r => r.Category)
                                 .Include(r => r.User)
                                 .FirstOrDefault(r => r.Id == id);

            // Eğer biri URL'ye elle olmayan bir ID yazarsa 404 (Bulunamadı) hatası ver.
            if (recipe == null)
            {
                return NotFound();
            }

            // Tarifi bulduysa, detayları göstermesi için Arayüze (View) yolla.
            return View(recipe);
        }

        // 4. Kullanıcının kendi tariflerini göster.
       
        public IActionResult MyRecipes()
        {
            // Güvenlik: Kullanıcı giriş yapmış mı?
            var loggedInUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(loggedInUser))
            {
                return RedirectToAction("Login", "User");
            }

            // Önce giriş yapan kullanıcının veritabanı bilgilerini bul
            var user = _context.Users.FirstOrDefault(u => u.Username == loggedInUser);

            if (user != null)
            {
                // Bütün tarifleri değil, sadece UserId'si bu kullanıcıya ait olanları çek
                var myRecipes = _context.Recipes
                                        .Include(r => r.Category)
                                        .Where(r => r.UserId == user.Id)
                                        .ToList();

                return View(myRecipes);
            }

            return RedirectToAction("Index", "Home");
        }

        // 5. Tarif düzenleme sayfasını göster
       
        public IActionResult Edit(int id)
        {
            var loggedInUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(loggedInUser)) return RedirectToAction("Login", "User");

            var user = _context.Users.FirstOrDefault(u => u.Username == loggedInUser);
            if (user == null) return RedirectToAction("Login", "User");

            // Sadece tıklanan ID'ye sahip ve yazarı şu anki kullanıcı olan tarifi bul
            var recipe = _context.Recipes.FirstOrDefault(r => r.Id == id && r.UserId == user.Id);

            // Eğer tarif yoksa veya başkasının tarifine URL'den zorla girmeye çalışıyorsa 404 ver
            if (recipe == null) return NotFound();

            // Kategorileri yine menü için gönderiyoruz
            ViewBag.Categories = _context.Categories.ToList();
            return View(recipe);
        }

        // 6. Düzenlenen tarifi kaydet 
       
        [HttpPost]
        public IActionResult Edit(int id, Recipe model, IFormFile? imageFile)
        {
            var loggedInUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(loggedInUser)) return RedirectToAction("Login", "User");

            var user = _context.Users.FirstOrDefault(u => u.Username == loggedInUser);
            if (user == null) return RedirectToAction("Login", "User");

            // Veritabanındaki orijinal tarifi güvenlik kontrolüyle tekrar bul
            var existingRecipe = _context.Recipes.FirstOrDefault(r => r.Id == id && r.UserId == user.Id);

            if (existingRecipe != null)
            {
                // Yeni bilgileri eski tarifin üzerine yazıyorum
                existingRecipe.Title = model.Title;
                existingRecipe.Ingredients = model.Ingredients;
                existingRecipe.Instructions = model.Instructions;
                existingRecipe.CategoryId = model.CategoryId;

                // Eğer kullanıcı düzenleme yaparken yeni bir fotoğraf seçtiyse onu da güncelle
                if (imageFile != null && imageFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                    if (allowedExtensions.Contains(extension))
                    {
                        var imageFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                        if (!Directory.Exists(imageFolder)) Directory.CreateDirectory(imageFolder);

                        var uniqueFileName = Guid.NewGuid().ToString() + extension;
                        var filePath = Path.Combine(imageFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            imageFile.CopyTo(fileStream);
                        }

                        // Eski fotoğraf yolunu yeni yüklenenle değiştir
                        existingRecipe.ImageUrl = "/images/" + uniqueFileName;
                    }
                }

                _context.SaveChanges();
                // Başarıyla güncellenince tekrar "Benim Tariflerim" listesine dön
                return RedirectToAction("MyRecipes");
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(model);
        }

        // 7. Silme onay sayfasını göster
        
        public IActionResult Delete(int id)
        {
            var loggedInUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(loggedInUser)) return RedirectToAction("Login", "User");

            var user = _context.Users.FirstOrDefault(u => u.Username == loggedInUser);
            if (user == null) return RedirectToAction("Login", "User");

            // Sadece sil butonuna basılan ve şu anki kullanıcıya ait olan tarifi bul
            var recipe = _context.Recipes.FirstOrDefault(r => r.Id == id && r.UserId == user.Id);
            if (recipe == null) return NotFound();

            return View(recipe);
        }

        // 8. Tarifi ve fotoğrafını gerçekten sil
        
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var loggedInUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(loggedInUser)) return RedirectToAction("Login", "User");

            var user = _context.Users.FirstOrDefault(u => u.Username == loggedInUser);
            if (user == null) return RedirectToAction("Login", "User");

            // Güvenlik kontrolü ile tarifi tekrar bul
            var recipe = _context.Recipes.FirstOrDefault(r => r.Id == id && r.UserId == user.Id);

            if (recipe != null)
            {
                // 1. Fiziksel dosya temizliği
                if (!string.IsNullOrEmpty(recipe.ImageUrl))
                {
                    // "/images/manti.jpg" gibi olan yolu, bilgisayardaki gerçek yola çeviriyorum
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", recipe.ImageUrl.TrimStart('/'));

                    // Eğer böyle bir dosya gerçekten varsa, onu klasörden sil
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                // 2. Veritabanı temizliği
                _context.Recipes.Remove(recipe);
                _context.SaveChanges();
            }

            // İşlem bitince tekrar yönetim paneline dön
            return RedirectToAction("MyRecipes");
        }
    }
}