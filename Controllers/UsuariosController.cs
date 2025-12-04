using Microsoft.AspNetCore.Mvc;
using APIUsuarios.Application.Services;
using APIUsuarios.Application.DTOs;

namespace APIUsuarios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuariosController(IUsuarioService service)
        {
            _service = service;
        }

        // GET api/usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioReadDto>>> Listar(CancellationToken ct)
        {
            var result = await _service.ListarAsync(ct);
            return Ok(result);
        }

        // GET api/usuarios/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioReadDto>> Buscar(int id, CancellationToken ct)
        {
            var result = await _service.BuscarPorIdAsync(id, ct);
            return Ok(result);
        }

        // POST api/usuarios
        [HttpPost]
        public async Task<ActionResult<UsuarioReadDto>> Criar(UsuarioCreateDto dto, CancellationToken ct)
        {
            var result = await _service.CriarAsync(dto, ct);
            return CreatedAtAction(nameof(Buscar), new { id = result.Id }, result);
        }

        // PUT api/usuarios/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<UsuarioReadDto>> Atualizar(int id, UsuarioUpdateDto dto, CancellationToken ct)
        {
            var result = await _service.AtualizarAsync(id, dto, ct);
            return Ok(result);
        }

        // DELETE api/usuarios/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id, CancellationToken ct)
        {
            await _service.RemoverAsync(id, ct);
            return NoContent();
        }
    }
}
