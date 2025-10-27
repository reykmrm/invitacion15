using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurante.Data.Services.IServices;
using Restaurante.Models.DTO;

namespace Restaurante.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvitadoController : ControllerBase
    {
        private readonly IInvitadoService _invitadoService;

        public InvitadoController(IInvitadoService invitadoService)
        {
            _invitadoService = invitadoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInvitados()
        {
            var lista = await _invitadoService.GetAllInvitadosAsync();
            return Ok(lista);
        }

        [HttpPost]
        public async Task<IActionResult> AddInvitado([FromBody] InvitadoCreateDto dto)
        {
            var result = await _invitadoService.CreateInvitadoAsync(dto);
            return Ok(result);
        }
    }
}
