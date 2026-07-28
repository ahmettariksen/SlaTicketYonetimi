using DestekCozum.API.Model;

namespace DestekCozum.API.API.BusinessLayer.Services.TokenServices
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
