namespace AIchatToPdf;

public class ValidationResult
{
  public bool IsValid { get; set; }
    public string? Reason { get; set; }

    public static ValidationResult Ok() => new()
    {
        IsValid = true
    };

    public static ValidationResult Fail(string reason) => new()
    {
        IsValid = false,
        Reason = reason
    };
}
