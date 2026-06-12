using Domain.Entities;

namespace Application.Interfaces
{
    public interface IRefreshTokenRepository
    {
        RefreshToken? GetByToken(string token);
        void Add(RefreshToken refreshToken);
        void Update(RefreshToken refreshToken);
    }
}
