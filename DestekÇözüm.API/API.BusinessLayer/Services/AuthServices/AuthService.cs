using DestekCozum.API.API.BusinessLayer.DTO.Auth;
using DestekCozum.API.API.BusinessLayer.Services.PasswordHasherServices;
using DestekCozum.API.API.BusinessLayer.Services.TokenServices;
using DestekCozum.API.API.DataAccessLayer.UnitOfWork;
using DestekCozum.API.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DestekCozum.API.API.BusinessLayer.Services.AuthServices
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly ITokenService _tokenService;
        public AuthService(IUnitOfWork unitOfWork, IPasswordHasherService passwordHasher, ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<User> RegisterAsync(RegisterDTO registerDto)
        {
            var userRepository = _unitOfWork.Repository<User>();

            // E-posta adresi sistemde zaten kayıtlı mı kontrol et
            var existingUser = await userRepository.GetAll().FirstOrDefaultAsync(x => x.EmailAddress == registerDto.Email);
            if (existingUser != null)
                throw new Exception("Bu e-posta adresi zaten kullanımda.");

            // Şifreyi güvenli hale getir (Hashle)
            string hashedPassword = _passwordHasher.HashPassword(registerDto.Password);

            // Yeni kullanıcı oluştur.
            var newUser = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                EmailAddress = registerDto.Email,
                FullName = registerDto.FirstName + " " + registerDto.LastName,
                PassWordHash = hashedPassword,
                Role = "Customer" // Kaydolan herkes varsayılan olarak müşteri rolüyle başlar
            };
            await userRepository.CreateAsync(newUser);
            await _unitOfWork.SaveChangesAsync();

            return newUser;
        }
        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDto)
        {
            var userRepository = _unitOfWork.Repository<User>();

            // Kullanıcıyı e-posta adresinden bul
            var user = await userRepository.GetAll().FirstOrDefaultAsync(x => x.EmailAddress == loginDto.Email);
            if (user == null)
                return null;

            // Şifreyi doğrula
            bool isPasswordValid = _passwordHasher.VerifyPassword(loginDto.Password, user.PassWordHash);
            if (!isPasswordValid)
                return null;

            // Kullanıcı bilgileri doğruysa, ona özel token üretip teslim et!
            string token = _tokenService.CreateToken(user);

            return new AuthResponseDTO
            {
                Token = token,
                Email = user.EmailAddress
            };
        }

    }
}
