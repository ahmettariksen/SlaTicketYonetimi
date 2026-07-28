using DestekCozum.API.Model;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DestekCozum.API.API.BusinessLayer.Services.TokenServices
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreateToken(User user)
        {
            // 1. appsettings.json dosyasından güvenlik anahtarını oku
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Token:SecurityKey"]!));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // 2. Kullanıcıya özel dinamik kimlik kartı (Claim) bilgilerini doldur
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Email,user.EmailAddress),
                new Claim(ClaimTypes.Role,user.Role.ToString()),// En kritik kısım! "Customer" veya "Agent" rolleri buraya gömülüyor.
            };

            // 3. Token ayarlarını yapılandır ve oluştur

            // appsettings.json'dan 120 değerini oku, eğer okunamazsa varsayılan olarak 60 dakika ver.
            var expirationMinutes = double.Parse(_configuration["Token:ExpirationInMinutes"] ?? "60");

            var token = new JwtSecurityToken(
                issuer: _configuration["Token:Issuer"],
                audience: _configuration["Token:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes), // Token 2 saat boyunca geçerli olsun
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

