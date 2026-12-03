using Api_Academico.DTOs;

namespace Api_Academico.Services
{
    public interface IProfessorService
    {
        Task<List<ProfessorDTO>> ListarTodos();
        Task<ProfessorDTO?> BuscarPorId(int id);
        Task Criar(ProfessorDTO dto);
        Task<ProfessorDTO?> UpdateBuscarPorId(int id, ProfessorDTO dto);
        Task<bool> Delete(int id);
    }
}
