using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.API.BusinessLayer.DTO.AssignTicket
{
    public class UpdateTicketDTO:BaseTicketDTO
    {
        [Required(ErrorMessage = "Yeni durum (Status) belirtilmelidir")]
        [StringLength(20)]
        public string Status { get; set; } = string.Empty;
    }
}
