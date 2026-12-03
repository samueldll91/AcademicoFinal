using Api_Academico.DTOs;

namespace Api_Academico.Services
{
    public interface ITurmaService
    {
        Task<List<TurmaDTO>> ListarTodos();
        Task<TurmaDTO?> BuscarPorId(int id);
        Task Criar(TurmaDTO dto);
        Task<TurmaDTO?> UpdateBuscarPorId(int id, TurmaDTO dto);
        Task<bool> Delete(int id);
    }
}
