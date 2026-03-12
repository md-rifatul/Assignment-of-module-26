using QAWebApp.Entities.Models;

namespace QAWebApp.BLL.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user);
    int? ValidateToken(string token);
}
