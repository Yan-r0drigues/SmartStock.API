using SmartStock.API.DTOs;
using SmartStock.API.Models;

namespace SmartStock.API.Services
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaResponseDto>> GetAllAsync();
        Task<CategoriaResponseDto?> GetByIdAsync(Guid id);
        Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto categoria);
    }
}
