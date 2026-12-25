using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace NusaMartApi.Services;

public record TokenSession(
    int UserId,
    string FullName,
    string Email,
    string RoleName,
    int? BranchId,
    DateTime ExpiresAt);

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(
        int userId, string fullName, string email, string roleName, int? branchId);
    TokenSession? ValidateToken(string token);
    void RevokeToken(string token);
}