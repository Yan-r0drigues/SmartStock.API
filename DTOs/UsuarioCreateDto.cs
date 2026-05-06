using System.ComponentModel.DataAnnotations;

namespace SmartStock.API.DTOs
{
    public class UsuarioCreateDto
    {
        [Required(ErrorMessage = "O Nome de usuário é obrigatório.")]
        [StringLength(16, MinimumLength = 3, ErrorMessage = "O Nome de usuário deve ter entre 3 a 16 caracteres.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(32, MinimumLength = 8, ErrorMessage = "A senha deve ter entre 8 a 32 caracteres.")]
        public string Email { get; set; } = string.Empty;
        
        public string Password { get; set; } = string.Empty;
    }
}
