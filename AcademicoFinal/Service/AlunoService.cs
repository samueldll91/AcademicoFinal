using Api_Academico.DTOs;
using Api_Academico.Models;
using Api_Academico.Repositories;

namespace Api_Academico.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _repository;
        private readonly ITurmaRepository _turmaRepository;

        public AlunoService(IAlunoRepository repository, ITurmaRepository turmaRepository)
        {
            _repository = repository;
            _turmaRepository = turmaRepository;
        }

        public async Task<List<AlunoDTO>> ListarTodos()
        {
            var alunos = await _repository.GetAll();
            return alunos.Select(ParaDTO).ToList();
        }

        public async Task<AlunoDTO?> BuscarPorId(int id)
        {
            var aluno = await _repository.GetById(id);

            if (aluno == null)
                return null;

            return ParaDTO(aluno);
        }

        public async Task Criar(AlunoDTO dto)
        {
            ValidarCampos(dto);
            await ValidarTurma(dto.TurmaId);

            var matricula = dto.Matricula.Trim();

            if (await _repository.ExisteMatricula(matricula))
                throw new InvalidOperationException("Já existe um aluno com essa matrícula.");

            var aluno = new Aluno
            {
                Nome = dto.Nome.Trim(),
                Matricula = matricula,
                TurmaId = dto.TurmaId
            };

            await _repository.Add(aluno);
        }

        public async Task<AlunoDTO?> UpdateBuscarPorId(int id, AlunoDTO dto)
        {
            var aluno = await _repository.GetById(id);

            if (aluno == null)
                return null;

            ValidarCampos(dto);
            await ValidarTurma(dto.TurmaId);

            var matricula = dto.Matricula.Trim();

            if (await _repository.ExisteMatricula(matricula, id))
                throw new InvalidOperationException("Já existe um aluno com essa matrícula.");

            aluno.Nome = dto.Nome.Trim();
            aluno.Matricula = matricula;
            aluno.TurmaId = dto.TurmaId;

            await _repository.Update(aluno);

            return ParaDTO(aluno);
        }

        public async Task<bool> Delete(int id)
        {
            var aluno = await _repository.GetById(id);

            if (aluno == null)
                return false;

            await _repository.Delete(aluno);

            return true;
        }

        private async Task ValidarTurma(int turmaId)
        {
            var turma = await _turmaRepository.GetById(turmaId);

            if (turma == null)
                throw new Exception($"Turma com id {turmaId} não existe.");
        }

        private static void ValidarCampos(AlunoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new Exception("O nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Matricula))
                throw new Exception("A matrícula é obrigatória.");

            if (dto.TurmaId <= 0)
                throw new Exception("A turma é obrigatória.");
        }

        private static AlunoDTO ParaDTO(Aluno aluno)
        {
            return new AlunoDTO
            {
                Id = aluno.Id,
                Nome = aluno.Nome,
                Matricula = aluno.Matricula,
                TurmaId = aluno.TurmaId
            };
        }
    }
}
