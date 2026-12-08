using Courses.Business.Common;
using Courses.DataAccess.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Courses.Business.Services;

public enum UploadKind
{
    Avatar,
    ChatFile,
    Voice
}

public record StoredFile(string Url, string FileName, long Size, MessageType Type);

public interface IFileStorageService
{
    Task<Result<StoredFile>> SaveAsync(IFormFile? file, UploadKind kind);
    void Delete(string? url);
}

/// <summary>The only place that writes user uploads to disk.</summary>
public class FileStorageService(IWebHostEnvironment environment) : IFileStorageService
{
    private const string Root = "uploads";
    private const long Megabyte = 1024 * 1024;

    // Only these extensions are accepted. HTML, SVG and scripts are left out on purpose.
    private static readonly string[] Images = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private static readonly string[] Documents = [".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".zip", ".mp4"];
    private static readonly string[] Audio = [".webm", ".ogg", ".mp3", ".wav", ".m4a"];

    public async Task<Result<StoredFile>> SaveAsync(IFormFile? file, UploadKind kind)
    {
        if (file is null || file.Length == 0)
            return Result<StoredFile>.Fail("Choose a file first.");

        var (folder, allowed, maxSize) = kind switch
        {
            UploadKind.Avatar => ("avatars", Images, 5 * Megabyte),
            UploadKind.ChatFile => ("chat", (string[])[.. Images, .. Documents], 20 * Megabyte),
            _ => ("voice", Audio, 10 * Megabyte)
        };

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowed.Contains(extension))
            return Result<StoredFile>.Fail($"This file type is not allowed. Allowed: {string.Join(", ", allowed)}");
        if (file.Length > maxSize)
            return Result<StoredFile>.Fail($"The file is larger than {maxSize / Megabyte} MB.");

        var directory = Path.Combine(environment.WebRootPath, Root, folder);
        Directory.CreateDirectory(directory);

        // A random name: the user's file name is never used on disk.
        var storedName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(directory, storedName);

        var isImage = Images.Contains(extension);
        if (isImage && !await HasImageSignatureAsync(file, extension))
            return Result<StoredFile>.Fail("The file is not a valid image.");

        await using (var stream = File.Create(path))
        {
            await file.CopyToAsync(stream);
        }

        var type = kind == UploadKind.Voice ? MessageType.Voice : isImage ? MessageType.Image : MessageType.File;
        var displayName = Path.GetFileName(file.FileName);
        if (displayName.Length > 100) displayName = displayName[^100..];

        return Result<StoredFile>.Ok(new StoredFile($"/{Root}/{folder}/{storedName}", displayName, file.Length, type));
    }

    public void Delete(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        var uploadsRoot = Path.GetFullPath(Path.Combine(environment.WebRootPath, Root));
        var path = Path.GetFullPath(Path.Combine(environment.WebRootPath, url.TrimStart('/')));

        // Never delete anything outside the uploads folder, even if the stored value contains "..".
        if (path.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && File.Exists(path))
            File.Delete(path);
    }

    // The first bytes of a real image identify its format. This rejects, for example, a script renamed to .png.
    private static async Task<bool> HasImageSignatureAsync(IFormFile file, string extension)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
        if (read < header.Length) return false;

        return extension switch
        {
            ".jpg" or ".jpeg" => header.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]),
            ".png" => header.AsSpan().StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]),
            ".gif" => header.AsSpan().StartsWith("GIF8"u8),
            ".webp" => header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
    }
}
