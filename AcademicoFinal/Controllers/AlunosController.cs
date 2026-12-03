using Api_Academico.DTOs;
using Api_Academico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api_Academico.Controllers
{
    [Authorize]
    [Route("api/[controller]")] //api/alunos
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private readonly IAlunoService _service;

        public AlunosController(IAlunoService service)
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
            var aluno = await _service.BuscarPorId(id);

            if (aluno == null)
                return NotFound($"Aluno com id {id} não encontrado.");

            return Ok(aluno);
        }

        [HttpPost]
        public async Task<IActionResult> Post(AlunoDTO alunoDto)
        {
            try
            {
                await _service.Criar(alunoDto);
                return Ok("Aluno criado com sucesso");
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
        public async Task<IActionResult> Atualizar(int id, [FromBody] AlunoDTO dto)
        {
            try
            {
                var aluno = await _service.UpdateBuscarPorId(id, dto);

                if (aluno == null)
                    return NotFound($"Aluno com id {id} não encontrado.");

                return Ok(aluno);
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
                    return NotFound($"Aluno com id {id} não encontrado.");

                return Ok("Aluno deletado com sucesso");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // erro 400
            }
        }
    }
}
