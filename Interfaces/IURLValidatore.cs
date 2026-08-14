namespace AIchatToPdf;

public interface IURLValidatore
{
Task<ValidationResult> ValidateAsync(Uri uri);
}
