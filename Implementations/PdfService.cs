using Microsoft.Playwright;

namespace AIchatToPdf;

public class PdfService : IPdfService, IAsyncDisposable
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    private async Task EnsureBrowserAsync()
    {
        System.Console.WriteLine("1");
        _playwright ??= await Playwright.CreateAsync();
        System.Console.WriteLine("2");
        _browser ??= await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
        System.Console.WriteLine("3");
    }

    public async Task<byte[]> GeneratePdfAsync(string url, CancellationToken ct)
    {
        await EnsureBrowserAsync();
        System.Console.WriteLine("4");

        await using var context = await _browser!.NewContextAsync();
        var page = await context.NewPageAsync();
        System.Console.WriteLine("5");

        var response = await page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 30000
        });
      System.Console.WriteLine("6");

// ==================== NEW: DEBUG - see what we actually got back before waiting on "main" ====================
// await page.ScreenshotAsync(new PageScreenshotOptions
// {
//     Path = "debug_after_goto.png",
//     FullPage = true
// });
// var htmlSnapshot = await page.ContentAsync();
// System.IO.File.WriteAllText("debug_after_goto.html", htmlSnapshot);
// System.Console.WriteLine("6.5 - saved debug screenshot + html, current URL: " + page.Url);
// ===================================================================================================================

// ==================== CHANGED: wrapped in try/catch + shortened timeout while debugging ====================
try
{
    await page.Locator("main").WaitForAsync(new LocatorWaitForOptions
    {
        State = WaitForSelectorState.Visible,
        Timeout = 15000 // shortened from 50000 so you're not waiting 50s every failed run
    });
    System.Console.WriteLine("7 - main locator found and visible");
}
catch (TimeoutException ex)
{
    System.Console.WriteLine("7 FAILED - 'main' locator never became visible: " + ex.Message);
    // Don't rethrow yet - go inspect debug_after_goto.png / .html first
    throw; // remove this line temporarily if you want to keep going and see the rest anyway
}
// ================================================================================================================

if (response is null || !response.Ok)
    throw new InvalidOperationException($"Failed to load page : {response?.Status}");

await ScrollThroughEntirePageAsync(page);
System.Console.WriteLine("7.5 - finished scrolling through content");

await page.EvaluateAsync(@"
    () => {
        const all = document.querySelectorAll('*');
        for (const el of all) {
            const style = getComputedStyle(el);
            if ((style.overflowY === 'auto' || style.overflowY === 'scroll') && el.scrollHeight > el.clientHeight) {
                el.style.overflow = 'visible';
                el.style.height = 'auto';
                el.style.maxHeight = 'none';
            }
        }
        document.body.style.overflow = 'visible';
        document.body.style.height = 'auto';
        document.documentElement.style.overflow = 'visible';
        document.documentElement.style.height = 'auto';
    }
");
System.Console.WriteLine("7.7 - neutralized overflow/height constraints");

await page.ScreenshotAsync(new PageScreenshotOptions
{
    Path = "debug_fullpage.png",
    FullPage = true
});
System.Console.WriteLine("8 - debug screenshot saved");

await page.WaitForTimeoutAsync(1000);
System.Console.WriteLine("9");

var pdfBytes = await page.PdfAsync(new PagePdfOptions
{
    Format = "A4",
    PrintBackground = true
});
System.Console.WriteLine("10");

return pdfBytes;
    }

    // ==================== CHANGED METHOD ====================
    // Finds the actual scrollable container (largest scrollHeight - clientHeight delta)
    // instead of blindly scrolling window, then scrolls IT step by step.
    private async Task ScrollThroughEntirePageAsync(IPage page)
    {
        await page.EvaluateAsync(@"
            async () => {
                function findScrollContainer() {
                    const candidates = Array.from(document.querySelectorAll('*'));
                    let best = document.scrollingElement || document.body;
                    let bestDelta = best.scrollHeight - best.clientHeight;

                    for (const el of candidates) {
                        const style = getComputedStyle(el);
                        const canScroll = style.overflowY === 'auto' || style.overflowY === 'scroll';
                        const delta = el.scrollHeight - el.clientHeight;
                        if (canScroll && delta > bestDelta) {
                            best = el;
                            bestDelta = delta;
                        }
                    }
                    return best;
                }

                const container = findScrollContainer();
                const step = container.clientHeight || window.innerHeight;
                let lastHeight = -1;
                let sameHeightCount = 0;

                while (sameHeightCount < 2) {
                    container.scrollBy(0, step);
                    window.scrollBy(0, step); // in case window ALSO scrolls
                    await new Promise(r => setTimeout(r, 300));

                    const currentHeight = container.scrollHeight;
                    if (currentHeight === lastHeight) {
                        sameHeightCount++;
                    } else {
                        sameHeightCount = 0;
                    }
                    lastHeight = currentHeight;
                }

                container.scrollTo(0, 0);
                window.scrollTo(0, 0);
                await new Promise(r => setTimeout(r, 500));
            }
        ");
    }
    // ============================================================

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null) await _browser.DisposeAsync();
        _playwright?.Dispose();
    }
}