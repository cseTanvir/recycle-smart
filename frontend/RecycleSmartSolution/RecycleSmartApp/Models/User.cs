using System.Text.Json.Serialization;
namespace RecycleSmartApp.Models;

public record User(string Email, string Password, string? Name = null);