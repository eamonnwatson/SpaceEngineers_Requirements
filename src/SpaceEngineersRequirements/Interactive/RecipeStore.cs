using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpaceEngineersRequirements.Interactive;

/// <summary>Persists recipes by name.</summary>
internal interface IRecipeStore
{
    IReadOnlyList<string> List();
    Task<string> SaveAsync(Recipe recipe, CancellationToken cancellationToken);
    Task<Recipe?> LoadAsync(string name, CancellationToken cancellationToken);
}

/// <summary>Stores recipes as JSON files in a <c>recipes</c> folder under the working directory.</summary>
internal sealed class RecipeStore : IRecipeStore
{
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string folder;

    public RecipeStore() : this(Path.Combine(Directory.GetCurrentDirectory(), "recipes"))
    {
    }

    internal RecipeStore(string folder)
    {
        this.folder = folder;
    }

    public IReadOnlyList<string> List()
    {
        if (!Directory.Exists(folder))
            return [];

        return Directory.GetFiles(folder, "*.json")
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<string> SaveAsync(Recipe recipe, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, FileNameHelper.Clean(recipe.Name) + ".json");
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, recipe, JsonOptions, cancellationToken);
        return path;
    }

    public async Task<Recipe?> LoadAsync(string name, CancellationToken cancellationToken)
    {
        var path = Path.Combine(folder, name + ".json");
        if (!File.Exists(path))
            return null;

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<Recipe>(stream, JsonOptions, cancellationToken);
    }
}
