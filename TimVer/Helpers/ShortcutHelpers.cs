// Copyright (c) Tim Kennedy. All Rights Reserved. Licensed under the MIT License.

namespace TimVer.Helpers;

internal static class ShortcutHelpers
{
    #region Constants including curated order
    private const string ShortcutPrefix = "Shortcut_";
    private const string DescriptionSuffix = "_Description";
    private const string GestureSuffix = "_Gesture";
    private const string FallbackLanguage = "en-US";

    // Curated display order (matches NavigationViewModel.KeyDown intent)
    private static readonly List<string> CuratedShortcutBaseKeys =
    [
        // No modifier
        "Shortcut_GoToAbout",
        // With control
        "Shortcut_CopyToClipboard",
        "Shortcut_GoToSettings",
        "Shortcut_IncreaseUISize",
        "Shortcut_DecreaseUISize",
        // With control and shift
        "Shortcut_CycleAccentColor",
        "Shortcut_OpenAppFolder",
        "Shortcut_CompareLanguage",
        "Shortcut_CycleRowHeight",
        "Shortcut_OpenSettingsFile",
        "Shortcut_CycleTheme",
    ];
    #endregion Constants including curated order

    #region Public methods
    /// <summary>
    /// Gets a list of localized keyboard shortcuts suitable for binding to a DataGrid or ListView.
    /// </summary>
    /// <returns>List of shortcut items containing description and gesture text.</returns>
    public static List<ShortcutItem> GetShortcutList()
    {
        ResourceDictionary fallbackDictionary = LoadDictionary(FallbackLanguage);
        ResourceDictionary currentDictionary = GetCurrentOrFallbackDictionary();
        ResourceDictionary? testDictionary = UserSettings.Setting.LanguageTesting ? App.TestLanguageDictionary : null;

        List<ShortcutItem> shortcutList = [];

        foreach (string baseKey in GetShortcutBaseKeys(fallbackDictionary, testDictionary))
        {
            string descriptionKey = $"{baseKey}{DescriptionSuffix}";
            string gestureKey = $"{baseKey}{GestureSuffix}";

            string? description = GetStringFromDictionary(testDictionary, descriptionKey) ??
                                  GetStringFromDictionary(currentDictionary, descriptionKey) ??
                                  GetStringFromDictionary(fallbackDictionary, descriptionKey);

            string? gesture = GetStringFromDictionary(testDictionary, gestureKey) ??
                              GetStringFromDictionary(currentDictionary, gestureKey) ??
                              GetStringFromDictionary(fallbackDictionary, gestureKey);

            if (!string.IsNullOrWhiteSpace(description) && !string.IsNullOrWhiteSpace(gesture))
            {
                shortcutList.Add(new ShortcutItem(description, gesture));
            }
        }

        return shortcutList;
    }
    #endregion Public methods

    #region Private helper methods
    /// <summary>
    /// Loads the language dictionary for the current UI culture, falling back to en-US if it cannot be loaded.
    /// </summary>
    /// <returns>The resource dictionary for the current or fallback language.</returns>
    private static ResourceDictionary GetCurrentOrFallbackDictionary()
    {
        string language = Thread.CurrentThread.CurrentUICulture.Name;

        try
        {
            return LoadDictionary(language);
        }
        catch (Exception ex)
        {
            _log.Warn(ex, $"Shortcut dictionary for language \"{language}\" not found. Falling back to {FallbackLanguage}.");
            return LoadDictionary(FallbackLanguage);
        }
    }

    /// <summary>
    /// Loads the language resource dictionary for the specified culture.
    /// </summary>
    /// <param name="language">Culture name, such as "en-US".</param>
    /// <returns>The resource dictionary for the specified language.</returns>
    private static ResourceDictionary LoadDictionary(string language)
    {
        ResourceDictionary dictionary = [];
        dictionary.Source = new Uri($"Languages/Strings.{language}.xaml", UriKind.RelativeOrAbsolute);
        return dictionary;
    }

    /// <summary>
    /// Gets the curated shortcut base keys followed by any additional keys discovered in the dictionary.
    /// </summary>
    /// <param name="dictionary">Dictionary to scan for uncurated shortcut keys.</param>
    /// <param name="testDictionary">Optional test dictionary to scan for additional shortcut keys.</param>
    /// <returns>Ordered list of shortcut base keys.</returns>
    private static List<string> GetShortcutBaseKeys(ResourceDictionary dictionary, ResourceDictionary? testDictionary)
    {
        List<string> keys = [.. CuratedShortcutBaseKeys];
        IEnumerable<string> discoveredKeys = GetDiscoveredShortcutBaseKeys(dictionary);
        if (testDictionary is not null)
        {
            discoveredKeys = discoveredKeys.Concat(GetDiscoveredShortcutBaseKeys(testDictionary));
        }

        // Safety: include any shortcut keys present in resources but not yet curated
        foreach (string discoveredKey in discoveredKeys)
        {
            bool exists = keys.Any(x => string.Equals(x, discoveredKey, StringComparison.Ordinal));
            if (!exists)
            {
                keys.Add(discoveredKey);
            }
        }

        return keys;
    }

    /// <summary>
    /// Finds shortcut base keys in the dictionary by looking for keys with the shortcut prefix and description suffix.
    /// </summary>
    /// <param name="dictionary">Dictionary to scan.</param>
    /// <returns>List of base keys with the description suffix removed.</returns>
    private static List<string> GetDiscoveredShortcutBaseKeys(ResourceDictionary dictionary)
    {
        List<string> keys = [];

        foreach (object keyObj in dictionary.Keys)
        {
            string? key = keyObj.ToString();
            if (string.IsNullOrWhiteSpace(key))
            {
                continue;
            }

            if (!key.StartsWith(ShortcutPrefix, StringComparison.Ordinal) ||
                !key.EndsWith(DescriptionSuffix, StringComparison.Ordinal))
            {
                continue;
            }

            string baseKey = key[..^DescriptionSuffix.Length];
            keys.Add(baseKey);
        }

        return keys;
    }

    /// <summary>
    /// Gets a string value from a resource dictionary.
    /// </summary>
    /// <param name="dictionary">Dictionary to read from, if available.</param>
    /// <param name="key">Resource key to look up.</param>
    /// <returns>The string value, or <c>null</c> if the key is not found.</returns>
    private static string? GetStringFromDictionary(ResourceDictionary? dictionary, string key)
    {
        return dictionary?.Contains(key) != true ? null : (dictionary[key]?.ToString());
    }
    #endregion Private helper methods
}

/// <summary>
/// Represents one keyboard shortcut row for display.
/// </summary>
internal sealed class ShortcutItem(string description, string shortcut)
{
    #region Properties
    public string Description { get; } = description;
    public string Shortcut { get; } = shortcut;
    public string GestureText => Shortcut;
    #endregion Properties
}
