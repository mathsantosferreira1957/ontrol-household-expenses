namespace ControlHouseholdExpenses.Domain.Models
{
    /// <summary>
    /// Representa o retorno dos totais agrupados por categoria.
    /// </summary>
    public class TransactionTotalsByCategoryResult
    {
        public List<TransactionTotalsItemByCategory> Items { get; set; } = new();
        public TransactionTotalsSummary Total { get; set; } = new();
    }
}