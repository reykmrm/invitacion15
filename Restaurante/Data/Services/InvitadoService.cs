using Restaurante.Data.Ropository.IRepository;
using Restaurante.Data.Services.IServices;
using Restaurante.Models.DTO;
using Restaurante.Models.Tables;

namespace Restaurante.Data.Services
{
    public class InvitadoService : IInvitadoService
    {
        private readonly IInvitadoRepository _invitadoRepository;

        public InvitadoService(IInvitadoRepository invitadoRepository)
        {
            _invitadoRepository = invitadoRepository;
        }

        // Obtener todos los invitados, ordenados por nombre
        public async Task<ResponseModel<List<InvitadoDto>>> GetAllInvitadosAsync()
        {
            try
            {
                var invitados = await _invitadoRepository
                    .GetAllInvitadosLambda();

                if (invitados == null || !invitados.Any())
                    return new ResponseModel<List<InvitadoDto>>(false, false, "No hay invitados registrados.", new List<InvitadoDto>());

                var lista = invitados
                    .OrderBy(i => i.Nombre)
                    .Select(i => new InvitadoDto
                    {
                        Id = i.Id,
                        Nombre = i.Nombre,
                        Telefono = i.Telefono,
                        Cancion = i.Cancion,
                        Acompanantede = i.Acompanantede,
                        NombreAcompanante = i.AcompanantedeNavigation != null
                            ? i.AcompanantedeNavigation.Nombre
                            : null,
                        FechaRegistro = i.FechaRegistro
                    })
                    .ToList();

                return new ResponseModel<List<InvitadoDto>>(true, false, "Invitados obtenidos correctamente.", lista);
            }
            catch (Exception ex)
            {
                return new ResponseModel<List<InvitadoDto>>(false, false, $"Error al obtener los invitados: {ex.Message}");
            }
        }

        // Crear invitado principal y sus acompañantes
        public async Task<ResponseModel<bool>> CreateInvitadoAsync(InvitadoCreateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Nombre))
                    return new ResponseModel<bool>(false, true, "El nombre del invitado es obligatorio.", false);

                // Crear invitado principal
                var invitadoPrincipal = new Invitado
                {
                    Nombre = dto.Nombre,
                    Telefono = dto.Telefono,
                    Cancion = dto.Cancion,
                    FechaRegistro = DateTime.UtcNow.AddHours(-5) // Hora Colombia
                };

                await _invitadoRepository.AddInvitado(invitadoPrincipal);

                // Crear acompañantes si existen
                var acompanantes = new List<Invitado>();

                if (!string.IsNullOrWhiteSpace(dto.Acompanante1))
                {
                    acompanantes.Add(new Invitado
                    {
                        Nombre = dto.Acompanante1,
                        Telefono = dto.Telefono,
                        Cancion = null,
                        Acompanantede = invitadoPrincipal.Id,
                        FechaRegistro = DateTime.UtcNow.AddHours(-5)
                    });
                }

                if (!string.IsNullOrWhiteSpace(dto.Acompanante2))
                {
                    acompanantes.Add(new Invitado
                    {
                        Nombre = dto.Acompanante2,
                        Telefono = dto.Telefono,
                        Cancion = null,
                        Acompanantede = invitadoPrincipal.Id,
                        FechaRegistro = DateTime.UtcNow.AddHours(-5)
                    });
                }

                if (acompanantes.Any())
                {
                    foreach (var acomp in acompanantes)
                        await _invitadoRepository.AddInvitado(acomp);
                }

                return new ResponseModel<bool>(true, false, "Invitado registrado correctamente.", true);
            }
            catch (Exception ex)
            {
                return new ResponseModel<bool>(false, false, $"Error al registrar el invitado: {ex.Message}");
            }
        }
    }
}
