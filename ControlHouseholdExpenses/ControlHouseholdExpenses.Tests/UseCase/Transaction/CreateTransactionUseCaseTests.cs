using System;
using System.Threading.Tasks;
using Moq;
using Xunit;
using ControlHouseholdExpenses.Application.DTOs.Transaction;
using ControlHouseholdExpenses.Application.UseCases.Transaction;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Enum;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Tests.UseCases.Transaction
{
    public class CreateTransactionUseCaseTests
    {
        [Fact]
        public async Task Should_ThrowException_When_People_Is_Under18_And_Transaction_Is_Income()
        {
            // Arrange
            var transactionRepositoryMock = new Mock<ITransactionRepository>();
            var peopleRepositoryMock = new Mock<IPeopleRepository>();
            var categoryRepositoryMock = new Mock<ICategoryRepository>();

            var people = new People("João", 16);
            var category = new Category("Mesada", PurposeStatus.Both);

            peopleRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(people);

            categoryRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(category);

            var useCase = new CreateTransactionUseCase(
                transactionRepositoryMock.Object,
                peopleRepositoryMock.Object,
                categoryRepositoryMock.Object);

            var dto = new CreateTransactionDto
            {
                Description = "Recebimento",
                Value = 100,
                Type = TypeTransactionStatus.Expense,
                CategoryId = 1,
                PeopleId = 1
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(dto));

            Assert.Equal("Para menores de idade, apenas despesas são permitidas.", exception.Message);
        }

        [Fact]
        public async Task Should_CreateTransaction_When_People_Is_Under18_And_Transaction_Is_Expense()
        {
            // Arrange
            var transactionRepositoryMock = new Mock<ITransactionRepository>();
            var peopleRepositoryMock = new Mock<IPeopleRepository>();
            var categoryRepositoryMock = new Mock<ICategoryRepository>();

            var people = new People("João", 16);
            var category = new Category("Lanche", PurposeStatus.Expense);

            peopleRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(people);

            categoryRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(category);

            var useCase = new CreateTransactionUseCase(
                transactionRepositoryMock.Object,
                peopleRepositoryMock.Object,
                categoryRepositoryMock.Object);

            var dto = new CreateTransactionDto
            {
                Description = "Lanche",
                Value = 25,
                Type = TypeTransactionStatus.Expense,
                CategoryId = 1,
                PeopleId = 1
            };

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert
            transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<ControlHouseholdExpenses.Domain.Entities.Transaction>()),
                Times.Once
            );
        }
    }
}