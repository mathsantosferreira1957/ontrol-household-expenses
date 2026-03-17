using ControlHouseholdExpenses.Application.DTOs.Auth;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.Auth
{
    public class LoginUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public LoginUseCase(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto> ExecuteAsync(LoginDto dto)
        {
            var login = dto.Login.Trim();

            var user = await _userRepository.GetByEmailAsync(login);

            if (user == null)
                user = await _userRepository.GetByUsernameAsync(login);

            if (user == null)
                throw new ArgumentException("Usuário ou senha inválidos.");

            var senhaValida = BCrypt.Net.BCrypt.Verify(dto.Senha, user.Senha.Valor);

            if (!senhaValida)
                throw new ArgumentException("Usuário ou senha inválidos.");

            var token = _tokenService.GenerateToken(user);

            return new LoginResponseDto
            {
                Token = token,
                Nome = user.Nome,
                Username = user.Username,
                Email = user.Email
            };
        }
    }
}