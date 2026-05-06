namespace SmartStock.API.DTOs
{
    public class UsuarioResponseDto
    {
        public UsuarioResponseDto(Guid id, string username, string email)
        {
            Id = id;
            Username = username;
            Email = email;
        }

        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
