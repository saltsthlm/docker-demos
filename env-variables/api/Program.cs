var app = WebApplication.CreateBuilder(args).Build();

// Environment variables are part of the configuration
app.MapGet("/", (IConfiguration config) =>
    $"GREETING = {config["GREETING"] ?? "(not set)"}\n" +
    $"DB_NAME = {config["DB_NAME"] ?? "(not set)"}\n");

app.Run();
