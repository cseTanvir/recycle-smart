using System.Text.Json.Serialization;

namespace RecycleSmartApp.Models;

public record Token(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("token_type")] string TokenType);