using DestekCozum.API.API.BusinessLayer.DTO.Auth;
using DestekCozum.API.Model;

namespace DestekCozum.API.API.BusinessLayer.Services.AuthServices
{
    public interface IAuthService
    {
        // Kullanıcıyı kaydeder, başarılı olursa geriye User nesnesini döner.
        Task<User> RegisterAsync(RegisterDTO registerDto);

        // Giriş bilgilerini kontrol eder, başarılıysa JWT Token döner.
        Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDto);
    }
}
