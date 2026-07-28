using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.API.BusinessLayer.DTO.AssignTicket
{
    public class AssignTicketDTO : BaseTicketDTO
    {
        [Required(ErrorMessage = "Atancak destek personeli (Agent) seçilmelidir.")]
        public int AgentId { get; set; }
    }
}
