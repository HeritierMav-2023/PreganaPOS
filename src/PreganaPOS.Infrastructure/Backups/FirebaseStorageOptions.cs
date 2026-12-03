namespace PreganaPOS.Infrastructure.Backups;

public sealed class FirebaseStorageOptions
{
    public string BucketName { get; set; } = string.Empty;
    public string? CredentialsPath { get; set; }
    public string Prefix { get; set; } = "backups";
}
