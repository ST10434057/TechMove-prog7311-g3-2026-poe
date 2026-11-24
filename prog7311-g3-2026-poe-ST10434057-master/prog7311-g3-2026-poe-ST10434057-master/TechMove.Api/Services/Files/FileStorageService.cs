namespace TechMove.Api.Services.Files;

public class FileStorageService : IFileStorageService
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;
    private readonly IWebHostEnvironment _environment;

    public FileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<(string storedName, string originalName)> SaveAgreementAsync(IFormFile file)
    {
        ValidatePdf(file);

        var folder = Path.Combine(_environment.ContentRootPath, "Storage", "Agreements");
        Directory.CreateDirectory(folder);

        var storedName = $"{Guid.NewGuid():N}.pdf";
        var destination = Path.Combine(folder, storedName);

        await using var stream = new FileStream(destination, FileMode.CreateNew);
        await file.CopyToAsync(stream);

        return (storedName, Path.GetFileName(file.FileName));
    }

    public async Task<(byte[] content, string contentType, string originalName)?> GetAgreementAsync(
        string storedName,
        string originalName)
    {
        var safeStoredName = Path.GetFileName(storedName);
        var path = Path.Combine(_environment.ContentRootPath, "Storage", "Agreements", safeStoredName);

        if (!File.Exists(path))
            return null;

        return (await File.ReadAllBytesAsync(path), "application/pdf", originalName);
    }

    private static void ValidatePdf(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new InvalidOperationException("Please upload a PDF agreement.");

        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException("The PDF agreement must be 10 MB or less.");

        if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase)
            || !string.Equals(file.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only valid PDF agreements are allowed.");
        }
    }
}
