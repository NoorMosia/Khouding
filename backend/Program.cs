using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using Backend.Auth;
using Backend.ChapterTests;
using Backend.Content;
using Backend.Data;
using Backend.Drafts;
using Backend.Email;
using Backend.Execution;
using Backend.Progress;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Resend;

var builder = WebApplication.CreateBuilder(args);

// ── JSON: camelCase, ignore nulls ──────────────────────────────────────────────
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    o.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddOpenApi();

// CORS: allow the Vite dev server in local dev
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDev", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// ── Database + Identity ────────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException(
        "Missing 'ConnectionStrings:Postgres'. Set it via .NET User Secrets (local) or an environment variable (prod).");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Relaxed for dev; tighten in prod via config if needed
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Cookie auth: SPA-friendly — return 401/403 JSON rather than redirecting to a login page
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
    options.Events.OnRedirectToLogin = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

// ── OAuth providers (only registered when secrets are present) ────────────────
var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme          = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme    = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
});

var googleClientId     = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId     = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.CallbackPath = "/api/auth/callback/google";
        options.Events.OnTicketReceived = async ctx =>
        {
            await OAuthCallbackHandler.HandleAsync(ctx);
        };
    });
}

var githubClientId     = builder.Configuration["Authentication:GitHub:ClientId"];
var githubClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"];
if (!string.IsNullOrEmpty(githubClientId) && !string.IsNullOrEmpty(githubClientSecret))
{
    authBuilder.AddGitHub(options =>
    {
        options.ClientId     = githubClientId;
        options.ClientSecret = githubClientSecret;
        options.CallbackPath = "/api/auth/callback/github";
        options.Scope.Add("user:email");
        options.Events.OnTicketReceived = async ctx =>
        {
            await OAuthCallbackHandler.HandleAsync(ctx);
        };
    });
}

builder.Services.AddAuthorization();

// ── Email (Resend) ─────────────────────────────────────────────────────────────
builder.Services.AddOptions();
builder.Services.AddHttpClient<ResendClient>();
builder.Services.Configure<ResendClientOptions>(o =>
{
    o.ApiToken = builder.Configuration["Resend:ApiKey"]
        ?? throw new InvalidOperationException(
            "Missing 'Resend:ApiKey'. Set it via .NET User Secrets (local) or an environment variable (prod).");
});
builder.Services.AddTransient<IResend, ResendClient>();
builder.Services.AddTransient<EmailService>();

// ── Content ingester — singleton, runs at startup ──────────────────────────────
builder.Services.AddSingleton<ContentIngester>();

// ── Execution adapter client + grading service ────────────────────────────────
var executionBaseUrl = builder.Configuration["ExecutionService:BaseUrl"]
    ?? "http://localhost:5051";

builder.Services.AddScoped<ExecutionClient>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var httpFactory = provider.GetRequiredService<IHttpClientFactory>();
    var http = httpFactory.CreateClient();
    http.BaseAddress = new Uri(executionBaseUrl);
    http.Timeout = TimeSpan.FromSeconds(30);
    return new ExecutionClient(http, config);
});
builder.Services.AddScoped<GradingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors("LocalDev");
}

// ── Static files + SPA routing ─────────────────────────────────────────────────
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Cache assets (CSS, JS) with long expiry
        if (ctx.File.Name.EndsWith(".css") || ctx.File.Name.EndsWith(".js"))
        {
            ctx.Context.Response.Headers["Cache-Control"] = "public, max-age=31536000, immutable";
        }
    }
});

// SPA fallback: unmapped routes serve index.html so React Router handles them
// MOVED TO END - must be after all API routes are mapped

app.UseAuthentication();
app.UseAuthorization();

// ── Run EF Core migrations on startup ─────────────────────────────────────────
// Migrations are applied manually via: dotnet ef database update
// Do not auto-migrate here — it requires an advisory lock that the Neon pooler
// does not support, and auto-migrating in prod is risky anyway.

// ── Run the content ingester at startup ───────────────────────────────────────
var ingester = app.Services.GetRequiredService<ContentIngester>();
ingester.IngestAll();

