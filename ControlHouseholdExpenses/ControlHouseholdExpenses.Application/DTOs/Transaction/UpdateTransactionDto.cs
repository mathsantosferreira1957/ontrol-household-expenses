using ControlHouseholdExpenses.Domain.Enum;

namespace ControlHouseholdExpenses.Application.DTOs.Transaction
{
    public class UpdateTransactionDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public TypeTransactionStatus Type { get; set; }
        public int CategoryId { get; set; }
        public int PeopleId { get; set; }
    }
}