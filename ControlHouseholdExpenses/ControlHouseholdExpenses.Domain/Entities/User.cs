using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Exceptions;
using ControlHouseholdExpenses.Domain.ValueObjects;

namespace ControlHouseholdExpenses.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Nome { get; private set; } = string.Empty;
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public SenhaHash Senha { get; private set; } = null!;

        private User() { } // EF Core

        public User(string nome, string username, string email, SenhaHash senha)
        {
            ValidarNome(nome);
            ValidarUsername(username);
            ValidarEmail(email);

            Nome = nome;
            Username = username;
            Email = email;
            Senha = senha;
        }

        public void AtualizarNome(string nome)
        {
            ValidarNome(nome);
            Nome = nome;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AtualizarUsername(string username)
        {
            ValidarUsername(username);
            Username = username;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AtualizarSenha(SenhaHash novaSenha)
        {
            Senha = novaSenha;
            UpdatedAt = DateTime.UtcNow;
        }

        private static void ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new DomainException("Nome é obrigatório");

            if (nome.Length < 3)
                throw new DomainException("Nome deve ter pelo menos 3 caracteres");
        }

        private static void ValidarUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new DomainException("Username é obrigatório");

            if (username.Length < 3)
                throw new DomainException("Username deve ter pelo menos 3 caracteres");
        }

        private static void ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email é obrigatório");
        }
    }
}