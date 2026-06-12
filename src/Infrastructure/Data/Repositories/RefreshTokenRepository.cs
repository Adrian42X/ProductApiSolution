using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Data.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly ApplicationDbContext _context;

        public RefreshTokenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public RefreshToken? GetByToken(string token)
            => _context.RefreshTokens.FirstOrDefault(r => r.Token == token);

        public void Add(RefreshToken refreshToken)
            => _context.RefreshTokens.Add(refreshToken);

        public void Update(RefreshToken refreshToken)
            => _context.RefreshTokens.Update(refreshToken);
    }
}
