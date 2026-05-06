using Microsoft.AspNetCore.Mvc;
using SmartStock.API.DTOs;
using SmartStock.API.Models;
using SmartStock.API.Services;

namespace SmartStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> Get()
        {
            try
            {
                var listaCategorias = await _service.GetAllAsync();

                if (listaCategorias is null) return Ok(new List<CategoriaResponseDto>());

                return Ok(listaCategorias);
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao processar a Lista de Categorias.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaResponseDto>> GetById(Guid id)
        {
            try
            {
                var categoria = await _service.GetByIdAsync(id);

                if (categoria is null) return NotFound("O Item não existe.");

                return Ok(categoria);
            }
            catch (Exception)
            {
                return StatusCode(500, $"Erro interno ao tentar buscar a Categoria {id}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaResponseDto>> Post([FromBody] CategoriaCreateDto categoriaDto)
        {
            try
            {
                var resultado = await _service.CreateAsync(categoriaDto);

                return CreatedAtAction(nameof(GetById), new { id = resultado.Id }, resultado);
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao criar a Categoria.");
            }
        } 
    }
}
