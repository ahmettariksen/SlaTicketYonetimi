using System.ComponentModel.DataAnnotations;

namespace DestekCozum.API.API.BusinessLayer.DTO.Ticket
{
    public class CreateTicketDTO
    {
        [Required(ErrorMessage = "Bilet başlığı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama alanı boş bırakılamaz.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen bilet önceliğini belirtin.")]
        public string Priority { get; set; } = "Medium";
    }
}
