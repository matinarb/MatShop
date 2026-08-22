using MatShop.Application.DTO.FileManager;

namespace MatShop.Application.Services.FileManager;

public class FileManager : IFileManager
{
    public async Task<string> SaveFile(FileDto file, string savePath)
    {
        if (file == null)
            return string.Empty;

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var folderPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            savePath.Replace("/", "\\"));

        var fullPath = Path.Combine(folderPath, fileName);

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.Stream.CopyToAsync(stream);

        return fileName;
    }

    public Task<bool> DeleteFile(string fileName, string savePath)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return Task.FromResult(false);

        try
        {
            var fullPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                savePath.Replace("/", "\\"),
                fileName);

            if (!File.Exists(fullPath))
                return Task.FromResult(false);

            File.Delete(fullPath);
            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }
}
