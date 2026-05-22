namespace HospitalApi.DTOs;

/// <summary>Login request — sent to POST /api/auth/login.</summary>
public class LoginRequestDto
{
    public string Username { get; set; } = null!;
    /// <summary>Plain-text password — verified against BCrypt hash in DB.</summary>
    public string Password { get; set; } = null!;
}

/// <summary>Successful login response containing the JWT token.</summary>
public class LoginResponseDto
{
    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public string Username { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string RoleName { get; set; } = null!;
}
