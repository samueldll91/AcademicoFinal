using Api_Academico.DTOs;
using Api_Academico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api_Academico.Controllers
{
    [Route("api/[controller]")] //api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login(LoginDTO dto)
        {
            var token = _service.Login(dto);

            if (token == null)
                return Unauthorized("Usuário ou senha inválidos."); // erro 401

            return Ok(new { token });
        }
    }
}