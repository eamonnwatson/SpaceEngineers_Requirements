namespace SpaceEngineersRequirements.Interactive;

internal static class FileNameHelper
{
    /// <summary>Replaces characters invalid in file names with <c>_</c>; blank names become "Unnamed".</summary>
    public static string Clean(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            name = "Unnamed";

        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(name.Trim().Select(c => invalid.Contains(c) ? '_' : c));
    }
}
