namespace MiPruebaTecnica.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // --- Nuevos campos para seguridad ---
        public int IntentosFallidos { get; set; } = 0;
        public DateTime? BloqueadoHasta { get; set; } // Puede ser nulo si no está bloqueado
    }
}