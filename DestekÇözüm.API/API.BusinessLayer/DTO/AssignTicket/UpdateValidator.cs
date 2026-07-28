using FluentValidation;

namespace DestekCozum.API.API.BusinessLayer.DTO.AssignTicket
{
    public class UpdateValidator : TicketValidator<UpdateTicketDTO>
    {
        public UpdateValidator()
        {
            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Yeni durum (Status) belirtilmelidir.")
                .MaximumLength(20).WithMessage("Status alanı en fazla 20 karakter olabilir.");
        }
    }
}
