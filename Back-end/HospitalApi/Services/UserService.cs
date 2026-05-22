using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo) => _repo = repo;

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        var users = await _repo.GetAllAsync();
        return users.Select(ToDto);
    }

    public async Task<UserResponseDto?> GetByIdAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        return user is null ? null : ToDto(user);
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto)
    {
        // BCrypt-hash the plain-text password before storing
        var user = new User
        {
            Username     = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            FullName     = dto.FullName,
            RoleId       = dto.RoleId
        };
        var created = await _repo.AddAsync(user);
        // Re-fetch so Role navigation property is populated
        var fetched = await _repo.GetByIdAsync(created.UserId);
        return ToDto(fetched!);
    }

    // ── Mapping — password_hash intentionally excluded ─────────────────────
    private static UserResponseDto ToDto(User u) => new()
    {
        UserId   = u.UserId,
        Username = u.Username,
        FullName = u.FullName,
        RoleId   = u.RoleId,
        RoleName = u.Role?.RoleName
    };
}
