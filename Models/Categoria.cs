namespace SmartStock.API.Models
{
    public class Categoria
    {
        protected Categoria() { }

        public Categoria(string nome)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Produtos = new List<Produto>();
        }

        public Guid Id { get; init; }
        public string Nome { get; private set; }

        public ICollection<Produto> Produtos { get; private set; }

        public void DefinirNome(string nome)
        {
            Nome = nome;
        }
    }
}
