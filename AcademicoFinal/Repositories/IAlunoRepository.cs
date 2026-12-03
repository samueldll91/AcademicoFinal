using Api_Academico.Models;

namespace Api_Academico.Repositories
{
    public interface IAlunoRepository
    {
        Task<List<Aluno>> GetAll();
        Task<Aluno?> GetById(int id);
        Task Add(Aluno aluno);
        Task Update(Aluno aluno);
        Task Delete(Aluno aluno);
        Task<bool> ExisteMatricula(string matricula, int? ignorarId = null);
    }
}
