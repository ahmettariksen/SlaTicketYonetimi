using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.Model
{
    public class User : BaseModel
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        public string? FullName { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        public string PassWordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Customer";

        // Navigation Prop.
        public ICollection<Ticket> OpenedTickets { get; set; } = new HashSet<Ticket>();
        public ICollection<Ticket> TemsilciTickets { get; set; } = new HashSet<Ticket>();
    }
}
