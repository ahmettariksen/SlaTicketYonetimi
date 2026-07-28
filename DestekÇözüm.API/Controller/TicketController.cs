using DestekCozum.API.API.BusinessLayer.DTO.AssignTicket;
using DestekCozum.API.API.BusinessLayer.DTO.Ticket;
using DestekCozum.API.API.BusinessLayer.Services.TicketServices;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DestekCozum.API.Controller
{ 
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController:ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly IValidator<AssignTicketDTO> _validator;
        private readonly ILogger<TicketController> _logger;

        public TicketController(ITicketService ticketService, IValidator<AssignTicketDTO> validator, ILogger<TicketController> logger)
        {
            _ticketService = ticketService;
            _validator = validator;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDTO ticketDTO, [FromQuery] int customerId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _ticketService.CreateTicketAsync(ticketDTO, customerId);
            if (result == null)
                return BadRequest(result);

            return Ok(result);
        }
        [Authorize(Roles ="Admin,Agent")] // 👈 Sadece yetkili roller çağırabilir
        [HttpPut("{id}/assign")]
        public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketDTO assignTicketDTO, [FromQuery] int changedById)
        {
            assignTicketDTO.TicketId = id;

            var validationResult = await _validator.ValidateAsync(assignTicketDTO);
            if (!validationResult.IsValid)
                throw new FluentValidation.ValidationException(validationResult.Errors);
            _logger.LogInformation("Bilet atama işlemi başlatıldı. TicketId: {TicketId}, Atanan Agent: {AgentId}, İşlemi Yapan: {ChangedById}", id, assignTicketDTO.AgentId, changedById);

            var result = await _ticketService.AssignTicketAsync(id, assignTicketDTO, changedById);
            _logger.LogInformation("Bilet atama işlemi başarıyla tamamlandı. TicketId: {TicketId}", id);
            return Ok(result);
        }
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketDTO updateTicketStatusDto, [FromQuery] int changedById)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _ticketService.UpdateTicketAsync(id, updateTicketStatusDto, changedById);
            return Ok(result);
        }
    }
}
