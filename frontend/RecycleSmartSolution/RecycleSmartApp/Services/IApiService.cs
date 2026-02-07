using RecycleSmartApp.Models;

namespace RecycleSmartApp.Services;

public interface IApiService
{
    Task<Token> LoginAsync(User user);
    Task RegisterAsync(User user);
    Task RequestPasswordResetAsync(string email);
    Task CompletePasswordResetAsync(string token, string newPassword);
    Task<ClassificationResult> ClassifyImageAsync(Stream imageStream, string fileName);
    Task<List<ClassificationResult>> GetHistoryAsync();
    Task<List<DropOffPoint>> GetDropOffPointsAsync();
    Task<Impact> GetImpactAsync();
}