using Restaurante.Models.DTO;

namespace Restaurante.Data.Services.IServices
{
    public interface IInvitadoService
    {
        Task<ResponseModel<List<InvitadoDto>>> GetAllInvitadosAsync();
        Task<ResponseModel<bool>> CreateInvitadoAsync(InvitadoCreateDto dto);
    }
}
