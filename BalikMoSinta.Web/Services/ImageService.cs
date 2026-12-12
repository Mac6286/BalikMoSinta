namespace BalikMoSinta.Web.Services;

/// <summary>
/// Validates, saves, and deletes uploaded item images in wwwroot/uploads.
/// </summary>
public class ImageService(IWebHostEnvironment environment)
{
    public const int MaxImagesPerPost = 5;
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly Dictionary<string, string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = ".jpg",
        [".jpeg"] = ".jpg",
        [".png"] = ".png",
        [".webp"] = ".webp"
    };

    private string UploadsFolder => Path.Combine(environment.WebRootPath, "uploads");

    public async Task<(List<string> SavedPaths, string? ErrorMessage)> SaveImagesAsync(
        IList<IFormFile>? files,
        int existingCount = 0)
    {
        var savedPaths = new List<string>();
        if (files == null || files.Count == 0)
        {
            return (savedPaths, null);
        }

        var nonEmptyFiles = files.Where(f => f != null && f.Length > 0).ToList();
        if (nonEmptyFiles.Count == 0)
        {
            return (savedPaths, null);
        }

        if (existingCount + nonEmptyFiles.Count > MaxImagesPerPost)
        {
            return (savedPaths, $"You can upload at most {MaxImagesPerPost} images per post.");
        }

        Directory.CreateDirectory(UploadsFolder);

        foreach (var file in nonEmptyFiles)
        {
            if (file.Length > MaxFileSizeBytes)
            {
                DeleteFiles(savedPaths);
                return ([], $"'{file.FileName}' exceeds the 5 MB maximum file size.");
            }

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(ext) || !AllowedExtensions.TryGetValue(ext, out var normalizedExt))
            {
                DeleteFiles(savedPaths);
                return ([], $"'{file.FileName}' must be a JPG, PNG, or WEBP image.");
            }

            if (!await HasValidImageSignatureAsync(file, normalizedExt))
            {
                DeleteFiles(savedPaths);
                return ([], $"'{file.FileName}' does not have valid image file content.");
            }

            var fileName = $"{Guid.NewGuid():N}{normalizedExt}";
            var physicalPath = Path.Combine(UploadsFolder, fileName);

            await using var stream = new FileStream(physicalPath, FileMode.Create);
            await file.CopyToAsync(stream);

            savedPaths.Add($"/uploads/{fileName}");
        }

        return (savedPaths, null);
    }

    public void DeleteFiles(IEnumerable<string> relativePaths)
    {
        foreach (var relativePath in relativePaths)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                continue;
            }

            var fileName = Path.GetFileName(relativePath);
            if (string.IsNullOrWhiteSpace(fileName))
            {
                continue;
            }

            var physicalPath = Path.Combine(UploadsFolder, fileName);
            if (File.Exists(physicalPath))
            {
                File.Delete(physicalPath);
            }
        }
    }

    private static async Task<bool> HasValidImageSignatureAsync(IFormFile file, string normalizedExt)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

        return normalizedExt switch
        {
            ".jpg" => bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 &&
                      header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                      header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".webp" => bytesRead >= 12 &&
                       header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                       header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            _ => false
        };
    }
}
