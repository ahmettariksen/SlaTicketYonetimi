using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.API.BusinessLayer.DTO.Auth
{
    public class RegisterValidator:AbstractValidator<RegisterDTO>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("İsim boş bırakılamaz.");
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyisim boş bırakılamaz.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email boş bırakılamaz.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş bırakılamaz.");
        }
    }
}
