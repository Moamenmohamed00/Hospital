namespace HospitalApi.DTOs;

/// <summary>Payload for registering a new user — plain-text password, hashed before storage.</summary>
public class RegisterUserDto
{
    public string Username { get; set; } = null!;
    /// <summary>Plain-text password — will be BCrypt-hashed before persisting.</summary>
    public string Password { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public int RoleId { get; set; }
}

/// <summary>
/// User read response — password_hash is intentionally EXCLUDED.
/// Never expose the hash in any API response.
/// </summary>
public class UserResponseDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
}
