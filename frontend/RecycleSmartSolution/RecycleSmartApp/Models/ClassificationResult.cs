using System.Text.Json.Serialization;

namespace RecycleSmartApp.Models;

public record ClassificationResult(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("image_name")] string ImageName,
    [property: JsonPropertyName("waste_type")] string Classification,
    //[property: JsonPropertyName("confidence")] double Confidence,
    [property: JsonPropertyName("timestamp")] DateTime Timestamp);