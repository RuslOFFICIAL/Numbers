using System.Globalization;
using System.Reflection;
using Numbers_Core.Resources;

namespace Numbers_Core;

public static class AppText
{
    public static CultureInfo Culture => Strings.Culture ?? CultureInfo.CurrentUICulture;

    // "\n"/"\t" from the .resx become real characters BEFORE placeholders are filled (fixes bugs 2 and 3).
    public static string T(string template, params (string Key, string Value)[] args)
    {
        string s = template.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
        foreach (var (key, value) in args) s = s.Replace(key, value);
        return s;
    }

    public static bool TrySetLanguage(string? input)
    {
        string? lang = input?.Trim().ToLowerInvariant();
        if (lang is "en" or "es" or "uk")
        {
            Strings.Culture = new CultureInfo(lang);
            return true;
        }
        Strings.Culture = new CultureInfo("en"); // Neutral language is English.
        return false;
    }

    public static string GetVersion(Assembly app)
    {
        string? Meta(string key) => app.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == key)?.Value;

        string version = Meta("AppVersion") ?? "Unknown";
        string suffix = Meta("VersionOnly") switch
        {
            "1" => $"-{Meta("PlatformString") ?? "Unknown"}",
            "0" => "",
            _ => "-Unknown"
        };
        return version + suffix;
    }
}
