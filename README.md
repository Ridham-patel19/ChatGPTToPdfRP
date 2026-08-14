# AIchatToPdf

## 1. Project Overview

AIchatToPdf is a simple ASP.NET Core Web API that turns a public webpage into a PDF.

A user provides a publicly accessible URL, such as:

- A public ChatGPT conversation link
- A Wikipedia page
- Another publicly accessible webpage

The application opens that URL in a headless Chromium browser, renders the page, and returns a generated PDF file.

The URL must be available without login, cookies, private sessions, or user-specific authorization. Pages protected by CAPTCHA, bot protection, login screens, or other third-party security checks may not work because this application does not bypass those protections.

## 2. How It Works

The current request flow is:

1. The user sends a `GET` request to the API with the target URL in the route.
2. The controller decodes the URL.
3. If the URL does not start with `http://` or `https://`, the controller adds `https://`.
4. The controller checks that the value is a valid absolute URL.
5. The URL validator checks the scheme, host, and resolved IP addresses.
6. If validation passes, the PDF service opens the URL with Playwright Chromium.
7. The service waits for the page DOM to load and then waits for a visible `<main>` element.
8. The service scrolls through the page to help load content.
9. The service adjusts scrollable containers so more content can be printed.
10. Playwright generates an A4 PDF with background graphics enabled.
11. The API returns the PDF as `document.pdf`.

## 3. Features

- Accepts a target URL through an API endpoint.
- Supports `http://` and `https://` URLs.
- Adds `https://` automatically when the user provides a URL without a scheme.
- Validates the URL before rendering.
- Blocks localhost, loopback, and private/internal IP targets.
- Uses Playwright with headless Chromium to render the webpage.
- Generates an A4 PDF with page backgrounds included.
- Returns the generated file as `application/pdf`.
- Provides Swagger UI when running in the Development environment.

## 4. Technology Used

- **.NET 8**: The runtime and framework used to build the application.
- **ASP.NET Core Web API**: Provides the HTTP API controller and routing.
- **Microsoft.Playwright**: Opens webpages in headless Chromium and creates the PDF.
- **Swashbuckle.AspNetCore**: Adds Swagger/OpenAPI support for API testing in development.
- **Microsoft.AspNetCore.OpenApi**: Adds OpenAPI support for ASP.NET Core endpoints.

## 5. URL Validation

URL validation is implemented in `Implementations/URLValidatorService.cs`.

The validator is used by `Controllers/ChatToPdf.cs` before the application tries to render the page.

It checks:

- The URL scheme must be `http` or `https`.
- The host must not be one of these blocked hosts:
  - `localhost`
  - `127.0.0.1`
  - `0.0.0.0`
  - `::1`
- The host must resolve through DNS.
- The resolved IP address must not be loopback.
- IPv4 addresses in these private or local ranges are rejected:
  - `10.0.0.0/8`
  - `172.16.0.0/12`
  - `192.168.0.0/16`
  - `169.254.0.0/16`

URL validation is needed because the application opens a user-provided URL from the server. The checks help prevent requests to local machine addresses and private network addresses.

If validation fails, the API returns a `400 Bad Request` response.

## 6. Project Structure

- `Program.cs`: Configures ASP.NET Core, dependency injection, Swagger, routing, and the default sample endpoint.
- `Controllers/ChatToPdf.cs`: Contains the PDF generation API endpoint.
- `Interfaces/IPdfService.cs`: Defines the PDF generation service contract.
- `Interfaces/IURLValidatore.cs`: Defines the URL validation service contract.
- `Implementations/PdfService.cs`: Uses Playwright Chromium to load the page and generate the PDF.
- `Implementations/URLValidatorService.cs`: Validates the target URL before rendering.
- `Models/ValidationResult.cs`: Represents the result of URL validation.
- `Models/PdfOptions.cs`: Contains PDF option defaults, although the current PDF service uses hardcoded Playwright options.
- `Models/PdfResult.cs`: Defines a PDF result model and error types, although the current controller returns files and status responses directly.
- `AIchatToPdf.csproj`: Defines the .NET target framework and NuGet dependencies.
- `Properties/launchSettings.json`: Defines local development launch profiles and ports.
- `appsettings.json`: Contains general ASP.NET Core configuration.
- `appsettings.Development.json`: Contains development-only ASP.NET Core logging configuration.
- `AIchatToPdf.http`: Contains the default generated sample request for the weather endpoint.

## 7. How to Run the Project

### Prerequisites

- .NET SDK 8.0
- PowerShell
- Internet access to restore NuGet packages and download the Playwright Chromium browser

This project uses .NET SDK version `8.0.404` in `global.json`.

### Setup

Restore the project dependencies:

```powershell
dotnet restore
```

Build the project:

```powershell
dotnet build
```

Install the Playwright Chromium browser:

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

If you are using Windows PowerShell instead of PowerShell 7, use:

```powershell
powershell -ExecutionPolicy Bypass -File bin/Debug/net8.0/playwright.ps1 install chromium
```

### Configuration

No custom application environment variables are required by the current code.

The local development profile sets:

```text
ASPNETCORE_ENVIRONMENT=Development
```

This enables Swagger UI.

### Start the Application

Run the API:

```powershell
dotnet run
```

The launch settings define these local URLs:

- HTTP: `http://localhost:5235`
- HTTPS: `https://localhost:7251`

Swagger UI is available in development at:

```text
http://localhost:5235/swagger
```

### API Endpoint

Use this endpoint:

```text
GET /api/ChatToPdf/{targetUrl}
```

The target URL is passed as part of the route. URL-encoding the full target URL is recommended, especially when it contains `/`, `?`, `&`, or other special characters.

## 8. Example Usage

Example using a Wikipedia page:

```powershell
Invoke-WebRequest `
  -Uri "http://localhost:5235/api/ChatToPdf/https%3A%2F%2Fen.wikipedia.org%2Fwiki%2FPDF" `
  -OutFile "document.pdf"
```

This sends the target URL `https://en.wikipedia.org/wiki/PDF` to the API and saves the returned PDF as `document.pdf`.

You can also test through Swagger UI while the application is running in the Development environment.

## 9. Limitations

- The target page must be publicly accessible.
- Pages that require login, authentication, cookies, or user session data may not work.
- Pages protected by CAPTCHA, bot protection, or similar security systems may not work.
- The application does not bypass access controls or third-party security mechanisms.
- The current PDF service waits for a visible `<main>` element. Pages without a visible `<main>` element may fail with a timeout.
- The page navigation timeout is currently 30 seconds.
- The visible `<main>` wait timeout is currently 15 seconds.
- Query strings in the target URL should be URL-encoded as part of the route value.
- The current implementation saves a debug screenshot named `debug_fullpage.png` during PDF generation.
- The current implementation prints several debug messages to the console.

## 10. Future Improvements

- Accept the target URL in a query string or request body instead of only in the route.
- Make PDF options configurable.
- Avoid requiring a `<main>` element for all pages.
- Remove or make debug file generation optional.
- Improve error messages returned to the user.
