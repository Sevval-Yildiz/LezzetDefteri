using System.Security.Cryptography;
using System.Text;

namespace YemekTarifleri.Helpers
{
    // Static yapıyorum ki her seferinde yeni bir nesne üretmeden doğrudan HashHelper.HashPassword() diye kullanabileyim.
    public static class HashHelper
    {
        public static string HashPassword(string password)
        {
            // Eğer şifre boş gelirse doğrudan boş döndür (hata vermesin).
            if (string.IsNullOrEmpty(password)) return string.Empty;

            // SHA-256 şifrelemesini çalıştırıyorum
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Bilgisayarlar metinleri anlamaz, bu yüzden önce girilen şifreyi byte dizisine çeviriyorum.
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Elde ettiğim şifrelenmiş byte dizisini tekrar okunabilir bir metne (string) dönüştürüyorum.
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    // "x2" formatı, karakterlerin hexadecimal (onaltılık) düzende yazılmasını sağlar.
                    builder.Append(bytes[i].ToString("x2"));
                }

                // Şifrelenmiş 64 karakterlik yeni metni geri gönderiyoruz.
                return builder.ToString();
            }
        }
    }
}
