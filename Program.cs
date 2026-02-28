var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Json(new {
    service = "runix-dotnet-test",
    runtime = "dotnet",
    status = "ok",
    dotnet_version = Environment.Version.ToString(),
    timestamp = DateTime.UtcNow.ToString("o")
}));

app.MapGet("/health", () => Results.Json(new { healthy = true }));

app.Run();
