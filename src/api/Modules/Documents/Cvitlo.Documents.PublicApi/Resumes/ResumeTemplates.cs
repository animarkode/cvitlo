namespace Cvitlo.Documents.PublicApi.Resumes;

public static class ResumeTemplates
{
    // Persisted and sent over the API, so an id is never renamed once released.
    public const string Modern = "modern";

    public const string Classic = "classic";

    public const string Default = Modern;

    public static IReadOnlyList<string> All { get; } = [Modern, Classic];

    public static bool IsKnown(string? id)
    {
        return id is not null && All.Contains(id, StringComparer.Ordinal);
    }
}
