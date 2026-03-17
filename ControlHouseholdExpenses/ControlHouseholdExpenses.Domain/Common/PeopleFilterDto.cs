using ControlHouseholdExpenses.Domain.Enum;

namespace ControlHouseholdExpenses.Domain.Common
{
    /// <summary>
    /// Representa os filtros utilizados na consulta paginada de pessoas.
    /// </summary>
    public class PeopleFilter
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? id { get; set; }
        public int? Age { get; set; }
        public EntityStatus? Status { get; set; }
        public string? Name { get; set; }
    }
}