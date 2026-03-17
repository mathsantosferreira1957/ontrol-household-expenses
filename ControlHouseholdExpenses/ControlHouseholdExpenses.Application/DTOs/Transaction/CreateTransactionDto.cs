using ControlHouseholdExpenses.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlHouseholdExpenses.Application.DTOs.Transaction
{
    public class CreateTransactionDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public TypeTransactionStatus Type { get; set; }
        public int CategoryId { get; set; }
        public int PeopleId { get; set; }
    }
}
