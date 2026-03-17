using ControlHouseholdExpenses.Domain.Exceptions;

namespace ControlHouseholdExpenses.Domain.ValueObjects
{
    public class SenhaHash
    {
        public string Valor { get; private set; } = string.Empty;

        private SenhaHash() { } // EF Core

        public SenhaHash(string hash)
        {
            if (string.IsNullOrWhiteSpace(hash))
                throw new DomainException("Hash de senha inválido");

            Valor = hash;
        }

        public override bool Equals(object? obj)
        {
            if (obj is SenhaHash other)
                return Valor == other.Valor;

            return false;
        }

        public override int GetHashCode() => Valor.GetHashCode();

        public override string ToString() => "****";

        public static implicit operator string(SenhaHash senha) => senha.Valor;
    }
}