using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace YemekTarifleri.Models
{
    [Index(nameof(Username), IsUnique = true)] // Veritabanında her kullanıcı adının tek olmasını sağlıyorum.
    [Index(nameof(Email), IsUnique = true)] // Veritabanında her mailin tek olmasını sağlıyorum.
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-30 karakter arasında olmalı.")]
        public string Username { get; set; }

        // örnek@mail.com gibi geçerli bir mail formatı girilmesini sağlıyorum.
        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta formatı girin.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        // Şifreyi hashleyerek tutacağımız için veritabanı sınırını geniş bıraktım.
        [StringLength(100)]
        public string PasswordHash { get; set; }

        // Bire-Çok İlişki: Bir kullanıcının eklediği tarifler listesi
        public List<Recipe>? Recipes { get; set; }
    }
}
