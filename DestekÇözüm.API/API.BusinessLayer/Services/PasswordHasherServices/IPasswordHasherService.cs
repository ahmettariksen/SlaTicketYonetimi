namespace DestekCozum.API.API.BusinessLayer.Services.PasswordHasherServices
{
    public interface IPasswordHasherService
    {

        // Düz şifreyi alır, hash'lenmiş halini döner. Mesela ahmet değerini alır benzersiz bir şifre oluşturur bu "Hash" etmek demektir.
        string HashPassword(string password);

        // Kullanıcının girdiği şifre ile DB'deki hash'i karşılaştırır.
        bool VerifyPassword(string password, string passwordhash);
    }
}
