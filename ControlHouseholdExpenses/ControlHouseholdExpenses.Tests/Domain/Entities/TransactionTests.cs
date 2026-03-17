using Xunit;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Enum;

namespace ControlHouseholdExpenses.Tests.Domain.Entities
{
    public class TransactionTests
    {
        [Fact]
        public void Should_ThrowException_When_Value_Is_LessThanOrEqualTo_Zero()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new Transaction("Compra", 0, TypeTransactionStatus.Expense, 1, 1));
        }
    }
}