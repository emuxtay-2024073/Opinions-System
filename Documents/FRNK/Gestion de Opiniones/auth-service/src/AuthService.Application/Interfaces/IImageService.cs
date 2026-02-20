namespace AuthService.Application.Interfaces;

public interface IImageService
{
    Task<string> UploadImageAsync(IFileData imageFile, string fileName);
    Task<bool> DeleteImageAsync(string publicId);
    string GetDefaultAvatarUrl();
    string GetFullImageUrl(string imagePath);
}
