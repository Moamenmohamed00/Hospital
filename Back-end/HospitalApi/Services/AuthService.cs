using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HospitalApi.DTOs;
using HospitalApi.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HospitalApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository  _userRepo;
    private readonly IConfiguration   _config;

    public AuthService(IUserRepository userRepo, IConfiguration config)
    {
        _userRepo = userRepo;
        _config   = config;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        // 1. Find user by username (includes Role)
        var user = await _userRepo.GetByUsernameAsync(dto.Username);
        if (user is null) return null;

        // 2. Verify plain-text password against BCrypt hash stored in DB
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        // 3. Build JWT claims
        var jwtSection  = _config.GetSection("Jwt");
        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry      = DateTime.UtcNow.AddMinutes(
                              double.Parse(jwtSection["ExpiryMinutes"]!));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,  user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.Role, user.Role?.RoleName ?? ""),
            new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString())
        };

        // 4. Create and serialize the token
        var token = new JwtSecurityToken(
            issuer:             jwtSection["Issuer"],
            audience:           jwtSection["Audience"],
            claims:             claims,
            expires:            expiry,
            signingCredentials: credentials);

        return new LoginResponseDto
        {
            Token    = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiry,
            Username = user.Username,
            FullName = user.FullName,
            RoleName = user.Role?.RoleName ?? ""
        };
    }
}
