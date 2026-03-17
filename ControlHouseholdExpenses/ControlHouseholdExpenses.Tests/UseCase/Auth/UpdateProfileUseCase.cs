using System;
using System.Threading.Tasks;
using Moq;
using Xunit;
using BCrypt.Net;
using ControlHouseholdExpenses.Application.DTOs.Auth;
using ControlHouseholdExpenses.Application.UseCases.Auth;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.ValueObjects;

namespace ControlHouseholdExpenses.Tests.Application.UseCases.Auth
{
    public class UpdateProfileUseCaseTests
    {
        [Fact]
        public async Task Should_ThrowException_When_User_Does_Not_Exist()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();

            userRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((User?)null);

            var useCase = new UpdateProfileUseCase(userRepositoryMock.Object);

            var dto = new UpdateProfileDto
            {
                Nome = "Novo Nome",
                SenhaAtual = "123456",
                NovaSenha = "654321"
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(1, dto));

            // Assert
            Assert.Equal("Usuário não encontrado.", exception.Message);
        }

        [Fact]
        public async Task Should_ThrowException_When_CurrentPassword_Is_Invalid()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();

            var senhaHash = new SenhaHash(BCrypt.Net.BCrypt.HashPassword("senha_correta"));

            var user = new User(
                "Matheus",
                "matheusf",
                "matheus@email.com",
                senhaHash);

            userRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(user);

            var useCase = new UpdateProfileUseCase(userRepositoryMock.Object);

            var dto = new UpdateProfileDto
            {
                Nome = "Novo Nome",
                SenhaAtual = "senha_errada",
                NovaSenha = "654321"
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(1, dto));

            // Assert
            Assert.Equal("Senha atual inválida.", exception.Message);
        }

        [Fact]
        public async Task Should_Update_Profile_When_Data_Is_Valid()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();

            var senhaHash = new SenhaHash(BCrypt.Net.BCrypt.HashPassword("123456"));

            var user = new User(
                "Matheus",
                "matheusf",
                "matheus@email.com",
                senhaHash);

            userRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(user);

            var useCase = new UpdateProfileUseCase(userRepositoryMock.Object);

            var dto = new UpdateProfileDto
            {
                Nome = "Matheus Atualizado",
                SenhaAtual = "123456",
                NovaSenha = "654321"
            };

            // Act
            await useCase.ExecuteAsync(1, dto);

            // Assert
            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Once);
        }
    }
}