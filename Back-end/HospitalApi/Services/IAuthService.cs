using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IAuthService
{
    /// <summary>
    /// Validates credentials against BCrypt hash in DB and returns a JWT token.
    /// Returns null if username not found or password doesn't match.
    /// </summary>
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
}
