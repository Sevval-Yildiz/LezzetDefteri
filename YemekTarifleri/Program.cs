using Microsoft.EntityFrameworkCore;
using YemekTarifleri.Data; // AppDbContext dosyamýzýn nerde olduðunu söylüyoruz.

var builder = WebApplication.CreateBuilder(args); // Projeye baþlanan yer.

// Add services to the container.
builder.Services.AddControllersWithViews(); // Projeye MVC mimarisini kullanacaðýmýzý söylüyoruz.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=yemektarifleri.db")); // Veritabaný köprüm AppDbCntext ve veritabaný dosyam yemektarifleri.db . 

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Kullanýcý hiçbir yere týklamadan 30 dakika beklerse oturumu kapansýn.
    options.Cookie.HttpOnly = true; // Güvenlik için çerezlere dýþarýdan JavaScript ile müdahele edilememesi için.
    options.Cookie.IsEssential = true; // Sistemin çalýþmasý için zorunlu çerez.
});

var app = builder.Build(); // Projeyi ayaða kaldýr komutu.

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
} // Çökme yaþanýrsa kullanýcýyý standart bir error sayfasýna yönlendirebilmek için.

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); 

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
