namespace ControlHouseholdExpenses.Application.DTOs.Transaction
{
    public class TransactionFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? Id { get; set; }
        public string? Description { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public int? Type { get; set; }
        public int? CategoryId { get; set; }
        public int? PeopleId { get; set; }
    }
}