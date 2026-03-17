namespace ControlHouseholdExpenses.Domain.Models
{
    /// <summary>
    /// Representa os totais agrupados por categoria.
    /// </summary>
    public class TransactionTotalsItemByCategory
    {
        public int CategoryId { get; set; }
        public string CategoryDescription { get; set; } = string.Empty;
        public decimal TotalExpenses { get; set; }
        public decimal TotalIncomes { get; set; }
        public decimal Balance { get; set; }
    }
}