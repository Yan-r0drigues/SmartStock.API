using System.ComponentModel.DataAnnotations;

namespace SmartStock.API.DTOs
{
    public class CategoriaCreateDto
    {
        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        public string Nome { get; set; } = string.Empty;
    }
}
