using ControlHouseholdExpenses.Domain.Enum;

namespace ControlHouseholdExpenses.Domain.Common
{
    /// <summary>
    /// Representa os filtros utilizados na consulta paginada de transações.
    /// </summary>
    public class TransactionFilter
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? Id { get; set; }
        public string? Description { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public TypeTransactionStatus? Type { get; set; }
        public int? CategoryId { get; set; }
        public int? PeopleId { get; set; }
    }
}