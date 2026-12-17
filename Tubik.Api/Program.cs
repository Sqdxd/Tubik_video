using Tubik.Api.Endpoints;
using Tubik.Api.Storage;

var builder = WebApplication.CreateBuilder(args);
Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "wwwroot"));

builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(
        "http://localhost:5173",
        "http://127.0.0.1:5173",
        "http://localhost:4173",
        "http://127.0.0.1:4173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();
var dataStore = new JsonDataStore(app.Environment);

app.UseCors();
app.UseStaticFiles();

app.MapAccountEndpoints(dataStore);
app.MapVideoEndpoints(dataStore);

app.Run();
