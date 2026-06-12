using Application.DTOs;
using Application.Interfaces;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace API.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _controller = new AuthController(_authServiceMock.Object);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithTokens()
        {
            var response = new LoginResponseDto
            {
                AccessToken = "access-token",
                RefreshToken = "refresh-token",
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            _authServiceMock
                .Setup(s => s.LoginAsync("admin", "admin"))
                .ReturnsAsync(response);

            var result = await _controller.Login(new LoginRequest("admin", "admin"));

            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<LoginResponseDto>(ok.Value);
            Assert.Equal("access-token", data.AccessToken);
            Assert.Equal("refresh-token", data.RefreshToken);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ThrowsUnauthorizedAccessException()
        {
            _authServiceMock
                .Setup(s => s.LoginAsync("wrong", "wrong"))
                .ThrowsAsync(new UnauthorizedAccessException("Invalid credentials."));

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _controller.Login(new LoginRequest("wrong", "wrong")));
        }

        [Fact]
        public async Task Refresh_ValidToken_ReturnsOkWithNewTokens()
        {
            var response = new LoginResponseDto
            {
                AccessToken = "new-access-token",
                RefreshToken = "new-refresh-token",
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            _authServiceMock
                .Setup(s => s.RefreshTokenAsync("valid-refresh-token"))
                .ReturnsAsync(response);

            var result = await _controller.Refresh(
                new RefreshTokenRequestDto { RefreshToken = "valid-refresh-token" });

            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<LoginResponseDto>(ok.Value);
            Assert.Equal("new-access-token", data.AccessToken);
        }

        [Fact]
        public async Task Refresh_InvalidToken_ThrowsUnauthorizedAccessException()
        {
            _authServiceMock
                .Setup(s => s.RefreshTokenAsync("invalid-token"))
                .ThrowsAsync(new UnauthorizedAccessException("Refresh token is no longer valid."));

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _controller.Refresh(
                    new RefreshTokenRequestDto { RefreshToken = "invalid-token" }));
        }

        [Fact]
        public async Task Revoke_ValidToken_ReturnsNoContent()
        {
            _authServiceMock
                .Setup(s => s.RevokeTokenAsync("valid-refresh-token"))
                .Returns(Task.CompletedTask);

            var result = await _controller.Revoke(
                new RefreshTokenRequestDto { RefreshToken = "valid-refresh-token" });

            Assert.IsType<NoContentResult>(result);
        }
    }
}