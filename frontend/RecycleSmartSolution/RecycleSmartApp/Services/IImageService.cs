namespace RecycleSmartApp.Services;

public interface IImageService
{
    Task<(Stream Stream, string FileName)?> PickImageAsync();
}