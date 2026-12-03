using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Options;
using PreganaPOS.Application.Abstractions;

namespace PreganaPOS.Infrastructure.Backups;

public sealed class FirebaseStorageBackupService : IBackupService
{
    private readonly FirebaseStorageOptions options;
    private readonly StorageClient storageClient;

    public FirebaseStorageBackupService(IOptions<FirebaseStorageOptions> options)
    {
        this.options = options.Value;
        if (string.IsNullOrWhiteSpace(this.options.BucketName))
        {
            throw new InvalidOperationException("Le bucket Firebase Storage n'est pas configuré.");
        }

        var credential = string.IsNullOrWhiteSpace(this.options.CredentialsPath)
            ? GoogleCredential.GetApplicationDefault()
            : GoogleCredential.FromFile(this.options.CredentialsPath);
        storageClient = StorageClient.Create(credential);
    }

    public async Task<string> UploadAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("Le nom du fichier est obligatoire.", nameof(fileName));
        }

        var objectName = $"{options.Prefix.TrimEnd('/')}/{DateTime.UtcNow:yyyy/MM/dd}/{Path.GetFileName(fileName)}";
        await storageClient.UploadObjectAsync(options.BucketName, objectName, "application/octet-stream", content, cancellationToken: cancellationToken);
        return $"gs://{options.BucketName}/{objectName}";
    }
}
