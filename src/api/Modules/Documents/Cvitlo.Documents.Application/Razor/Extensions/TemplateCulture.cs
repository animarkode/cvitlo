using System.Globalization;

namespace Cvitlo.Documents.Application.Razor.Extensions;

public static class TemplateCulture
{
    private static readonly CultureInfo Fallback = CultureInfo.GetCultureInfo("en-us");

    // Looked up instead of calling GetCultureInfo directly, which throws for unknown names (#153).
    private static readonly Dictionary<string, CultureInfo> Known = CultureInfo
        .GetCultures(CultureTypes.AllCultures)
        .Where(c => c.Name.Length > 0)
        .ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);

    public static CultureInfo Resolve(string? localization)
    {
        if (string.IsNullOrWhiteSpace(localization))
        {
            return Fallback;
        }

        return Known.GetValueOrDefault(localization.Trim(), Fallback);
    }
}
