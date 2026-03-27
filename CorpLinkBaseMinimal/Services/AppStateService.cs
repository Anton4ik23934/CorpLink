using System.Text.Json;
using CorpLinkBaseMinimal.Models;

namespace CorpLinkBaseMinimal.Services;

public class AppStateService
{
    private readonly IWebHostEnvironment _environment;
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public AppStateService(IWebHostEnvironment environment)
    {
        _environment = environment;

        var dataFolder = Path.Combine(_environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataFolder);

        _filePath = Path.Combine(dataFolder, "appstate.json");
    }

    public async Task<AppState> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            var emptyState = new AppState();
            await SaveAsync(emptyState);
            return emptyState;
        }

        try
        {
            await using var stream = File.OpenRead(_filePath);
            var state = await JsonSerializer.DeserializeAsync<AppState>(stream, _jsonOptions);
            return state ?? new AppState();
        }
        catch
        {
            return new AppState();
        }
    }

    public async Task SaveAsync(AppState state)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, state, _jsonOptions);
    }
}
