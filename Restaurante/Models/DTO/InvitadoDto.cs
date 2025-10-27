namespace Restaurante.Models.DTO
{
    public class InvitadoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Cancion { get; set; }
        public int? Acompanantede { get; set; }
        public string? NombreAcompanante { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
