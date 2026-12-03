using Api_Academico.DTOs;

namespace Api_Academico.Services
{
    public interface IAlunoService
    {
        Task<List<AlunoDTO>> ListarTodos();
        Task<AlunoDTO?> BuscarPorId(int id);
        Task Criar(AlunoDTO dto);
        Task<AlunoDTO?> UpdateBuscarPorId(int id, AlunoDTO dto);
        Task<bool> Delete(int id);
    }
}
