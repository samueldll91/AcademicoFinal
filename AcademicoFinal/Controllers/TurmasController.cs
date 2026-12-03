using Api_Academico.DTOs;
using Api_Academico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api_Academico.Controllers
{
    [Authorize]
    [Route("api/[controller]")] //api/turmas
    [ApiController]
    public class TurmasController : ControllerBase
    {
        private readonly ITurmaService _service;

        public TurmasController(ITurmaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ListarTodos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var turma = await _service.BuscarPorId(id);

            if (turma == null)
                return NotFound($"Turma com id {id} não encontrada.");

            return Ok(turma);
        }

        [HttpPost]
        public async Task<IActionResult> Post(TurmaDTO turmaDto)
        {
            try
            {
                await _service.Criar(turmaDto);
                return Ok("Turma criada com sucesso");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // erro 400
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] TurmaDTO dto)
        {
            try
            {
                var turma = await _service.UpdateBuscarPorId(id, dto);

                if (turma == null)
                    return NotFound($"Turma com id {id} não encontrada.");

                return Ok(turma);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // erro 400
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                var deletou = await _service.Delete(id);

                if (!deletou)
                    return NotFound($"Turma com id {id} não encontrada.");

                return Ok("Turma deletada com sucesso");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // erro 409
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // erro 400
            }
        }
    }
}
