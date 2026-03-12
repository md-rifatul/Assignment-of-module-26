using QAWebApp.BLL.DTOs;
using QAWebApp.Entities.Models;

namespace QAWebApp.BLL.Services.Interfaces;

public interface IUserService
{
    Task<(bool Success, string Message, ApplicationUser? User)> RegisterAsync(RegisterDto dto);
    Task<(bool Success, string Message, ApplicationUser? User)> LoginAsync(LoginDto dto);
    Task<ApplicationUser?> GetUserByIdAsync(int userId);
    Task<ApplicationUser?> GetUserByUsernameAsync(string username);
}