// ── Ensure UserProfiles table exists (idempotent, safe to remove after first deploy) ──
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "UserProfiles" (
            "Id"          uuid        PRIMARY KEY DEFAULT gen_random_uuid(),
            "UserId"      text        NOT NULL REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE,
            "DisplayName" text        NOT NULL,
            "UpdatedAt"   timestamptz NOT NULL DEFAULT now()
        );
        CREATE UNIQUE INDEX IF NOT EXISTS "IX_UserProfiles_UserId" ON "UserProfiles" ("UserId");
        """);
}

// ── Health check ──────────────────────────────────────────────────────────────
app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "backend" }))
   .WithName("HealthCheck");

// ── Content endpoints ─────────────────────────────────────────────────────────

app.MapGet("/api/courses", (ContentIngester ing) =>
    Results.Ok(ing.AllCourses.Select(c => new
    {
        c.Id,
        c.Title,
        c.Status,
        c.Country,
        ChapterCount = c.Chapters.Count,
        SectionCount = c.Chapters.Sum(ch => ch.Sections.Count),
    })))
   .WithName("ListCourses");

app.MapGet("/api/courses/{courseId}", (string courseId, ContentIngester ing) =>
{
    var course = ing.GetCourse(courseId);
    return course is null ? Results.NotFound() : Results.Ok(course);
})
.WithName("GetCourse");

app.MapGet("/api/courses/{courseId}/sections/{sectionId}", (
    string courseId, string sectionId, ContentIngester ing) =>
{
    var section = ing.GetSection(courseId, sectionId);
    return section is null ? Results.NotFound() : Results.Ok(section);
})
.WithName("GetSection");

app.MapGet("/api/courses/{courseId}/sections/{sectionId}/problems/{problemId}", (
    string courseId, string sectionId, string problemId, ContentIngester ing) =>
{
    var problem = ing.GetProblem(courseId, sectionId, problemId);
    return problem is null ? Results.NotFound() : Results.Ok(problem);
})
.WithName("GetProblem");

// ── Auth endpoints ────────────────────────────────────────────────────────────
app.MapAuthEndpoints();

// ── Progress endpoints ────────────────────────────────────────────────────────
app.MapProgressEndpoints();

// ── Draft endpoints ───────────────────────────────────────────────────────────
app.MapDraftEndpoints();

// ── Chapter test endpoints ─────────────────────────────────────────────────────
app.MapChapterTestEndpoints();

// ── Submission endpoints ───────────────────────────────────────────────────────

var submissions = new ConcurrentDictionary<string, SubmissionRecord>();

app.MapPost("/api/submissions", async (HttpContext ctx, IServiceProvider services) =>
{
    // Read and log the raw body for debugging
    ctx.Request.EnableBuffering();
    using var reader = new System.IO.StreamReader(ctx.Request.Body);
    var body = await reader.ReadToEndAsync();
    ctx.Request.Body.Position = 0;
    
    Console.WriteLine($"[Submission] Raw body: {body}");
    
    // Now deserialize
    SubmissionRequest? req = null;
    try
    {
        var options = new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase };
        req = System.Text.Json.JsonSerializer.Deserialize<SubmissionRequest>(body, options);
        Console.WriteLine($"[Submission] Deserialized: kind={req?.Kind}, files count={req?.Files?.Length}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Submission] Deserialization failed: {ex.Message}");
        return Results.BadRequest(new { error = $"Failed to deserialize request: {ex.Message}" });
    }
    
    if (req == null)
        return Results.BadRequest(new { error = "Request body is empty" });
    
    var ing = services.GetRequiredService<ContentIngester>();
    var grading = services.GetRequiredService<GradingService>();
    var db = services.GetRequiredService<AppDbContext>();
    
    // Resolve the problem from the manifest
    ProblemManifest? problem = null;
    if (req.ProblemId is not null && req.CourseId is not null && req.SectionId is not null)
    {
        var sectionSlug = req.SectionId.Contains('/') ? req.SectionId.Split('/').Last() : req.SectionId;
        var problemSlug = req.ProblemId.Contains('/')  ? req.ProblemId.Split('/').Last()  : req.ProblemId;
        Console.WriteLine($"[Submission] Looking up problem: courseId={req.CourseId}, sectionSlug={sectionSlug}, problemSlug={problemSlug}");
        
        // Try regular section problem first
        problem = ing.GetProblem(req.CourseId, sectionSlug, problemSlug);
        
        // If not found, try chapter test pool (for section IDs like "1.T", "2.T", etc.)
        if (problem == null && sectionSlug.EndsWith(".T"))
        {
            Console.WriteLine($"[Submission] Not found in section, trying chapter test pool");
            problem = ing.GetChapterTestProblem(req.CourseId, sectionSlug, problemSlug);
        }
        
        // If still not found, try exam pool (for exam problems)
        if (problem == null && req.SectionId.Contains("/9.E"))
        {
            Console.WriteLine($"[Submission] Not found in section, trying exam pool");
            var exam = ing.GetExam(req.CourseId);
            if (exam != null)
            {
                var targetId = problemSlug.Contains('/') ? problemSlug : $"{req.CourseId}/9.E/{problemSlug}";
                problem = exam.Pool.FirstOrDefault(p => p.Id == targetId);
            }
        }
        
        Console.WriteLine($"[Submission] Problem lookup result: {(problem == null ? "NOT FOUND" : "FOUND")}");
    }

    if (problem is null)
    {
        Console.WriteLine($"[Submission] ERROR: Problem not found. ProblemId={req.ProblemId}, CourseId={req.CourseId}, SectionId={req.SectionId}");
        return Results.BadRequest(new { error = "Problem not found in manifest." });
    }

    var id     = Guid.NewGuid().ToString("N")[..12];
    var record = new SubmissionRecord(id, req.Kind, "running", req);
    submissions[id] = record;

    var userId = ctx.User.Identity?.IsAuthenticated == true
        ? ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        : null;

    var files = req.Files.Select(f => new Backend.Execution.CodeFile(f.Path, f.Contents)).ToArray();

    // Run asynchronously so the client can poll
    _ = Task.Run(async () =>
    {
        try
        {
            RunVerdict verdict = req.Kind == "run"
                ? await grading.RunAsync(req.Language, files, problem, req.Stdin)
                : await grading.SubmitAsync(req.Language, files, problem);

            var result = new SubmissionResult(
                id,
                verdict.Status,
                verdict.Stdout,
                verdict.Stderr,
                verdict.TestResults?.Select(r => new TestResult(r.Index, r.Passed, r.TimeMs)).ToArray(),
                verdict.FailingCase is null ? null
                    : new FailingCase(verdict.FailingCase.Input, verdict.FailingCase.Expected,
                                      verdict.FailingCase.Actual, verdict.FailingCase.CaseIndex),
                verdict.Summary
            );

            submissions[id] = record with { Status = result.Status, Result = result };

            Console.WriteLine($"[Submission] Result recorded: id={id}, status={result.Status}");

            // Persist to database when user is authenticated
            if (userId is not null && req.CourseId is not null && req.SectionId is not null && req.ProblemId is not null)
            {
                try
                {
                    using var scope = app.Services.CreateScope();
                    var persistDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var code = req.Files.FirstOrDefault()?.Contents ?? string.Empty;
                    persistDb.Submissions.Add(new SubmissionRow
                    {
                        UserId    = userId,
                        ProblemId = req.ProblemId,
                        CourseId  = req.CourseId,
                        SectionId = req.SectionId,
                        Language  = req.Language,
                        Code      = code,
                        Kind      = req.Kind,
                        Status    = result.Status,
                        ResultJson = System.Text.Json.JsonSerializer.Serialize(result),
                    });
                    await persistDb.SaveChangesAsync();
                }
                catch
                {
                    // Persistence failure must never break the submission response
                }
            }
        }
        catch (Exception ex)
        {
            var errResult = new SubmissionResult(id, "error",
                null, ex.Message, null, null, "Execution service error");
            submissions[id] = record with { Status = "error", Result = errResult };
        }
    });

    return Results.Ok(new { id });
})
.WithName("CreateSubmission");

app.MapGet("/api/submissions/{id}", (string id) =>
{
    Console.WriteLine($"[API] GET /api/submissions/{id}");  // DEBUG
    if (!submissions.TryGetValue(id, out var record)) 
    {
        Console.WriteLine($"[API] Not found: {id}");  // DEBUG
        return Results.NotFound();
    }
    
    if (record.Result is not null) 
    {
        Console.WriteLine($"[API] Returning result: status={record.Result.Status}");  // DEBUG
        return Results.Ok(record.Result);
    }
    
    Console.WriteLine($"[API] Returning status only: {record.Status}");  // DEBUG
    return Results.Ok(new { id, status = record.Status });
})
.WithName("GetSubmission");

// ── SPA fallback: must be LAST so API routes take precedence ──────────────────
app.MapFallbackToFile("index.html");

app.Run();

// ── Types ──────────────────────────────────────────────────────────────────────

record SubmissionRequest(
    string Kind,
    string Language,
    Backend.Execution.CodeFile[] Files,
    string? Stdin,
    string? ProblemId,
    string? CourseId,
    string? SectionId);

record SubmissionRecord(
    string Id,
    string Kind,
    string Status,
    SubmissionRequest Request,
    SubmissionResult? Result = null);

record SubmissionResult(
    string Id,
    string Status,
    string? Stdout,
    string? Stderr,
    TestResult[]? TestResults,
    FailingCase? FailingCase,
    string? Summary);

record TestResult(int Index, bool Passed, int TimeMs);

record FailingCase(string Input, string Expected, string Actual, int CaseIndex);
