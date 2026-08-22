using System;
using MatShop.Application.DTO.FileManager;

namespace MatShop.Application.Services.FileManager;

public interface IFileManager
{
    Task<string> SaveFile(FileDto file, string savePath);
    Task<bool> DeleteFile(string fileName, string savePath);
}
