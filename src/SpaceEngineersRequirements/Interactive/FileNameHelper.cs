namespace SpaceEngineersRequirements.Interactive;

internal static class FileNameHelper
{
    public static string Clean(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            name = "Unnamed";

        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(name.Trim().Select(c => invalid.Contains(c) ? '_' : c));
    }
}
