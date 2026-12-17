using System.Text.Json;
using Microsoft.Extensions.FileProviders;
using Tubik.Api.Models;

namespace Tubik.Api.Storage;

public class JsonDataStore
{
    private readonly string _databaseFile;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public Database Data { get; }
    public string UploadsFolder { get; }

    public JsonDataStore(IWebHostEnvironment environment)
    {
        var dataFolder = Path.Combine(environment.ContentRootPath, "data");
        Directory.CreateDirectory(dataFolder);

        var webRoot = environment.WebRootPath
            ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        Directory.CreateDirectory(webRoot);
        environment.WebRootPath = webRoot;
        environment.WebRootFileProvider = new PhysicalFileProvider(webRoot);

        UploadsFolder = Path.Combine(webRoot, "videos");
        Directory.CreateDirectory(UploadsFolder);

        _databaseFile = Path.Combine(dataFolder, "tubik.json");
        Data = File.Exists(_databaseFile)
            ? JsonSerializer.Deserialize<Database>(File.ReadAllText(_databaseFile)) ?? new Database()
            : new Database();

        AddDefaultAccountsIfNeeded();
        RemoveEmptySampleVideo();
        Save();
    }

    public void Save()
    {
        File.WriteAllText(_databaseFile, JsonSerializer.Serialize(Data, _jsonOptions));
    }

    private void AddDefaultAccountsIfNeeded()
    {
        if (Data.Users.Count != 0) return;

        Data.Users.Add(new User { Login = "user", Password = "user", Role = "user" });
        Data.Users.Add(new User { Login = "admin", Password = "admin", Role = "admin" });
    }

    private void RemoveEmptySampleVideo()
    {
        Data.Videos.RemoveAll(video =>
            video.Title == "Первое видео" && video.Author == "Tubik" && video.FileName.Length == 0);
    }
}
