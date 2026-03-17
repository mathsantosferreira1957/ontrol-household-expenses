using System.Security.Claims;
using ControlHouseholdExpenses.Application.DTOs.Auth;
using ControlHouseholdExpenses.Application.UseCases.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ControlHouseholdExpenses.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly RegisterUserUseCase _registerUserUseCase;
        private readonly LoginUseCase _loginUseCase;
        private readonly UpdateProfileUseCase _updateProfileUseCase;

        public AuthController(
            RegisterUserUseCase registerUserUseCase,
            LoginUseCase loginUseCase,
            UpdateProfileUseCase updateProfileUseCase)
        {
            _registerUserUseCase = registerUserUseCase;
            _loginUseCase = loginUseCase;
            _updateProfileUseCase = updateProfileUseCase;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            try
            {
                await _registerUserUseCase.ExecuteAsync(dto);
                return StatusCode(201, "Usuário registrado com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _loginUseCase.ExecuteAsync(dto);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                await _updateProfileUseCase.ExecuteAsync(userId, dto);

                return Ok("Perfil atualizado com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}