namespace AIchatToPdf;

public interface IPdfService
{
    Task<byte[]> GeneratePdfAsync(string url, CancellationToken ct);
}