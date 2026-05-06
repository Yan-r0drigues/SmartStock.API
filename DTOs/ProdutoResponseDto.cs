namespace SmartStock.API.DTOs
{
    namespace SmartStock.API.DTOs
    {
        public class ProdutoResponseDTO
        {
            public ProdutoResponseDTO(Guid id, string nome, decimal preco, int estoque, string categoriaNome)
            {
                Id = id;
                Nome = nome;
                Preco = preco;
                Estoque = estoque;
                CategoriaNome = categoriaNome;
            }

            public Guid Id { get; set; }
            public string Nome { get; set; } = string.Empty;
            public decimal Preco { get; set; }
            public int Estoque { get; set; }
            public string CategoriaNome { get; set; } = string.Empty;
        }
    }
}
