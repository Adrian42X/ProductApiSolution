using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthService(IUnitOfWork unitOfWork, IJwtTokenService jwtTokenService)
        {
            _unitOfWork = unitOfWork;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<LoginResponseDto> LoginAsync(string username, string password)
        {
            if (username != "admin" || password != "admin")
                throw new UnauthorizedAccessException("Invalid credentials.");

            return await GenerateTokenPairAsync("1", username, "Admin");
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var stored = _unitOfWork.RefreshTokens.GetByToken(refreshToken)
                ?? throw new NotFoundException(nameof(RefreshToken), refreshToken);

            if (!stored.IsActive)
                throw new UnauthorizedAccessException("Refresh token is no longer valid.");

            stored.IsRevoked = true;
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();
            stored.ReplacedByToken = newRefreshToken;
            _unitOfWork.RefreshTokens.Update(stored);

            var newEntry = new RefreshToken
            {
                Token = newRefreshToken,
                UserId = stored.UserId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = _jwtTokenService.GetRefreshTokenExpiry()
            };

            _unitOfWork.RefreshTokens.Add(newEntry);
            await _unitOfWork.SaveChangesAsync();

            return new LoginResponseDto
            {
                AccessToken = _jwtTokenService.GenerateAccessToken(stored.UserId, "admin", "Admin"),
                RefreshToken = newRefreshToken,
                ExpiresAt = newEntry.ExpiresAt
            };
        }

        public async Task RevokeTokenAsync(string refreshToken)
        {
            var stored = _unitOfWork.RefreshTokens.GetByToken(refreshToken)
                ?? throw new NotFoundException(nameof(RefreshToken), refreshToken);

            stored.IsRevoked = true;
            _unitOfWork.RefreshTokens.Update(stored);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task<LoginResponseDto> GenerateTokenPairAsync(string userId, string username, string role)
        {
            var refreshToken = _jwtTokenService.GenerateRefreshToken();
            var expiry = _jwtTokenService.GetRefreshTokenExpiry();

            _unitOfWork.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiry
            });

            await _unitOfWork.SaveChangesAsync();

            return new LoginResponseDto
            {
                AccessToken = _jwtTokenService.GenerateAccessToken(userId, username, role),
                RefreshToken = refreshToken,
                ExpiresAt = expiry
            };
        }
    }
}