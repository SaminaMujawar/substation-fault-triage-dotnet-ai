using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace SubstationFaultTriage;

public record InspectionLog(int LogId, string SubstationCode, string RawNotes);

public record TriageResult(
    string EquipmentType,
    string RiskSeverity,
    string RecommendedAction,
    bool RequiresManualReview
);

public class FaultTriageService
{
    private readonly HttpClient _httpClient;

    public FaultTriageService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Scrub operator phone numbers/emails before sending notes to external AI API
    public static string ScrubSensitiveData(string rawText)
    {
        var noEmail = Regex.Replace(rawText, @"\S+@\S+\.\S+", "[REDACTED_EMAIL]");
        var noPhone = Regex.Replace(noEmail, @"\+?\d[\d\s\-]{7,}\d", "[REDACTED_PHONE]");
        return noPhone.Trim();
    }

    public async Task<TriageResult> ClassifyLogAsync(InspectionLog log, CancellationToken ct = default)
    {
        var cleanNotes = ScrubSensitiveData(log.RawNotes);

        try
        {
            var payload = new
            {
                model = "gpt-4o-mini",
                response_format = new { type = "json_object" },
                messages = new[]
                {
                    new { role = "system", content = "Classify electrical inspection notes into JSON with fields: EquipmentType, RiskSeverity (Routine|Watchlist|Critical), RecommendedAction." },
                    new { role = "user", content = cleanNotes }
                }
            };

            using var response = await _httpClient.PostAsJsonAsync("v1/chat/completions", payload, ct);
            response.EnsureSuccessStatusCode();

            var parsed = await response.Content.ReadFromJsonAsync<TriageResult>(cancellationToken: ct);
            return parsed ?? FallbackResult("Empty AI response");
        }
        catch (Exception ex)
        {
            // Grid-safe fallback: never drop an inspection log if the AI API times out or fails
            return FallbackResult(ex.Message);
        }
    }

    private static TriageResult FallbackResult(string reason) =>
        new("Unknown", "Watchlist", $"Needs Manual Control-Room Review ({reason})", true);
}
