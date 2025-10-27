namespace Restaurante.Models.DTO
{
    public class InvitadoCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Cancion { get; set; }

        // Acompañantes opcionales
        public string? Acompanante1 { get; set; }
        public string? Acompanante2 { get; set; }
    }
}
