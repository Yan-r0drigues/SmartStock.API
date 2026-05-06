using Microsoft.AspNetCore.Mvc;
using SmartStock.API.DTOs;
using SmartStock.API.Models;
using SmartStock.API.Services;

namespace SmartStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly IUsuarioService _userService;
        public AuthController(TokenService tokenService, IUsuarioService userService)
        {
            _tokenService = tokenService;
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDto login)
        {
            var usuarioValido = await _userService.AuthenticateAsync(login.Email, login.Password);

            if (usuarioValido is null)
                return Unauthorized(new { message = "Email e Senha inválidos." });

            var token = _tokenService.GenerateToken(usuarioValido.Username);

            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] UsuarioCreateDto usuarioDto)
        {
            var usuarioExiste = await _userService.GetByUsernameAsync(usuarioDto.Username);

            if (usuarioExiste is not null)
            {
                return BadRequest(new { message = "Já existe um usuário com esse username." });
            }

            var usuarioResponse = await _userService.CreateAsync(usuarioDto);

            return Ok(usuarioResponse);
        }
    }
}
