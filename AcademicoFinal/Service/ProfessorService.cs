using Api_Academico.DTOs;
using Api_Academico.Models;
using Api_Academico.Repositories;

namespace Api_Academico.Services
{
    public class ProfessorService : IProfessorService
    {
        private readonly IProfessorRepository _repository;

        public ProfessorService(IProfessorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProfessorDTO>> ListarTodos()
        {
            var professores = await _repository.GetAll();
            return professores.Select(ParaDTO).ToList();
        }

        public async Task<ProfessorDTO?> BuscarPorId(int id)
        {
            var professor = await _repository.GetById(id);

            if (professor == null)
                return null;

            return ParaDTO(professor);
        }

        public async Task Criar(ProfessorDTO dto)
        {
            ValidarCampos(dto);

            var matricula = dto.Matricula.Trim();

            if (await _repository.ExisteMatricula(matricula))
                throw new InvalidOperationException("Já existe um professor com essa matrícula.");

            var professor = new Professor
            {
                Matricula = matricula,
                Nome = dto.Nome.Trim(),
                Salario = dto.Salario
            };

            await _repository.Add(professor);
        }

        public async Task<ProfessorDTO?> UpdateBuscarPorId(int id, ProfessorDTO dto)
        {
            var professor = await _repository.GetById(id);

            if (professor == null)
                return null;

            ValidarCampos(dto);

            var matricula = dto.Matricula.Trim();

            if (await _repository.ExisteMatricula(matricula, id))
                throw new InvalidOperationException("Já existe um professor com essa matrícula.");

            professor.Matricula = matricula;
            professor.Nome = dto.Nome.Trim();
            professor.Salario = dto.Salario;

            await _repository.Update(professor);

            return ParaDTO(professor);
        }

        public async Task<bool> Delete(int id)
        {
            var professor = await _repository.GetById(id);

            if (professor == null)
                return false;

            if (await _repository.ExisteTurmas(id))
                throw new InvalidOperationException("Não é possível excluir o professor, pois ele está vinculado a turmas.");

            await _repository.Delete(professor);

            return true;
        }

        private static void ValidarCampos(ProfessorDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Matricula))
                throw new Exception("A matrícula é obrigatória.");

            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new Exception("O nome é obrigatório.");

            if (dto.Salario < 0)
                throw new Exception("O salário deve ser maior ou igual a zero.");
        }

        private static ProfessorDTO ParaDTO(Professor professor)
        {
            return new ProfessorDTO
            {
                Id = professor.Id,
                Matricula = professor.Matricula,
                Nome = professor.Nome,
                Salario = professor.Salario
            };
        }
    }
}
