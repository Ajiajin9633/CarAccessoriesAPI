using CarAccessoriesAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadsController : ControllerBase
{
    private const string BaseUploadDirectory = @"C:\CarAccessories\Uploads";

    public UploadsController()
    {
        // Ensure standard folder structure on C: drive exists
        EnsureFolderExists(Path.Combine(BaseUploadDirectory, "Products"));
        EnsureFolderExists(Path.Combine(BaseUploadDirectory, "UsedCars"));
    }

    private static void EnsureFolderExists(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
    }

    /// <summary>
    /// Uploads an image file via multipart form-data and stores it on C: drive folder-wise.
    /// </summary>
    [HttpPost("image")]
    public async Task<ActionResult<UploadResponseDto>> UploadImage(
        [FromForm] IFormFile file,
        [FromForm] string? folderType)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        var folder = NormalizeFolderType(folderType);
        var targetDir = Path.Combine(BaseUploadDirectory, folder);
        EnsureFolderExists(targetDir);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(ext)) ext = ".jpg";

        var uniqueCode = Guid.NewGuid().ToString("N")[..8];
        var fileName = $"{folder.ToLowerInvariant()}_{DateTime.Now:yyyyMMdd_HHmmss}_{uniqueCode}{ext}";
        var fullDiskPath = Path.Combine(targetDir, fileName);

        using (var stream = new FileStream(fullDiskPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var relativeUrl = $"/uploads/{folder}/{fileName}";

        return Ok(new UploadResponseDto(
            Url: relativeUrl,
            DiskPath: fullDiskPath,
            FileName: fileName,
            SizeBytes: file.Length
        ));
    }

    /// <summary>
    /// Uploads a base64-encoded image (e.g. from the client-side canvas auto-resizer) and stores it on C: drive folder-wise.
    /// </summary>
    [HttpPost("base64")]
    public async Task<ActionResult<UploadResponseDto>> UploadBase64([FromBody] UploadImageBase64Dto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Base64Data))
        {
            return BadRequest("Base64 image data is empty.");
        }

        var folder = NormalizeFolderType(dto.FolderType);
        var targetDir = Path.Combine(BaseUploadDirectory, folder);
        EnsureFolderExists(targetDir);

        // Strip data:image/...;base64, header if present
        var rawData = dto.Base64Data;
        var ext = ".jpg";
        if (rawData.Contains(','))
        {
            var header = rawData[..rawData.IndexOf(',')];
            if (header.Contains("png", StringComparison.OrdinalIgnoreCase)) ext = ".png";
            else if (header.Contains("webp", StringComparison.OrdinalIgnoreCase)) ext = ".webp";
            rawData = rawData[(rawData.IndexOf(',') + 1)..];
        }

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(rawData);
        }
        catch (FormatException)
        {
            return BadRequest("Invalid base64 string.");
        }

        var uniqueCode = Guid.NewGuid().ToString("N")[..8];
        var fileName = $"{folder.ToLowerInvariant()}_{DateTime.Now:yyyyMMdd_HHmmss}_{uniqueCode}{ext}";
        var fullDiskPath = Path.Combine(targetDir, fileName);

        await System.IO.File.WriteAllBytesAsync(fullDiskPath, bytes);

        var relativeUrl = $"/uploads/{folder}/{fileName}";

        return Ok(new UploadResponseDto(
            Url: relativeUrl,
            DiskPath: fullDiskPath,
            FileName: fileName,
            SizeBytes: bytes.Length
        ));
    }

    private static string NormalizeFolderType(string? folderType)
    {
        if (string.Equals(folderType, "UsedCar", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(folderType, "UsedCars", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(folderType, "Used Cars", StringComparison.OrdinalIgnoreCase))
        {
            return "UsedCars";
        }
        return "Products";
    }
}
