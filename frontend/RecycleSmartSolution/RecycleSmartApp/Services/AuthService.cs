using RecycleSmartApp.Models;
using System.Threading.Tasks;
using Microsoft.Maui.Storage; // Add this using directive

namespace RecycleSmartApp.Services;

public class AuthService : IAuthService
{
    private const string AuthTokenKey = "AuthToken"; // Key for SecureStorage
    private const string AuthTokenTypeKey = "AuthTokenType"; // New key for TokenType

    private Token? _token; //

    public bool IsAuthenticated => _token != null; //

    public async Task<Token?> GetTokenAsync() //
    {
        if (_token == null) //
        {
            await LoadTokenFromSecureStorage(); //
        }
        return _token; //
    }

    public async void SetToken(Token token) //
    {
        _token = token; //
        // Save both AccessToken and TokenType to SecureStorage
        await SecureStorage.SetAsync(AuthTokenKey, token.AccessToken); //
        await SecureStorage.SetAsync(AuthTokenTypeKey, token.TokenType); //
    }

    public async void ClearToken() //
    {
        _token = null; //
        // Remove both keys from SecureStorage
        SecureStorage.Remove(AuthTokenKey); //
        SecureStorage.Remove(AuthTokenTypeKey); //
    }

    private async Task LoadTokenFromSecureStorage() //
    {
        try
        {
            var storedAccessToken = await SecureStorage.GetAsync(AuthTokenKey); //
            var storedTokenType = await SecureStorage.GetAsync(AuthTokenTypeKey); //

            if (!string.IsNullOrEmpty(storedAccessToken) && !string.IsNullOrEmpty(storedTokenType)) //
            {
                // Reconstruct the Token object using its positional constructor
                _token = new Token(storedAccessToken, storedTokenType); //
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading token from SecureStorage: {ex.Message}"); //
        }
    }
}