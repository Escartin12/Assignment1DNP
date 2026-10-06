using System.Text.Json;

namespace FileRepositories;

public abstract class JsonFileRepository<T> where T : class
{
    private readonly string filePath;
    private readonly JsonSerializerOptions serializerOptions = new() { WriteIndented = true };

    protected JsonFileRepository(string fileName)
    {
        string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDirectory);
        filePath = Path.Combine(dataDirectory, fileName);

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }
    }

    protected async Task<List<T>> LoadAsync()
    {
        string json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<List<T>>(json) ?? [];
    }

    protected async Task SaveAsync(List<T> items)
    {
        string json = JsonSerializer.Serialize(items, serializerOptions);
        await File.WriteAllTextAsync(filePath, json);
    }

    protected List<T> Load()
    {
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<T>>(json) ?? [];
    }
}
