namespace GestionPracticas.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string Estado { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}