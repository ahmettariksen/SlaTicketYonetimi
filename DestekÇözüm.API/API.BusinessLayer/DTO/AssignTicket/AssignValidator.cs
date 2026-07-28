using FluentValidation;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DestekCozum.API.API.BusinessLayer.DTO.AssignTicket
{
    public class AssignValidator : TicketValidator<AssignTicketDTO>
    {
        public AssignValidator()
        {
            RuleFor(x => x.AgentId)
               .NotEmpty().WithMessage("Biletin atanacağı Agent (kullanıcı) seçilmelidir.")
               .GreaterThan(0).WithMessage("Geçersiz Agent ID. Lütfen geçerli bir kullanıcı seçiniz.");
        }
    }
}
