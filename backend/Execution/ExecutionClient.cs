using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Backend.Execution;

/// <summary>
/// Execution client abstraction. Routes to either local executor or OnlineCompiler.io based on configuration.
/// </summary>
public class ExecutionClient
{
    private readonly HttpClient _http;
    private readonly string _mode; // "local" or "onlinecompiler"
    private readonly string? _apiKey;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy        = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition      = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true,
    };

    public ExecutionClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _mode = config["Execution:Mode"] ?? "local";
        _apiKey = config["Execution:OnlineCompilerApiKey"];
    }

    public async Task<RunResult> RunAsync(string language, CodeFile[] files, string stdin)
    {
        return _mode.ToLower() switch
        {
            "onlinecompiler" => await RunOnlineCompilerAsync(language, files, stdin),
            _ => await RunLocalAsync(language, files, stdin)
        };
    }

    private async Task<RunResult> RunLocalAsync(string language, CodeFile[] files, string stdin)
    {
        var request = new RunRequest(language, files, stdin);
        var json    = JsonSerializer.Serialize(request, JsonOpts);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var res = await _http.PostAsync("http://localhost:5051/run", content);

        if (!res.IsSuccessStatusCode)
            throw new ExecutionException($"Execution adapter returned {(int)res.StatusCode}");

        var result = await res.Content.ReadFromJsonAsync<RunResult>(JsonOpts)
            ?? throw new ExecutionException("Empty response from execution adapter");

        return result;
    }

    private async Task<RunResult> RunOnlineCompilerAsync(string language, CodeFile[] files, string stdin)
    {
        // Map C# to OnlineCompiler compiler ID
        var compilerId = language.ToLower() switch
        {
            "csharp" or "cs" => "dotnet-csharp-10",  // .NET C# 10 on OnlineCompiler
            _ => throw new ExecutionException($"Unsupported language: {language}")
        };

        // Combine all files into single source (OnlineCompiler takes one file)
        var source = string.Join("\n\n", files.Select(f => f.Contents));

        var request = new OnlineCompilerRequest
        {
            Compiler = compilerId,
            Code = source,
            Input = stdin
        };

        var json = JsonSerializer.Serialize(request, JsonOpts);
        Console.WriteLine($"[OC] Sending request: {json}");  // DEBUG
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Create a new HttpClient request with the API key header (no Bearer prefix)
        var req = new HttpRequestMessage(HttpMethod.Post, "https://api.onlinecompiler.io/api/run-code-sync/")
        {
            Content = content
        };

        if (!string.IsNullOrEmpty(_apiKey))
        {
            req.Headers.Add("Authorization", _apiKey);  // No "Bearer " prefix!
        }

        HttpResponseMessage res;
        try
        {
            res = await _http.SendAsync(req);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[OC] Connection error: {ex}");  // DEBUG
            throw new ExecutionException($"OnlineCompiler connection failed: {ex.Message}");
        }

        Console.WriteLine($"[OC] Response status: {(int)res.StatusCode}");  // DEBUG

        if (!res.IsSuccessStatusCode)
        {
            var errContent = await res.Content.ReadAsStringAsync();
            Console.WriteLine($"[OC] Error response: {errContent}");  // DEBUG
            
            // Log HTML responses as they indicate wrong endpoint
            if (errContent.StartsWith("<!DOCTYPE"))
            {
                throw new ExecutionException($"OnlineCompiler API error {(int)res.StatusCode}: Endpoint not found. Check API URL.");
            }
            
            throw new ExecutionException($"OnlineCompiler returned {(int)res.StatusCode}: {errContent}");
        }

        var ocResult = await res.Content.ReadFromJsonAsync<OnlineCompilerResponse>(JsonOpts)
            ?? throw new ExecutionException("Empty response from OnlineCompiler");

        Console.WriteLine($"[OC] Result: status={ocResult.Status}, output={ocResult.Output?.Length ?? 0} chars, error={ocResult.Error}");  // DEBUG

        // Map OnlineCompiler response to our RunResult format
        // OnlineCompiler returns time and memory as strings
        var timeMs = int.TryParse(ocResult.Time, out var t) ? (int)(double.Parse(ocResult.Time ?? "0") * 1000) : 0;
        var memKb = int.TryParse(ocResult.Memory, out var m) ? m : 0;

        return new RunResult(
            Stdout: ocResult.Output ?? "",
            Stderr: ocResult.Error ?? "",
            ExitCode: ocResult.ExitCode ?? (string.IsNullOrEmpty(ocResult.Error) ? 0 : 1),
            TimeMs: timeMs,
            MemKb: memKb,
            Status: ocResult.Status ?? (string.IsNullOrEmpty(ocResult.Error) ? "success" : "error")
        );
    }
}

public class ExecutionException(string message) : Exception(message);

// ── Shared contract types (mirror execution/Program.cs) ──────────────────────

public record CodeFile(string Path, string Contents);

public record RunRequest(string Language, CodeFile[] Files, string? Stdin);

public record RunResult(
    string Stdout,
    string Stderr,
    int ExitCode,
    int TimeMs,
    int MemKb,
    string Status
);

// ── OnlineCompiler.io types ───────────────────────────────────────────────────

public class OnlineCompilerRequest
{
    [JsonPropertyName("compiler")]
    public string Compiler { get; set; } = "";

    [JsonPropertyName("code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("input")]
    public string? Input { get; set; }
}

public class OnlineCompilerResponse
{
    [JsonPropertyName("output")]
    public string? Output { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("exit_code")]
    public int? ExitCode { get; set; }

    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("memory")]
    public string? Memory { get; set; }
}
