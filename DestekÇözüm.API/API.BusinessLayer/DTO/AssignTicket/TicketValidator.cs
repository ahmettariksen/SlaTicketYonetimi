using FluentValidation;

namespace DestekCozum.API.API.BusinessLayer.DTO.AssignTicket
{
    public class TicketValidator<T> : AbstractValidator<T> where T : BaseTicketDTO
    {
        public TicketValidator()
        {
            RuleFor(x => x.TicketId)
                .GreaterThan(0).WithMessage("Geçersiz Ticket ID.");
        }
    }
}
