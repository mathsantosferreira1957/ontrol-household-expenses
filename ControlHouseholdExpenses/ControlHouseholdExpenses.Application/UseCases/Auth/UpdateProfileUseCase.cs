using ControlHouseholdExpenses.Application.DTOs.Auth;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.ValueObjects;

namespace ControlHouseholdExpenses.Application.UseCases.Auth
{
    public class UpdateProfileUseCase
    {
        private readonly IUserRepository _userRepository;

        public UpdateProfileUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task ExecuteAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new ArgumentException("Usuário não encontrado.");

            var senhaAtualValida = BCrypt.Net.BCrypt.Verify(dto.SenhaAtual, user.Senha.Valor);

            if (!senhaAtualValida)
                throw new ArgumentException("Senha atual inválida.");

            user.AtualizarNome(dto.Nome.Trim());

            if (!string.IsNullOrWhiteSpace(dto.NovaSenha))
            {
                var novaSenhaHash = new SenhaHash(BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha));
                user.AtualizarSenha(novaSenhaHash);
            }

            await _userRepository.UpdateAsync(user);
        }
    }
}