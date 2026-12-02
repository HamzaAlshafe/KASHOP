using KASHOP.BLL.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public class FileService : IFileService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".png", ".webp" };
        private const long MaxFileSize = 2 * 1024 * 1024; //2MB
        private static readonly string ImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
        public async Task<Result<string?>> UploadAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0 || file.Length > MaxFileSize) return Result<string?>.Validation(["Image must be between 1 byte and 2 MB"]);
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!AllowedExtensions.Contains(extension)) return Result<string?>.Validation(["Only .jpg, .png and .webp images are allowed"]);

            var fileName = Guid.NewGuid().ToString() + extension; //grerwer123123.jpg
            Directory.CreateDirectory(ImagePath);
            var filePath = Path.Combine(ImagePath, fileName);

            await using var stream = File.Create(filePath);
            await file.CopyToAsync(stream, cancellationToken);

            return Result<string?>.Success(fileName);
        }
        public void Delete(string filename)
        {
            var SafeName = Path.GetFileName(filename);
            if (string.IsNullOrEmpty(SafeName)) return;

            var filepath = Path.Combine(ImagePath, filename);
            if (File.Exists(filepath))
                File.Delete(filepath);
        }


    }
}
