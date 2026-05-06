using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartStock.API.DTOs;
using SmartStock.API.DTOs.SmartStock.API.DTOs;
using SmartStock.API.Models;
using SmartStock.API.Services;
using System.Collections;

namespace SmartStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _service;

        public ProdutosController(IProdutoService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdutoResponseDTO>>> Get()
        {
            try
            {
                var listaDeProdutos = await _service.GetAllAsync();

                if (listaDeProdutos is null || !listaDeProdutos.Any()) 
                    return Ok(new List<ProdutoResponseDTO>());

                return Ok(listaDeProdutos);
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao processar a Lista de Produtos.");
            }
        }

        [HttpGet("categorias/{categoriaId}")]
        public async Task<ActionResult<IEnumerable<ProdutoResponseDTO>>> GetByCategorias(Guid categoriaId)
        {
            try
            {
                var produtos = await _service.GetByCategoriaAsync(categoriaId);

                if (produtos is null || !produtos.Any()) return NotFound("Não existe produto para essa categoria.");

                return Ok(produtos);
            }
            catch (Exception)
            {
                return StatusCode(500, $"Erro interno ao filtrar produtos por categoria.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoResponseDTO>> GetByIdProduto(Guid id)
        {
            var produto = await _service.GetByIdProduto(id);

            if (produto is null)
            {
                return NotFound("O produto não existe.");
            }

            return Ok(produto);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ProdutoResponseDTO>> Post([FromBody] ProdutoCreateDto dto)
        {
            try
            {
                var resultado = await _service.CreateAsync(dto);

                return CreatedAtAction(nameof(GetByIdProduto), new { id = resultado.Id }, resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { erro = "Erro interno ao tentar criar o Produto." });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(Guid id, [FromBody] ProdutoUpdateDto dto)
        {
            try
            {
                var atualizado = await _service.UpdateAsync(id, dto);

                if (!atualizado) return BadRequest("Não foi possível atualizar o Produto.");

                return NoContent();
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao tentar atualizar o Produto.");
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                var deletado = await _service.DeleteAsync(id);

                if (!deletado) return NotFound("Produto não encontrado para exclusão");

                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao tentar remover o Produto.");
            }
        }
    }
}
