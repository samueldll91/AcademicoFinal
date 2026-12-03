using Api_Academico.DTOs;

namespace Api_Academico.Services
{
    public interface IProfessorTurmaService
    {
        Task<List<ProfessorTurmaDTO>> ListarTodos();
        Task<ProfessorTurmaDTO?> BuscarPorId(int professorId, int turmaId);
        Task Criar(ProfessorTurmaDTO dto);
        Task<bool> Delete(int professorId, int turmaId);
    }
}
