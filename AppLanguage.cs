using System.Globalization;
using System.Text.Json;
using Microsoft.UI.Xaml;

namespace WinGetCatalogue;

// Both the portable and packaged app store the preference in per-user app data.
internal static class AppLanguage
{
    private static readonly string Preference = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WinGetCatalogue", "language.txt");
    private static readonly Dictionary<string, string> French = LoadFrench();
    internal static string Current { get; private set; } = ReadPreference();
    internal static CultureInfo Culture => CultureInfo.GetCultureInfo(Current);

    internal static string Text(string english) =>
        Current == "fr-CA" && French.TryGetValue(english, out var translation) ? translation : english;

    internal static string Format(string english, params object?[] arguments) =>
        string.Format(Culture, Text(english), arguments);

    internal static void ApplyResources(ResourceDictionary resources)
    {
        foreach (string english in French.Keys)
            resources["Ui" + string.Concat(english.Where(char.IsAsciiLetterOrDigit))] = Text(english);
    }

    internal static bool Select(string language)
    {
        if (language == Current || language is not ("fr-CA" or "en-US")) return false;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Preference)!);
            File.WriteAllText(Preference, language);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            DiagnosticLog.Write("Could not save the interface language", exception);
        }

        Current = language;
        ApplyResources(Application.Current.Resources);
        return true;
    }

    private static string ReadPreference()
    {
        try
        {
            string? saved = File.Exists(Preference) ? File.ReadAllText(Preference).Trim() : null;
            if (saved is "fr-CA" or "en-US") return saved;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            DiagnosticLog.Write("Could not read the interface language", exception);
        }

        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "fr" ? "fr-CA" : "en-US";
    }

    private static Dictionary<string, string> LoadFrench()
    {
        using var stream = typeof(AppLanguage).Assembly.GetManifestResourceStream("WinGetCatalogue.Data.ui-fr.json")
            ?? throw new InvalidDataException("The French interface resources are missing.");
        return JsonSerializer.Deserialize(stream, CatalogJsonContext.Default.DictionaryStringString)
            ?? throw new InvalidDataException("The French interface resources could not be read.");
    }
}
