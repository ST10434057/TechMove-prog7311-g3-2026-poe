namespace TechMove.Api.Services.Files;

public interface IFileStorageService
{
    Task<(string storedName, string originalName)> SaveAgreementAsync(IFormFile file);
    Task<(byte[] content, string contentType, string originalName)?> GetAgreementAsync(string storedName, string originalName);
}
