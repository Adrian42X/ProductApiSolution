namespace Application.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(string userId, string username, string role);
        string GenerateRefreshToken();
        DateTime GetRefreshTokenExpiry();
    }
}
