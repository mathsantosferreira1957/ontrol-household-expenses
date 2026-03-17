namespace ControlHouseholdExpenses.Domain.Models
{
    /// <summary>
    /// Representa o resumo financeiro das transações filtradas.
    /// </summary>
    public class TransactionTotalsSummary
    {
        public decimal TotalExpenses { get; set; }
        public decimal TotalIncomes { get; set; }

        /// <summary>
        /// Saldo final calculado com base nas receitas e despesas.
        /// </summary>
        public decimal Balance { get; set; }
    }
}