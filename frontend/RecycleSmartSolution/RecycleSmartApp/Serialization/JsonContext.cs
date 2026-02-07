// RecycleSmartApp/Serialization/JsonContext.cs (or whatever your file is named)
using System.Text.Json.Serialization;
using RecycleSmartApp.Models; // Make sure to include your models namespace

namespace RecycleSmartApp.Serialization;

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ClassificationResult))]
[JsonSerializable(typeof(Token))]
[JsonSerializable(typeof(User))]
[JsonSerializable(typeof(Impact))]
[JsonSerializable(typeof(WasteTypeImpact))] // If WasteTypeImpact is also serialized/deserialized directly
[JsonSerializable(typeof(List<ClassificationResult>))]
[JsonSerializable(typeof(List<DropOffPoint>))]
[JsonSerializable(typeof(DropOffPoint))]
// Add all other models that are part of your JSON serialization/deserialization flow
public partial class AppJsonSerializerContext : JsonSerializerContext // <--- Ensure 'partial' keyword is here
{
}