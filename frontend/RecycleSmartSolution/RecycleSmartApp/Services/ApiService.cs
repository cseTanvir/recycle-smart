using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using RecycleSmartApp.Models;
using RecycleSmartApp.Serialization;


namespace RecycleSmartApp.Services;

public class ApiService(HttpClient httpClient, IAuthService authService) : IApiService
{
    private const string V = "application/json";
    private readonly HttpClient _httpClient = httpClient;
    private readonly IAuthService _authService = authService;
    // Define a JsonSerializerOptions instance using your source generator context
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        // Set any desired options like indentation or naming policy
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // Matches your JsonPropertyName attributes
        // This is the key part: add your source generator to the resolver chain
        TypeInfoResolverChain = { AppJsonSerializerContext.Default }
    };


    public async Task<Token> LoginAsync(User user)
    {
        var content = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("username", user.Email),
            new KeyValuePair<string, string>("password", user.Password)
        ]);

        var response = await _httpClient.PostAsync("login", content);
        response.EnsureSuccessStatusCode();
        //var token = await response.Content.ReadFromJsonAsync<Token>() ?? throw new Exception("Failed to deserialize token");
        //_authService.SetToken(token);
        var token = await response.Content.ReadFromJsonAsync<Token>(_jsonOptions) ?? throw new Exception("Failed to deserialize token");
        _authService.SetToken(token);
        return token;
    }

    public async Task RegisterAsync(User user)
    {
        var content = JsonContent.Create(user);
        var response = await _httpClient.PostAsync("register", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task RequestPasswordResetAsync(string email)
    {
        // Construct the URL with the email as a query parameter
        var requestUri = $"password-reset-request?email={Uri.EscapeDataString(email)}";

        // Send a POST request without a body, as the email is in the query string
        var response = await _httpClient.PostAsync(requestUri, null); // Pass null for content

        response.EnsureSuccessStatusCode();
        //    var content = new StringContent(
        //    JsonSerializer.Serialize(new { email }),
        //    Encoding.UTF8,
        //    V
        //);
        //    var response = await _httpClient.PostAsync("password-reset-request", content);
        //    response.EnsureSuccessStatusCode();
    }
    public async Task CompletePasswordResetAsync(string token, string newPassword)
    {
        //var resetPayload = new
        //{
        //    token = token,
        //    new_password = newPassword
        //};

        //var content = JsonContent.Create(resetPayload);
        //var response = await _httpClient.PostAsync("password-reset", content);
        //response.EnsureSuccessStatusCode();
        // Construct the URL with token and new_password as query parameters
        var requestUri = $"password-reset?token={Uri.EscapeDataString(token)}&new_password={Uri.EscapeDataString(newPassword)}";

        // Send a POST request without a body, as the data is in the query string
        var response = await _httpClient.PostAsync(requestUri, null); // Pass null for content
        response.EnsureSuccessStatusCode();
    }

    public async Task<ClassificationResult> ClassifyImageAsync(Stream imageStream, string fileName)
    {
        //await AddAuthorizationHeader();
        //var content = new MultipartFormDataContent
        //{
        //    { new StreamContent(imageStream), "image", fileName }
        //};
        await AddAuthorizationHeader();

        // Determine the content type based on the file extension
        string contentType;
        string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();

        switch (fileExtension)
        {
            case ".jpg":
            case ".jpeg":
                contentType = "image/jpeg";
                break;
            case ".png":
                contentType = "image/png";
                break;
            case ".gif":
                contentType = "image/gif";
                break;
            // Add other image types as needed
            default:
                // Fallback or throw an error if an unknown type
                contentType = "application/octet-stream"; // Generic binary type
                break;
        }

        var imageContent = new StreamContent(imageStream);
        // Set the Content-Type header for the image stream
        imageContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        var content = new MultipartFormDataContent
    {
        // Add the StreamContent with the correct name ("file") and filename
        { imageContent, "file", fileName }
    };

        var response = await _httpClient.PostAsync("classify", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ClassificationResult>(_jsonOptions) ?? throw new Exception("Failed to deserialize classification result");
    }

    public async Task<List<ClassificationResult>> GetHistoryAsync()
    {
        await AddAuthorizationHeader();
        var response = await _httpClient.GetAsync("user/history");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<ClassificationResult>>(_jsonOptions) ?? [];
    }
    public async Task<List<DropOffPoint>> GetDropOffPointsAsync()
    {
        try
        {
            await AddAuthorizationHeader();

            var location = await Geolocation.GetLastKnownLocationAsync();

            if (location == null)
            {
                // Try to get a fresh location if last known isn't available
                location = await Geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium,
                    Timeout = TimeSpan.FromSeconds(10)
                });
            }

            if (location == null)
            {
                throw new Exception("Unable to retrieve device location.");
            }

            var url = $"drop-off-points?latitude={location.Latitude}&longitude={location.Longitude}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<DropOffPoint>>(_jsonOptions) ?? [];
        }
        catch (Exception ex)
        {
            // Optional: log or rethrow
            throw new Exception(ex.Message,ex);
        }
    }
    public async Task<Impact> GetImpactAsync()
    {
        await AddAuthorizationHeader();
        var response = await _httpClient.GetAsync("user/impact");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Impact>(_jsonOptions) ?? throw new Exception("Failed to deserialize impact data");
    }

    private async Task AddAuthorizationHeader()
    {
        var token = await _authService.GetTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token?.AccessToken);
    }
}