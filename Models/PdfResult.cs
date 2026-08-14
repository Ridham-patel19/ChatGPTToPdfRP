namespace AIchatToPdf;

public class PdfResult
{
public bool Success { get; set; }
    public byte[]? PdfBytes { get; set; }
    public string? FileName { get; set; }
    public string? ErrorMessage { get; set; }
    public PdfErrorType? ErrorType { get; set; }

    public static PdfResult Ok(byte[] pdfBytes, string fileName) => new()
    {
        Success = true,
        PdfBytes = pdfBytes,
        FileName = fileName
    };

    public static PdfResult Fail(string message, PdfErrorType errorType) => new()
    {
        Success = false,
        ErrorMessage = message,
        ErrorType = errorType
    };
}

public enum PdfErrorType
{
    InvalidUrl,
    BlockedByValidator,
    Timeout,
    NavigationFailed,
    RenderingFailed,
    Unknown
}
