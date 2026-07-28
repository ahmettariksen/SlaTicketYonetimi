using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.API.BusinessLayer.DTO.Auth
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "İsim boş bırakılamaz.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyisim boş bırakılamaz.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre boş bırakılamaz")]
        public string Password { get; set; } = string.Empty;
    }
}
