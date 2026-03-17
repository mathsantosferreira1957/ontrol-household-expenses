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
    public class LoginUseCaseTests
    {
        [Fact]
        public async Task Should_ThrowException_When_User_Does_Not_Exist()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();
            var tokenServiceMock = new Mock<ITokenService>();

            userRepositoryMock
                .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            var useCase = new LoginUseCase(userRepositoryMock.Object, tokenServiceMock.Object);

            var dto = new LoginDto
            {
                Login = "inexistente@email.com",
                Senha = "123456"
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(dto));

            // Assert
            Assert.Equal("Usuário ou senha inválidos.", exception.Message);
        }

        [Fact]
        public async Task Should_ThrowException_When_Password_Is_Invalid()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();
            var tokenServiceMock = new Mock<ITokenService>();

            var senhaHash = new SenhaHash(BCrypt.Net.BCrypt.HashPassword("senha_correta"));

            var user = new User(
                "Matheus",
                "matheusf",
                "matheus@email.com",
                senhaHash);

            userRepositoryMock
                .Setup(x => x.GetByEmailAsync("matheus@email.com"))
                .ReturnsAsync(user);

            var useCase = new LoginUseCase(userRepositoryMock.Object, tokenServiceMock.Object);

            var dto = new LoginDto
            {
                Login = "matheus@email.com",
                Senha = "senha_errada"
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(dto));

            // Assert
            Assert.Equal("Usuário ou senha inválidos.", exception.Message);
        }

        [Fact]
        public async Task Should_Return_Token_When_Login_Is_Valid()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();
            var tokenServiceMock = new Mock<ITokenService>();

            var senhaHash = new SenhaHash(BCrypt.Net.BCrypt.HashPassword("123456"));

            var user = new User(
                "Matheus",
                "matheusf",
                "matheus@email.com",
                senhaHash);

            userRepositoryMock
                .Setup(x => x.GetByEmailAsync("matheus@email.com"))
                .ReturnsAsync(user);

            tokenServiceMock
                .Setup(x => x.GenerateToken(user))
                .Returns("token_fake");

            var useCase = new LoginUseCase(userRepositoryMock.Object, tokenServiceMock.Object);

            var dto = new LoginDto
            {
                Login = "matheus@email.com",
                Senha = "123456"
            };

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("token_fake", result.Token);
            Assert.Equal("Matheus", result.Nome);
            Assert.Equal("matheusf", result.Username);
            Assert.Equal("matheus@email.com", result.Email);
        }
    }
}