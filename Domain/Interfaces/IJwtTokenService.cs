using Domain.Models;

namespace Domain.Interfaces;

public interface IJwtTokenService
{
    Task<(string Token, DateTime ExpiresAt)> GenerateToken(AppUser user);
}