namespace AIchatToPdf;

public class PdfOptions
{
 public string Format { get; set; } = "A4";
    public bool Landscape { get; set; } = false;
    public bool PrintBackground { get; set; } = true;
    public string? MarginTop { get; set; }
    public string? MarginBottom { get; set; }
    public string? MarginLeft { get; set; }
    public string? MarginRight { get; set; }
    public int TimeoutMs { get; set; } = 30000;
}
