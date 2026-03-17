using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlHouseholdExpenses.Domain.Entities
{
    /// <summary>
    /// Representa uma categoria utilizada para classificar transações.
    /// Cada categoria possui uma finalidade que determina
    /// se pode ser usada para receitas ou despesas.
    /// </summary>
    public class Category : BaseEntity
    {
        public string Description { get; private set; }
        public PurposeStatus Purpose { get; private set; }

        [NotMapped]
        public string PurposeDescription => Purpose.GetDescription();

        public Category(string description, PurposeStatus purpose)
        {
            Description = description;
            Purpose = purpose;
        }

        public void Update(
            string description,
            PurposeStatus purpose)
        {
            Validate(description);

            Description = description;
            Purpose = purpose;
        }

        private void Validate(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Nome é obrigatório.");

            if (description.Length > 400)
                throw new ArgumentException("Nome deve ter no máximo 400 caracteres.");
        }
    }
}
