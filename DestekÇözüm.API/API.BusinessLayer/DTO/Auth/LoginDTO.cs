using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.API.BusinessLayer.DTO.Auth
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Email boş bırakılamaz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")]
        public string Password { get; set; } = string.Empty;
    }
}
