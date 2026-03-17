using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ControlHouseholdExpenses.Domain.Entities
{
    /// <summary>
    /// Representa uma pessoa vinculada às transações financeiras.
    /// A idade da pessoa é utilizada para aplicar regras de negócio
    /// relacionadas ao tipo de transação permitido.
    /// </summary>
    public class People : BaseEntity
    {
        public string Name { get; private set; }
        public int Age { get; private set; }

        public People(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Update(
            string name,
            int age)
        {
            Validate(name, age);

            Name = name;
            Age = age;
        }

        private void Validate(string name, int age)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome é obrigatório.");

            if (name.Length > 200)
                throw new ArgumentException("Nome deve ter no máximo 200 caracteres.");

            if (age < 0)
                throw new ArgumentException("Idade inválida.");
        }

        protected People() { }

    }
}
