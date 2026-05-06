namespace SmartStock.API.DTOs
{
    public class CategoriaResponseDto
    {
        public CategoriaResponseDto(Guid id, string nome)
        {
            Id = id;
            Nome = nome;
        }

        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
}
