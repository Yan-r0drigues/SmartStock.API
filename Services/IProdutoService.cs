using SmartStock.API.DTOs;
using SmartStock.API.DTOs.SmartStock.API.DTOs;
using SmartStock.API.Models;

namespace SmartStock.API.Services
{
    public interface IProdutoService
    {
        Task<IEnumerable<ProdutoResponseDTO>> GetAllAsync();
        Task<IEnumerable<ProdutoResponseDTO>> GetByCategoriaAsync(Guid categoriaId);
        Task<ProdutoResponseDTO?> GetByIdProduto(Guid id);

        Task<ProdutoResponseDTO> CreateAsync(ProdutoCreateDto produto);

        Task<bool> UpdateAsync(Guid id, ProdutoUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
