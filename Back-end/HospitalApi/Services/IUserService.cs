using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto?> GetByIdAsync(int id);
    Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);
}
