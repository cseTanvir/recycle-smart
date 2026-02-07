// Impact.cs
using System.Text.Json.Serialization;

namespace RecycleSmartApp.Models;

public record Impact(
    [property: JsonPropertyName("total_weight")] double TotalWeight,
    [property: JsonPropertyName("by_type")] List<WasteTypeImpact> ByType);

public record WasteTypeImpact(
    [property: JsonPropertyName("waste_type")] string WasteType,
    [property: JsonPropertyName("total_weight")] double TotalWeight);