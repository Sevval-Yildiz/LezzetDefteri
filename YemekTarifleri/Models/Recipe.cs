using System.ComponentModel.DataAnnotations;

namespace YemekTarifleri.Models
{
    // Tariflerin tutulduğu ana tablomuz.
    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tarif adı zorunludur.")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Malzemeleri girmelisiniz.")]
        public string Ingredients { get; set; }

        [Required(ErrorMessage = "Hazırlanış adımlarını girmelisiniz.")]
        public string Instructions { get; set; }

        // Resim yüklemek zorunlu değil.
        public string? ImageUrl { get; set; }

        // Foreign Keys

        // 1. Kategori İlişkisi: Her tarifin seçili bir kategorisi olmak zorundadır.
        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // 2. Yazar (User) İlişkisi: Bu tarifi sisteme kim ekledi?
        [Required]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
