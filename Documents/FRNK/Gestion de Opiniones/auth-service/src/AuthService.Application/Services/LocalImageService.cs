using AuthService.Application.Interfaces;

namespace AuthService.Application.Services;

public class LocalImageService : IImageService
{
    private const string DefaultAvatarFileName = "default-avatar.png";

    public Task<bool> DeleteImageAsync(string publicId)
    {
        // En una implementación local, podrías eliminar el archivo del sistema de archivos
        // Por ahora, simplemente retornamos true para mantener la compatibilidad
        return Task.FromResult(true);
    }

    public string GetDefaultAvatarUrl()
    {
        return DefaultAvatarFileName;
    }

    public string GetFullImageUrl(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath))
        {
            return DefaultAvatarFileName;
        }

        // Si ya es una URL completa, la devolvemos tal cual
        if (imagePath.StartsWith("http://") || imagePath.StartsWith("https://"))
        {
            return imagePath;
        }

        // Devolver el path relativo o nombre del archivo
        return imagePath;
    }

    public Task<string> UploadImageAsync(IFileData imageFile, string fileName)
    {
        // En una implementación local, simplemente guardamos el nombre del archivo
        // En producción, aquí guardarías el archivo en el sistema de archivos o blob storage
        return Task.FromResult(fileName);
    }
}
