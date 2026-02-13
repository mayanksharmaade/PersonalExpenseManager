using PersonalExpenseManager.Core.Entities;
using PersonalExpenseManager.Shared.DTOs;

namespace PersonalExpenseManager.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO);
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO);
        Task<string> GenerateJwtTokenAsync(User user);
    }
}
