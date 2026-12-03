using Api_Academico.Models;

namespace Api_Academico.Repositories
{
    public interface IProfessorRepository
    {
        Task<List<Professor>> GetAll();
        Task<Professor?> GetById(int id);
        Task Add(Professor professor);
        Task Update(Professor professor);
        Task Delete(Professor professor);
        Task<bool> ExisteMatricula(string matricula, int? ignorarId = null);
        Task<bool> ExisteTurmas(int professorId);
    }
}
