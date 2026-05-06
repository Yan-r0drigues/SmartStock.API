namespace SmartStock.API.Models
{
    public class Produto
    {
        protected Produto() { }

        public Produto(string nome, decimal preco, int estoque, Guid categoriaId)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Preco = preco;
            Estoque = estoque;
            CategoriaId = categoriaId;
        }

        public Guid Id { get; init; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int Estoque { get; private set; }

        public Guid CategoriaId { get; private set; }
        public Categoria? Categoria { get; private set; }
       

        public void DefinirNome(string nome)
        {
            Nome = nome;
        }

        public void DefinirPreco(decimal preco)
        {
            if (preco < 0)
                throw new ArgumentException("Preço inválido.");

            Preco = preco;
        }

        public void DefinirEstoque(int estoque)
        {
            Estoque = estoque;
        }

        public void DefinirCategoriaId(Guid categoriaId)
        {
            CategoriaId = categoriaId;
        }
    }
}
