using ControlHouseholdExpenses.Domain.Enum;

namespace ControlHouseholdExpenses.Application.DTOs.Category
{
    public class CategoryFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? Id { get; set; }
        public string? Description { get; set; }
        public PurposeStatus? Purpose { get; set; }
    }
}