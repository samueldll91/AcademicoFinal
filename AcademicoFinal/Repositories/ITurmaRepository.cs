using Api_Academico.Models;

namespace Api_Academico.Repositories
{
    public interface ITurmaRepository
    {
        Task<List<Turma>> GetAll();
        Task<Turma?> GetById(int id);
        Task Add(Turma turma);
        Task Update(Turma turma);
        Task Delete(Turma turma);
        Task<bool> ExisteAlunos(int turmaId);
        Task<bool> ExisteProfessores(int turmaId);
    }
}
