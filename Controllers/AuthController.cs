using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NusaMartApi.Data;
using NusaMartApi.DTOs;
using NusaMartApi.Models;
using NusaMartApi.Services;

namespace NusaMartApi.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly NusaMartDbContext _db;
    private readonly ITokenService _tokenService;

    public AuthController(NusaMartDbContext db, ITokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Unauthorized(new { message = "Unauthorized" });

        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user is null || !user.IsActive || string.IsNullOrEmpty(user.PasswordHash))
            return Unauthorized(new { message = "Unauthorized" });

        var incomingHash = ComputeSha256(request.Password);
        if (!string.Equals(user.PasswordHash, incomingHash, StringComparison.OrdinalIgnoreCase))
            return Unauthorized(new { message = "Unauthorized" });

        Branch? branch = null;
        if (request.BranchId.HasValue)
        {
            branch = await _db.Branches.FindAsync(request.BranchId.Value);
            if (branch is null)
                return BadRequest(new { message = "Invalid branch_id" });
        }
        else
        {
            branch = await _db.Sales
                .Where(s => s.UserId == user.Id)
                .OrderByDescending(s => s.Id)
                .Select(s => s.Branch)
                .FirstOrDefaultAsync()
                ?? await _db.Branches.OrderBy(b => b.Id).FirstOrDefaultAsync();
        }

        var (token, _) = _tokenService.CreateToken(
            user.Id, user.FullName, user.Email, user.Role.Name, branch?.Id);

        var branchDto = branch is null
            ? null
            : new BranchDto(branch.Id, branch.Code, branch.Name, branch.City);

        return Ok(new LoginResponse(
            token,
            new LoginUserDto(user.Id, user.FullName, user.Role.Name, branchDto)
        ));
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var token = User.FindFirstValue("token");
        if (!string.IsNullOrEmpty(token))
            _tokenService.RevokeToken(token);

        return Ok(new { message = "Logged out" });
    }

    private static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}