using Microsoft.EntityFrameworkCore;
using SmartStock.API.Data;
using SmartStock.API.DTOs;
using SmartStock.API.Models;

namespace SmartStock.API.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly AppDbContext _context;

        public CategoriaService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<CategoriaResponseDto>> GetAllAsync()
        {
            var listaDeCategorias = await _context.Categorias.ToListAsync();

            if (listaDeCategorias is null) return null;

            return listaDeCategorias.Select(c => new CategoriaResponseDto(
                c.Id,
                c.Nome
            ));
        }

        public async Task<CategoriaResponseDto?> GetByIdAsync(Guid id)
        {
            var categoriaExistente = await _context.Categorias.FindAsync(id);

            if (categoriaExistente is null) return null;

            return new CategoriaResponseDto(categoriaExistente.Id, categoriaExistente.Nome);
        }

        public async Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto categoriaDto)
        {
            var categoriaCriada = new Categoria(categoriaDto.Nome);

            await _context.Categorias.AddAsync(categoriaCriada);
            await _context.SaveChangesAsync();
            return new CategoriaResponseDto(categoriaCriada.Id, categoriaCriada.Nome);
        }
    }
}
