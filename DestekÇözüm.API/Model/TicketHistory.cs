using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DestekCozum.API.Model
{
    public class TicketHistory:BaseModel
    {
        [Required]
        public string SlaSonDurum { get; set; } = string.Empty;

        //Navigation Prop.
        [ForeignKey("TicketId")]
        public Ticket Ticket { get; set; } = null!;
        public int TicketId { get; set; }

        [ForeignKey("ChangedById")]
        public User ChangedBy { get; set; } = null!;
        public int? ChangedById { get; set; }
    }
}
