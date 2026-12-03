using Api_Academico.DTOs;
using Api_Academico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api_Academico.Controllers
{
    [Authorize]
    [Route("api/[controller]")] //api/professores
    [ApiController]
    public class ProfessoresController : ControllerBase
    {
        private readonly IProfessorService _service;

        public ProfessoresController(IProfessorService service)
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
            var professor = await _service.BuscarPorId(id);

            if (professor == null)
                return NotFound($"Professor com id {id} não encontrado.");

            return Ok(professor);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProfessorDTO professorDto)
        {
            try
            {
                await _service.Criar(professorDto);
                return Ok("Professor criado com sucesso");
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

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ProfessorDTO dto)
        {
            try
            {
                var professor = await _service.UpdateBuscarPorId(id, dto);

                if (professor == null)
                    return NotFound($"Professor com id {id} não encontrado.");

                return Ok(professor);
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                var deletou = await _service.Delete(id);

                if (!deletou)
                    return NotFound($"Professor com id {id} não encontrado.");

                return Ok("Professor deletado com sucesso");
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
