using Microsoft.EntityFrameworkCore;
using YemekTarifleri.Models; // Modellerin nerede olduğunu bu dosyaya tanıttım.

namespace YemekTarifleri.Data // Klasörümüz Data olduğu için isim bu şekilde.
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Recipe> Recipes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Çorbalar" },
                new Category { Id = 2, Name = "Ana Yemekler" },
                new Category { Id = 3, Name = "Tatlılar" },
                new Category { Id = 4, Name = "Hamur İşleri" },
                new Category { Id = 5, Name = "Salatalar ve Mezeler" },
                new Category { Id = 6, Name = "İçecekler" },
                new Category { Id = 7, Name = "Kahvaltılık" }
            );
        }
    }
}