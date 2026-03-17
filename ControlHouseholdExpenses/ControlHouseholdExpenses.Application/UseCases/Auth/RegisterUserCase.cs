using ControlHouseholdExpenses.Application.DTOs.Auth;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.ValueObjects;

namespace ControlHouseholdExpenses.Application.UseCases.Auth
{
    public class RegisterUserUseCase
    {
        private readonly IUserRepository _userRepository;

        public RegisterUserUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task ExecuteAsync(RegisterUserDto dto)
        {
            var email = dto.Email.Trim();
            var username = dto.Username.Trim();

            var existingEmail = await _userRepository.GetByEmailAsync(email);
            if (existingEmail != null)
                throw new ArgumentException("Já existe um usuário com este email.");

            var existingUsername = await _userRepository.GetByUsernameAsync(username);
            if (existingUsername != null)
                throw new ArgumentException("Já existe um usuário com este username.");

            var senhaHash = new SenhaHash(BCrypt.Net.BCrypt.HashPassword(dto.Senha));

            var user = new User(
                dto.Nome.Trim(),
                username,
                email,
                senhaHash
            );

            await _userRepository.AddAsync(user);
        }
    }
}