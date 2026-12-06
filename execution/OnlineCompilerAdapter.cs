using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Execution;

/// <summary>
/// OnlineCompiler.io adapter — same contract as Judge0 adapter.
/// Proxies execution requests to https://api.onlinecompiler.io
/// 
/// Configuration (in backend, not here):
/// - Execution:Mode=onlinecompiler
/// - Execution:OnlineCompilerApiKey=your_key
/// 
/// This adapter is optional — backend can call OnlineCompiler directly.
/// Provided here for consistency with Judge0 adapter pattern.
/// </summary>
public static class OnlineCompilerAdapter
{
    public static async Task<RunResult> ExecuteAsync(
        string language,
        string sourceCode,
        string stdin,
        HttpClient httpClient)
    {
        // Map language to OnlineCompiler language ID
        var languageId = language.ToLowerInvariant() switch
        {
            "csharp" or "cs" or "c#" => 1,  // C#
            "python" or "py" => 71,         // Python
            "javascript" or "js" => 63,     // JavaScript
            "java" => 62,                   // Java
            _ => throw new InvalidOperationException($"Unsupported language: {language}")
        };

        var request = new OnlineCompilerRequest
        {
            Language = languageId,
            Source = sourceCode,
            Input = stdin ?? ""
        };

        var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var res = await httpClient.PostAsync("https://api.onlinecompiler.io/api/v1/execute", content);

        if (!res.IsSuccessStatusCode)
        {
            var errContent = await res.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"OnlineCompiler returned {(int)res.StatusCode}: {errContent}");
        }

        var response = await res.Content.ReadFromJsonAsync<OnlineCompilerResponse>(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        });

        if (response is null)
            throw new InvalidOperationException("Empty response from OnlineCompiler");

        // Map to our standard RunResult format
        return new RunResult(
            Stdout: response.Output ?? "",
            Stderr: response.Error ?? "",
            ExitCode: string.IsNullOrEmpty(response.Error) ? 0 : 1,
            TimeMs: 0,  // OnlineCompiler doesn't expose execution time
            MemKb: 0,   // OnlineCompiler doesn't expose memory usage
            Status: string.IsNullOrEmpty(response.Error) ? "accepted" : "error"
        );
    }
}

// ── OnlineCompiler.io request / response shapes ───────────────────────────────

class OnlineCompilerRequest
{
    [JsonPropertyName("language_id")]
    public int Language { get; set; }

    [JsonPropertyName("source_code")]
    public string Source { get; set; } = "";

    [JsonPropertyName("stdin")]
    public string Input { get; set; } = "";
}

class OnlineCompilerResponse
{
    [JsonPropertyName("output")]
    public string? Output { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}

// ── Standard contract (shared with Judge0 adapter) ────────────────────────────

record RunResult(
    string Stdout,
    string Stderr,
    int ExitCode,
    int TimeMs,
    int MemKb,
    string Status
);
