using System.Net.Http.Json;
using System.Text.Json;

namespace SecureDoorAccessControl.Services;

public record VerificationResult(bool Passed, string Message);

// Sends the document photo to the on-premise document service.
public class DocumentReader(HttpClient http)
{
    public async Task<VerificationResult> VerifyAsync(byte[] imageBytes, string useCase)
    {
        var payload = new
        {
            images = new[] { new { image = Convert.ToBase64String(imageBytes) } },
            options = new { },
        };

        using var response = await http.PostAsJsonAsync("/api/v1/documents/process", payload);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var code = json.RootElement.TryGetProperty("errorCode", out var e) ? e.GetInt32() : -1;
        return new VerificationResult(code == 0, $"{useCase}: errorCode {code}");
    }
}
