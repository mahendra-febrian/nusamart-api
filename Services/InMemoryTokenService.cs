using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace NusaMartApi.Services;

public class InMemoryTokenService : ITokenService
{
    private readonly ConcurrentDictionary<string, TokenSession> _sessions = new();

    public (string Token, DateTime ExpiresAt) CreateToken(
        int userId, string fullName, string email, string roleName, int? branchId)
    {
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        var expiresAt = DateTime.UtcNow.AddHours(8);

        _sessions[token] = new TokenSession(userId, fullName, email, roleName, branchId, expiresAt);
        return (token, expiresAt);
    }

    public TokenSession? ValidateToken(string token)
    {
        if (!_sessions.TryGetValue(token, out var session))
            return null;

        if (DateTime.UtcNow >= session.ExpiresAt)
        {
            _sessions.TryRemove(token, out _);
            return null;
        }

        return session;
    }

    public void RevokeToken(string token) => _sessions.TryRemove(token, out _);
}