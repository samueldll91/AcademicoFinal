using Api_Academico.DTOs;
using Api_Academico.Models;
using Api_Academico.Repositories;

namespace Api_Academico.Services
{
    public class TurmaService : ITurmaService
    {
        private readonly ITurmaRepository _repository;

        public TurmaService(ITurmaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TurmaDTO>> ListarTodos()
        {
            var turmas = await _repository.GetAll();
            return turmas.Select(ParaDTO).ToList();
        }

        public async Task<TurmaDTO?> BuscarPorId(int id)
        {
            var turma = await _repository.GetById(id);

            if (turma == null)
                return null;

            return ParaDTO(turma);
        }

        public async Task Criar(TurmaDTO dto)
        {
            ValidarCampos(dto);

            var turma = new Turma
            {
                NivelEnsino = dto.NivelEnsino.Trim(),
                Serie = dto.Serie.Trim(),
                Turno = dto.Turno.Trim()
            };

            await _repository.Add(turma);
        }

        public async Task<TurmaDTO?> UpdateBuscarPorId(int id, TurmaDTO dto)
        {
            var turma = await _repository.GetById(id);

            if (turma == null)
                return null;

            ValidarCampos(dto);

            turma.NivelEnsino = dto.NivelEnsino.Trim();
            turma.Serie = dto.Serie.Trim();
            turma.Turno = dto.Turno.Trim();

            await _repository.Update(turma);

            return ParaDTO(turma);
        }

        public async Task<bool> Delete(int id)
        {
            var turma = await _repository.GetById(id);

            if (turma == null)
                return false;

            if (await _repository.ExisteAlunos(id))
                throw new InvalidOperationException("Não é possível excluir a turma, pois existem alunos vinculados a ela.");

            if (await _repository.ExisteProfessores(id))
                throw new InvalidOperationException("Não é possível excluir a turma, pois existem professores vinculados a ela.");

            await _repository.Delete(turma);

            return true;
        }

        private static void ValidarCampos(TurmaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NivelEnsino))
                throw new Exception("O nível de ensino é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Serie))
                throw new Exception("A série é obrigatória.");

            if (string.IsNullOrWhiteSpace(dto.Turno))
                throw new Exception("O turno é obrigatório.");
        }

        private static TurmaDTO ParaDTO(Turma turma)
        {
            return new TurmaDTO
            {
                Id = turma.Id,
                NivelEnsino = turma.NivelEnsino,
                Serie = turma.Serie,
                Turno = turma.Turno
            };
        }
    }
}
