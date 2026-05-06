using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SmartStock.API.Data;
using SmartStock.API.DTOs;
using SmartStock.API.DTOs.SmartStock.API.DTOs;
using SmartStock.API.Models;

namespace SmartStock.API.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly AppDbContext _context;

        public ProdutoService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<ProdutoResponseDTO>> GetAllAsync()
        {
            var produtos = await _context.Produtos.Include(p=>p.Categoria).ToListAsync();

            return produtos.Select(p => new ProdutoResponseDTO(
                p.Id,
                p.Nome,
                p.Preco,
                p.Estoque,
                p.Categoria?.Nome ?? "Sem Categoria" 
            ));
        }

        public async Task<ProdutoResponseDTO> CreateAsync(ProdutoCreateDto produtoDto)
        {
            if (produtoDto.Preco <= 0)
            {
                throw new ArgumentException("O preço do produto deve ser maior que zero.");
            }

            var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == produtoDto.CategoriaId);
            if (!categoriaExiste)
            {
                throw new ArgumentException("A categoria informada não existe no sistema.");
            }

            var novoProduto = new Produto(produtoDto.Nome, produtoDto.Preco, produtoDto.Estoque, produtoDto.CategoriaId);

            await _context.Produtos.AddAsync(novoProduto);
            await _context.SaveChangesAsync();

            return new ProdutoResponseDTO(
                novoProduto.Id,
                novoProduto.Nome,
                novoProduto.Preco,
                novoProduto.Estoque,
                novoProduto.Categoria?.Nome ?? "Sem Categoria"
            );
        }

        public async Task<IEnumerable<ProdutoResponseDTO>> GetByCategoriaAsync(Guid categoriaId)
        {
            var produtosRetornados = await _context.Produtos
                .Include(p => p.Categoria)
                .Where(p => p.CategoriaId == categoriaId)
                .ToListAsync();

            return produtosRetornados.Select(p => new ProdutoResponseDTO(
                p.Id,
                p.Nome,
                p.Preco,
                p.Estoque,
                p.Categoria?.Nome ?? "Sem Categoria"
            ));
        }

        public async Task<bool> UpdateAsync(Guid id, ProdutoUpdateDto produtoDto)
        {
            var produtoExistente = await _context.Produtos.FindAsync(id);

            if (produtoExistente is null) return false;

            produtoExistente.DefinirNome(produtoDto.Nome);
            produtoExistente.DefinirPreco(produtoDto.Preco);
            produtoExistente.DefinirEstoque(produtoDto.Estoque);
            produtoExistente.DefinirCategoriaId(produtoDto.CategoriaId);

            _context.Update(produtoExistente);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var produtoExistente = await _context.Produtos.FindAsync(id);

            if (produtoExistente is null) return false;

            _context.Produtos.Remove(produtoExistente);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ProdutoResponseDTO> GetByIdProduto(Guid id)
        {
            var produtoExiste = await _context.Produtos.FindAsync(id);

            if (produtoExiste is null)
                return null;

            return new ProdutoResponseDTO(
                produtoExiste.Id,
                produtoExiste.Nome,
                produtoExiste.Preco,
                produtoExiste.Estoque,
                produtoExiste.Categoria?.Nome ?? "Sem Categoria"
            );
        }
    }
}
