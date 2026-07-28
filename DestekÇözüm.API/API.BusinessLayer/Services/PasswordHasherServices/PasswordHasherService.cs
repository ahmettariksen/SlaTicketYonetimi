namespace DestekCozum.API.API.BusinessLayer.Services.PasswordHasherServices
{
    public class PasswordHasherService : IPasswordHasherService
    {
        // BCrypt'in çalışma yükünü (güvenlik seviyesini) belirler.
        // 11 veya 12 kurumsal projeler için ideal hız/güvenlik dengesidir.
        // BCrrypt yöntemi bilgisayarı bilerek yavaşlatır ki hackerlar deneme yanılma yöntemi ile şifreyi kırmamaları için. Buradaki 11 rakamı döngü sayısını belirtir yan 2 üssü 11 sen sisteme örneğin ahmet değerini verdiğin zaman bilgisayar arkada 2048 kere üst üste matematiksel işlem yapıp bir hash değeri üretecek.
        private const int WorkFactor = 11;
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Şifre boş olamaz");

            // Şifreyi tuzlar ve hash'ler
            return BCrypt.Net.BCrypt.EnhancedHashPassword(password, WorkFactor);
        }

        public bool VerifyPassword(string password, string passwordhash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordhash))
                return false;

            // Girilen şifre ile DB'deki hash'i doğrular
            return BCrypt.Net.BCrypt.EnhancedVerify(password, passwordhash);
        }
    }
}
