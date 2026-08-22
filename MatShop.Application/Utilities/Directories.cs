using System;

namespace MatShop.Application.Utilities;

public static class Directories
{
    public const string ProductImg = "wwwroot/img/Product";
    public static string GetProductImg(string imageName) { return $"{ProductImg.Replace("wwwroot", "")}/{imageName}"; }
}
