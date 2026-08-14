using AIchatToPdf;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatToPdf : ControllerBase
    {
        private readonly IPdfService _pdfService;
        private readonly IURLValidatore _urlValidator;

        public ChatToPdf(IURLValidatore urlValidator , IPdfService pdfService)
        {
            _urlValidator = urlValidator;
            _pdfService = pdfService;
        }

 [HttpGet("{**targetUrl}")]
 public async Task<IActionResult> GetPdf(string targetUrl , CancellationToken ct)
        {
            if(string.IsNullOrWhiteSpace(targetUrl))
            return BadRequest("No target URL provided");

    var decodedTargetUrl = Uri.UnescapeDataString(targetUrl);

            var reconstructed = decodedTargetUrl.StartsWith("http://") || decodedTargetUrl.StartsWith("https://")
            ? decodedTargetUrl
            :$"https://{decodedTargetUrl}";

            // if(Request.QueryString.HasValue)
            // reconstructed += Request.QueryString.Value;

               if (!Uri.TryCreate(reconstructed, UriKind.Absolute, out var uri))
            return BadRequest("Invalid URL.");

              var validation = await _urlValidator.ValidateAsync(uri);
        if (!validation.IsValid){
            System.Console.WriteLine(validation.Reason);
            return BadRequest("no such host");
        }


       try
        {
            var pdfBytes = await _pdfService.GeneratePdfAsync(uri.ToString(), ct);
            return File(pdfBytes, "application/pdf", "document.pdf");
        }
        catch (TimeoutException )
        {
            return StatusCode(504, "Target page took too long to render." );
        }
        catch (Exception ex)
        {
            return StatusCode(502, $"Failed to render target page: {ex.Message}");
        }


        }

}
}
