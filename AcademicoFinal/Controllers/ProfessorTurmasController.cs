using Api_Academico.DTOs;
using Api_Academico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api_Academico.Controllers
{
    [Authorize]
    [Route("api/[controller]")] //api/professorturmas
    [ApiController]
    public class ProfessorTurmasController : ControllerBase
    {
        private readonly IProfessorTurmaService _service;

        public ProfessorTurmasController(IProfessorTurmaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ListarTodos());
        }

        [HttpGet("{professorId}/{turmaId}")]
        public async Task<IActionResult> GetById(int professorId, int turmaId)
        {
            var vinculo = await _service.BuscarPorId(professorId, turmaId);

            if (vinculo == null)
                return NotFound("Vínculo não encontrado.");

            return Ok(vinculo);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProfessorTurmaDTO dto)
        {
            try
            {
                await _service.Criar(dto);
                return Ok("Vínculo criado com sucesso");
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

        [HttpDelete("{professorId}/{turmaId}")]
        public async Task<IActionResult> Deletar(int professorId, int turmaId)
        {
            try
            {
                var deletou = await _service.Delete(professorId, turmaId);

                if (!deletou)
                    return NotFound("Vínculo não encontrado.");

                return Ok("Vínculo deletado com sucesso");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // erro 400
            }
        }
    }
}
