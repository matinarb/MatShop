using System;

namespace MatShop.Application.DTO.FileManager;

public class FileDto
{
    public required Stream Stream { get; set; }
    public required string FileName { get; set; }
    public required string ContentType  { get; set; }
    public long Length { get; set; }
}
