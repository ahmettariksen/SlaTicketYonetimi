using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.Model
{
    public class SlaPolicy:BaseModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;
        public int ResponseTimeInHours { get; set; }
        public int ResolutionTimeInHours { get; set; }
        public bool IsActive { get; set; } = true;

        //Navigation Prop.
        public ICollection<Ticket> Tickets { get; set; } = new HashSet<Ticket>();
    }
}
