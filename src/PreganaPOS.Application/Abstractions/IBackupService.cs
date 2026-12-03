namespace PreganaPOS.Application.Abstractions;

public interface IBackupService
{
    Task<string> UploadAsync(Stream content, string fileName, CancellationToken cancellationToken = default);
}
