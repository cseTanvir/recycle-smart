using RecycleSmartApp.Models;

namespace RecycleSmartApp.Services;

public interface IAuthService
{
    bool IsAuthenticated { get; }
    Task<Token?> GetTokenAsync();
    void SetToken(Token token);
    void ClearToken();
}
