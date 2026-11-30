var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/", () => "Hello from a dev container!");

app.Run();
