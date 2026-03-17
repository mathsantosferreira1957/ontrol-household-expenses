namespace ControlHouseholdExpenses.Domain.Models
{
    /// <summary>
    /// Representa os totais agrupados por pessoa.
    /// </summary>
    public class TransactionTotalsItemByPeople
    {
        public int PeopleId { get; set; }
        public string PeopleName { get; set; } = string.Empty;
        public decimal TotalExpenses { get; set; }
        public decimal TotalIncomes { get; set; }
        public decimal Balance { get; set; }
    }
}