using AutenticadorJWT.DTOs;
using AutenticadorJWT.Repositories;
using AutenticadorJWT.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutenticadorJWT.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserRepository _userRepository;
        private readonly JwtService _jwtService;

        public AuthController(UserRepository Repo, JwtService jwt)
        {
            _userRepository = Repo;
            _jwtService = jwt;
        }

        [HttpPost]        
        public IActionResult Login(LoginRequest request)
        {
            var user = _userRepository.GetUser(request.UserName, request.Password);

            if (user == null)
            {
                return Unauthorized("Usuário ou senha inválidos");
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                user.UserId,
                user.Username,
                user.Name,
                user.AccessLevel
            });
        }
    }
}
