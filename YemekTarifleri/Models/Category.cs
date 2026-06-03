using System.ComponentModel.DataAnnotations;

namespace YemekTarifleri.Models
{
    // Yemek kategorileri için tablomuz.
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı boş olamaz.")]
        [StringLength(50)]
        public string Name { get; set; }

        // Bire-Çok İlişki: Bu kategoriye ait olan tariflerin listesi
        public List<Recipe> Recipes { get; set; }
    }
}