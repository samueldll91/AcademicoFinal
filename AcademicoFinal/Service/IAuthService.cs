using Api_Academico.DTOs;

namespace Api_Academico.Services
{
    public interface IAuthService
    {
        string? Login(LoginDTO dto);
    }
}