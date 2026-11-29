using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from Docker!");

// Visit counter: restart the containers and see if the number survives
app.MapGet("/visits", async (IConfiguration config) =>
{
    try
    {
        await using var connection = new NpgsqlConnection(
            config.GetConnectionString("Default"));
        await connection.OpenAsync();

        await new NpgsqlCommand(
            "CREATE TABLE IF NOT EXISTS visits (id SERIAL PRIMARY KEY)",
            connection).ExecuteNonQueryAsync();
        await new NpgsqlCommand(
            "INSERT INTO visits DEFAULT VALUES",
            connection).ExecuteNonQueryAsync();
        var count = await new NpgsqlCommand(
            "SELECT COUNT(*) FROM visits",
            connection).ExecuteScalarAsync();

        return Results.Text($"Visit number {count}");
    }
    catch (Exception e)
    {
        return Results.Text(
            $"No database available: {e.Message}",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.Run();
