using Api_Academico.Models;

namespace Api_Academico.Repositories
{
    public interface IProfessorTurmaRepository
    {
        Task<List<ProfessorTurma>> GetAll();
        Task<ProfessorTurma?> GetById(int professorId, int turmaId);
        Task Add(ProfessorTurma professorTurma);
        Task Delete(ProfessorTurma professorTurma);
    }
}
