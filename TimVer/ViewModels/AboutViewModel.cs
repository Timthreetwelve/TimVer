// Copyright (c) Tim Kennedy. All Rights Reserved. Licensed under the MIT License.

namespace TimVer.ViewModels;

internal sealed partial class AboutViewModel
{
    #region Constructor
    public AboutViewModel()
    {
        if (AnnotatedLanguageList.Count == 0)
        {
            AddNote();
        }

        if (AnnotatedShortcutList.Count == 0)
        {
            AddShortcuts();
        }
        _ = CheckForNewReleaseOnLoadAsync();
    }
    #endregion Constructor

    #region Auto check for new release on load
    /// <summary>
    /// Automatically checks for a new release on loading the About page.
    /// </summary>
    private static async Task<bool> CheckForNewReleaseOnLoadAsync()
    {
        if (!UserSettings.Setting.AutoCheckForUpdates)
        {
            return true;
        }
        if (TempSettings.Setting.CheckedForNewRelease)
        {
            return true;
        }
        TempSettings.Setting.CheckedForNewRelease = true;
        TempSettings.Setting.NewReleaseAvailable = await GitHubHelpers.CheckForNewReleaseAsync();
        TempSettings.Setting.GitHubRelease = GitHubHelpers.GitHubVersion?.ToString() ?? string.Empty;
        return true;
    }
    #endregion Auto check for new release on load

    #region Relay Commands
    [RelayCommand]
    private static void ViewLicense()
    {
        string dir = AppInfo.AppDirectory;
        TextFileViewer.ViewTextFile(Path.Combine(dir, "License.txt"));
    }

    [RelayCommand]
    private static void ViewReadMe()
    {
        string dir = AppInfo.AppDirectory;
        TextFileViewer.ViewTextFile(Path.Combine(dir, "ReadMe.txt"));
    }

    [RelayCommand]
    private static void GoToGitHub(string url)
    {
        Process p = new();
        p.StartInfo.FileName = url;
        p.StartInfo.UseShellExecute = true;
        p.Start();
    }

    [RelayCommand]
    private static async Task CheckReleaseAsync()
    {
        await GitHubHelpers.CheckRelease();
    }
    #endregion Relay Commands

    #region Annotated Language translation list
    public List<UILanguage> AnnotatedLanguageList { get; } = [];
    #endregion Annotated Language translation list

    #region Annotated keyboard shortcut list
    public List<ShortcutItem> AnnotatedShortcutList { get; } = [];
    #endregion Annotated keyboard shortcut list

    #region Add note to list of languages
    private void AddNote()
    {
        try
        {
            // en-GB is a special case and therefore should not be listed.
            // See the comments in Languages\Strings.en-GB.xaml.
            foreach (UILanguage item in UILanguage.DefinedLanguages.Where(item => item.LanguageCode is not "en-GB"))
            {
                item.Note = GetLanguagePercent(item.LanguageCode!);
                AnnotatedLanguageList.Add(item);
            }
        }
        catch (Exception ex)
        {
            _log.Error(ex, "Error in AddNote");
        }
    }
    #endregion Add note to list of languages

    #region Add keyboard shortcuts
    private void AddShortcuts()
    {
        try
        {
            AnnotatedShortcutList.AddRange(ShortcutHelpers.GetShortcutList());
        }
        catch (Exception ex)
        {
            _log.Error(ex, "Error in AddShortcuts");
        }
    }
    #endregion Add keyboard shortcuts
}
