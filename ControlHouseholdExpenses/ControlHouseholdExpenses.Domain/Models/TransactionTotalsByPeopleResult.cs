
namespace ControlHouseholdExpenses.Domain.Models
{
    /// <summary>
    /// Representa o retorno dos totais agrupados por pessoa.
    /// </summary>
    public class TransactionTotalsByPeopleResult
    {
        public List<TransactionTotalsItemByPeople> Items { get; set; } = new();
        public TransactionTotalsSummary Total { get; set; } = new();
    }
}