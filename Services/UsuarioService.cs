using Microsoft.EntityFrameworkCore;
using SmartStock.API.Data;
using SmartStock.API.Models;
using SmartStock.API.DTOs;

namespace SmartStock.API.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;
        public UsuarioService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<UsuarioResponseDto>> GetAllAsync()
        {
            var usuarios = await _context.Usuarios.ToListAsync();

            return usuarios.Select(u => new UsuarioResponseDto(
                u.Id,
                u.Email,
                u.Username
            ));
        }

        public async Task<UsuarioResponseDto> CreateAsync(UsuarioCreateDto usuarioDto)
        {
            var usuarioExiste = await GetByUsernameAsync(usuarioDto.Username);

            if (usuarioExiste is not null) return null;

            string senhaCriptografada = BCrypt.Net.BCrypt.HashPassword(usuarioDto.Password);

            var novoUsuario = new Usuario(usuarioDto.Username, usuarioDto.Email, senhaCriptografada);

            await _context.Usuarios.AddAsync(novoUsuario);
            await _context.SaveChangesAsync();

            return new UsuarioResponseDto(
                novoUsuario.Id,
                novoUsuario.Username,
                novoUsuario.Email
            );
        }

        public async Task<UsuarioResponseDto> GetByUsernameAsync(string username)
        {
            var usuarioExiste = await _context.Usuarios.FirstOrDefaultAsync(u=>u.Username == username);

            if (usuarioExiste is null) return null;

            return new UsuarioResponseDto(
                usuarioExiste.Id,
                usuarioExiste.Username,
                usuarioExiste.Email
            );
        }

        public async Task<UsuarioResponseDto> GetByEmailAsync(string email)
        {
            var usuarioExiste = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuarioExiste is null) return null;

            return new UsuarioResponseDto(
                usuarioExiste.Id,
                usuarioExiste.Username,
                usuarioExiste.Email
            );
        }

        public async Task<UsuarioResponseDto> AuthenticateAsync(string email, string password)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
                return null;

            return new UsuarioResponseDto(
                usuario.Id,
                usuario.Username,
                usuario.Email
            );
        }
    }
}
