using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlHouseholdExpenses.Domain.Entities
{

    /// <summary>
    /// Representa uma transação financeira do sistema.
    /// Pode ser uma receita ou despesa vinculada a uma pessoa e a uma categoria.
    /// </summary>
    /// <remarks>
    /// Esta entidade contém validações de regras de negócio como:
    /// - descrição obrigatória
    /// - valor positivo
    /// - validação de categoria e pessoa.
    /// </remarks>
    public class Transaction : BaseEntity
    {
        public string Description { get; private set; }
        public decimal Value { get; private set; }
        public TypeTransactionStatus Type { get; private set; }

        public int CategoryId { get; private set; }
        public int PeopleId { get; private set; }

        public Category Category { get; private set; }
        public People People { get; private set; }

        [NotMapped]
        public string TypeDescription => Type.GetDescription();

        public Transaction(
            string description,
            decimal value,
            TypeTransactionStatus type,
            int categoryId,
            int peopleId)
        {
            Validate(description, value, categoryId, peopleId);

            Description = description;
            Value = value;
            Type = type;
            CategoryId = categoryId;
            PeopleId = peopleId;
        }

        public void Update(
            string description,
            decimal value,
            TypeTransactionStatus type,
            int categoryId,
            int peopleId)
        {
            Validate(description, value, categoryId, peopleId);

            Description = description;
            Value = value;
            Type = type;
            CategoryId = categoryId;
            PeopleId = peopleId;
            UpdatedAt = DateTime.UtcNow;
        }

        private void Validate(string description, decimal value, int categoryId, int peopleId)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Descrição é obrigatória.");

            if (description.Length > 400)
                throw new ArgumentException("Descrição deve ter no máximo 400 caracteres.");

            if (value <= 0)
                throw new ArgumentException("O valor deve ser positivo.");

            if (categoryId <= 0)
                throw new ArgumentException("Categoria inválida.");

            if (peopleId <= 0)
                throw new ArgumentException("Pessoa inválida.");
        }

        protected Transaction() { }
    }
}