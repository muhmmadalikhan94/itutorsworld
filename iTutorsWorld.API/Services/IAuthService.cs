using System.Threading.Tasks;
using iTutorsWorld.API.DTOs;

namespace iTutorsWorld.API.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<UserResponseDto> LoginAsync(LoginDto loginDto);
    }
}