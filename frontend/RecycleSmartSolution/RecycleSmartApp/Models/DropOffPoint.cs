using System.Text.Json.Serialization;

namespace RecycleSmartApp.Models;

public record DropOffPoint(
    [property: JsonPropertyName("waste_type")] string Category,
    [property: JsonPropertyName("disposal_instructions")] string Instruction,
    [property: JsonPropertyName("pickup_schedule")] string Schedule,
    [property: JsonPropertyName("location_name")] string Name,
    [property: JsonPropertyName("address")] string Address,
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("distance")] double Distance
    );