using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DestekCozum.API.Model
{
    public class Ticket : BaseModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Priority { get; set; } = "Medium";

        [Required]
        [StringLength(10)]
        public string Status { get; set; } = "New";
        public DateTime SlaDestekSuresi { get; set; }
        public bool SlaGeriDonus { get; set; } = false;

        //Navigation prop.
        [ForeignKey("SlaPolicyId")]
        public SlaPolicy SlaPolicy { get; set; } = null!;
        public int SlaPolicyId { get; set; }
        public ICollection<TicketHistory> Histories { get; set; } = new HashSet<TicketHistory>();

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
        public int UserId { get; set; }

        [ForeignKey("AtananTemsilciId")]
        public User? AtananTemsilci { get; set; }
        public int? AtananTemsilciId { get; set; }
    }
}
