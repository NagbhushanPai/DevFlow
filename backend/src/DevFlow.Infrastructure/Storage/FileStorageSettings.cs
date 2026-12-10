namespace DevFlow.Infrastructure.Storage;

/// <summary>
/// S3-compatible object storage settings (Cloudflare R2 in production; Supabase Storage or any
/// other S3 provider works by changing env vars only). When <see cref="Endpoint"/> is unset,
/// the local-disk implementation is used instead. All values come from environment variables.
/// </summary>
public sealed class FileStorageSettings
{
    public const string SectionName = "Storage";

    /// <summary>Custom S3 endpoint, e.g. https://&lt;account-id&gt;.r2.cloudflarestorage.com. Empty = local disk.</summary>
    public string Endpoint { get; set; } = string.Empty;

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public string Bucket { get; set; } = string.Empty;

    /// <summary>Region for signing; R2 uses "auto".</summary>
    public string Region { get; set; } = "auto";

    /// <summary>Root folder for the local-disk implementation (dev only).</summary>
    public string LocalPath { get; set; } = string.Empty;
}
