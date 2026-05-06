using System.ComponentModel.DataAnnotations;

namespace SmartStock.API.DTOs
{
    public class ProdutoCreateDto
    {
        [Required(ErrorMessage = "O Nome do produto é obrigatório.")]
        public string Nome { get; set; } = string.Empty;
        [Range(0.01, double.MaxValue, ErrorMessage = "O Preço deve ser maior que zero.")]
        public decimal Preco { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
        public int Estoque { get; set; }
        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public Guid CategoriaId { get; set; }
    }
}
