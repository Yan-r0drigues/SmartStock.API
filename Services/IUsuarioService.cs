using SmartStock.API.Models;
using SmartStock.API.DTOs;

namespace SmartStock.API.Services
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioResponseDto>> GetAllAsync();
        Task<UsuarioResponseDto> CreateAsync(UsuarioCreateDto usuario);
        Task<UsuarioResponseDto> GetByUsernameAsync(string username);
        Task<UsuarioResponseDto> GetByEmailAsync(string email);
        Task<UsuarioResponseDto> AuthenticateAsync(string email, string passoword);
    }
}
