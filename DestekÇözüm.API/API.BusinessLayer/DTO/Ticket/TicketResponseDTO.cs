namespace DestekCozum.API.API.BusinessLayer.DTO.Ticket
{
    public class TicketResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime SlaDeadline { get; set; }
        public bool IsSlaBreached { get; set; } = false;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int? AssignedAgentId { get; set; }
        public string? AssignedAgentName { get; set; }
        public int SlaPolicyId { get; set; }
        public string? SlaPolicyName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
