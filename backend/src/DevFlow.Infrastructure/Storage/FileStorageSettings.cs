namespace DevFlow.Infrastructure.Storage;

/// <summary>
/// Supabase Storage S3-compatible settings. When <see cref="Endpoint"/> is unset,
/// the local-disk implementation is used instead. All values come from environment variables.
/// </summary>
public sealed class FileStorageSettings
{
    public const string SectionName = "Storage";

    /// <summary>Supabase S3 endpoint, e.g. https://&lt;project-ref&gt;.storage.supabase.co/storage/v1/s3. Empty = local disk.</summary>
    public string Endpoint { get; set; } = string.Empty;

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public string Bucket { get; set; } = string.Empty;

    /// <summary>Region from the Supabase Storage S3 configuration.</summary>
    public string Region { get; set; } = "auto";

    /// <summary>Root folder for the local-disk implementation (dev only).</summary>
    public string LocalPath { get; set; } = string.Empty;
}
