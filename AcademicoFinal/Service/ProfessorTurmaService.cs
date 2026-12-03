using Api_Academico.DTOs;
using Api_Academico.Models;
using Api_Academico.Repositories;

namespace Api_Academico.Services
{
    public class ProfessorTurmaService : IProfessorTurmaService
    {
        private readonly IProfessorTurmaRepository _repository;
        private readonly IProfessorRepository _professorRepository;
        private readonly ITurmaRepository _turmaRepository;

        public ProfessorTurmaService(
            IProfessorTurmaRepository repository,
            IProfessorRepository professorRepository,
            ITurmaRepository turmaRepository)
        {
            _repository = repository;
            _professorRepository = professorRepository;
            _turmaRepository = turmaRepository;
        }

        public async Task<List<ProfessorTurmaDTO>> ListarTodos()
        {
            var vinculos = await _repository.GetAll();
            return vinculos.Select(ParaDTO).ToList();
        }

        public async Task<ProfessorTurmaDTO?> BuscarPorId(int professorId, int turmaId)
        {
            var vinculo = await _repository.GetById(professorId, turmaId);

            if (vinculo == null)
                return null;

            return ParaDTO(vinculo);
        }

        public async Task Criar(ProfessorTurmaDTO dto)
        {
            if (dto.ProfessorId <= 0 || dto.TurmaId <= 0)
                throw new Exception("Professor e turma são obrigatórios.");

            if (await _professorRepository.GetById(dto.ProfessorId) == null)
                throw new Exception($"Professor com id {dto.ProfessorId} não existe.");

            if (await _turmaRepository.GetById(dto.TurmaId) == null)
                throw new Exception($"Turma com id {dto.TurmaId} não existe.");

            if (await _repository.GetById(dto.ProfessorId, dto.TurmaId) != null)
                throw new InvalidOperationException("Esse professor já está vinculado a essa turma.");

            var vinculo = new ProfessorTurma
            {
                ProfessorId = dto.ProfessorId,
                TurmaId = dto.TurmaId
            };

            await _repository.Add(vinculo);
        }

        public async Task<bool> Delete(int professorId, int turmaId)
        {
            var vinculo = await _repository.GetById(professorId, turmaId);

            if (vinculo == null)
                return false;

            await _repository.Delete(vinculo);

            return true;
        }

        private static ProfessorTurmaDTO ParaDTO(ProfessorTurma vinculo)
        {
            return new ProfessorTurmaDTO
            {
                ProfessorId = vinculo.ProfessorId,
                TurmaId = vinculo.TurmaId
            };
        }
    }
}
