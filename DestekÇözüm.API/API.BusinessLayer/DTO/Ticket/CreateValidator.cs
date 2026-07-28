using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.API.BusinessLayer.DTO.Ticket
{
    public class CreateValidator : AbstractValidator<CreateTicketDTO>
    {
        public CreateValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Bilet başlığı boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Başlık en fazla 150 karakter olabilir.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama alanı boş bırakılamaz.");
            RuleFor(x => x.Priority)
                .NotEmpty().WithMessage("Lütfen bilet önceliğini belirtin.");
        }
    }
}
