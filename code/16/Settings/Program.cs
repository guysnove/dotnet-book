// Reading settings from appsettings.json (and from environment variables)
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string name = app.Configuration["Cafe:Name"] ?? "(no name)";
string opensAt = app.Configuration["Cafe:OpensAt"] ?? "?";
int tables = app.Configuration.GetValue<int>("Cafe:Tables");

app.MapGet("/", () => $"{name} opens at {opensAt} and has {tables} tables.");
app.MapGet("/environment", () => $"Environment: {app.Environment.EnvironmentName}");

app.Run();
