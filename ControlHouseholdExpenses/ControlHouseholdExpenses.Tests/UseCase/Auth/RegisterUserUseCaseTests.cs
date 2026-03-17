using System;
using System.Threading.Tasks;
using Moq;
using Xunit;
using ControlHouseholdExpenses.Application.DTOs.Auth;
using ControlHouseholdExpenses.Application.UseCases.Auth;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.ValueObjects;

namespace ControlHouseholdExpenses.Tests.Application.UseCases.Auth
{
    public class RegisterUserUseCaseTests
    {
        [Fact]
        public async Task Should_ThrowException_When_Email_Already_Exists()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();

            var existingUser = new User(
                "Matheus",
                "matheus",
                "matheus@email.com",
                new SenhaHash("hash_existente"));

            userRepositoryMock
                .Setup(x => x.GetByEmailAsync("matheus@email.com"))
                .ReturnsAsync(existingUser);

            var useCase = new RegisterUserUseCase(userRepositoryMock.Object);

            var dto = new RegisterUserDto
            {
                Nome = "Novo Usuário",
                Username = "novo_user",
                Email = "matheus@email.com",
                Senha = "123456"
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(dto));

            // Assert
            Assert.Equal("Já existe um usuário com este email.", exception.Message);
        }

        [Fact]
        public async Task Should_ThrowException_When_Username_Already_Exists()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();

            userRepositoryMock
                .Setup(x => x.GetByEmailAsync("novo@email.com"))
                .ReturnsAsync((User?)null);

            var existingUser = new User(
                "Matheus",
                "matheus",
                "matheus@email.com",
                new SenhaHash("hash_existente"));

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("matheus"))
                .ReturnsAsync(existingUser);

            var useCase = new RegisterUserUseCase(userRepositoryMock.Object);

            var dto = new RegisterUserDto
            {
                Nome = "Novo Usuário",
                Username = "matheus",
                Email = "novo@email.com",
                Senha = "123456"
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(dto));

            // Assert
            Assert.Equal("Já existe um usuário com este username.", exception.Message);
        }

        [Fact]
        public async Task Should_Register_User_When_Data_Is_Valid()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();

            userRepositoryMock
                .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            var useCase = new RegisterUserUseCase(userRepositoryMock.Object);

            var dto = new RegisterUserDto
            {
                Nome = "Matheus Ferreira",
                Username = "matheusf",
                Email = "matheus@email.com",
                Senha = "123456"
            };

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert
            userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
        }
    }
}