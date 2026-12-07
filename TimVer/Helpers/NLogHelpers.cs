// Copyright (c) Tim Kennedy. All Rights Reserved. Licensed under the MIT License.

namespace TimVer.Helpers;

/// <summary>
/// Class for NLog helper methods
/// </summary>
internal static class NLogHelpers
{
    #region Static instance for NLog Logger
    /// <summary>
    /// Static instance for NLog Logger.
    /// </summary>
    /// <remarks>
    /// Used with a "static using" in GlobalUsings.cs to avoid creating an instance in every class.
    /// </remarks>
    internal static readonly Logger _log = LogManager.GetLogger("LogFile");
    #endregion Static instance for NLog Logger

    #region Create the NLog configuration
    /// <summary>
    /// Configure NLog
    /// </summary>
    /// <param name="newfile">True to start with new _log file. False to append to current file.</param>
    public static void NLogConfig(bool newfile)
    {
        LoggingConfiguration config = new();

        // create custom layout for the _log file
        const string stdLayout = "${date:format=yyyy/MM/dd HH\\:mm\\:ss.ff} " +
                        "${pad:padding=-5:inner=${level:uppercase=true}}  " +
                        "${message}";

        const string errLayout = "${date:format=yyyy/MM/dd HH\\:mm\\:ss.ff} " +
                        "${pad:padding=-5:inner=${level:uppercase=true}}  " +
                        "${message}  " +
                        "[${callsite:className=true:includeNamespace=false:fileName=false:methodName=true}\\:${callsite-lineNumber}]" +
                        "[${threadid}]" +
                        "${onexception:${newline}${exception:format=tostring}}";

        const string thisLayout = "${when:when=level<=LogLevel.Info:inner=" + stdLayout + ":else=" + errLayout + "}";


        // create _log file Target for NLog
        FileTarget logfile = new()
        {
            // Logger name
            Name = "LogFile",

            // new file on startup
            DeleteOldFileOnStartup = newfile,

            // create the file if needed
            FileName = CreateFilename(),

            // message and footer layouts
            Footer = "${date:format=yyyy/MM/dd HH\\:mm\\:ss.ff}",
            Layout = thisLayout
        };

        // add the _log file target
        config.AddTarget(logfile);

        // add the rule for the _log file
        LoggingRule file = new("LogFile", LogLevel.Debug, logfile)
        {
            RuleName = "LogToFile"
        };
        config.LoggingRules.Add(file);

        // create debugger target
        DebuggerTarget debugger = new("debugger")
        {
            Layout = "${processtime} » ${message} "
        };

        // add the target
        config.AddTarget(debugger);

        // add the rule
        LoggingRule bug = new("*", LogLevel.Trace, debugger);
        config.LoggingRules.Add(bug);

        // add the configuration to NLog
        LogManager.Configuration = config;

        // Lastly, set the logging level based on setting
        SetLogLevel(UserSettings.Setting.IncludeDebug);
    }
    #endregion Create the NLog configuration

    #region Create a filename in the temp folder
    private static string CreateFilename()
    {
        // create filename string
        string myname = AppInfo.AppName;
        string today = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        string filename = Debugger.IsAttached ? $"{myname}.{today}.debug.log" : $"{myname}.{today}.log";

        // combine temp folder with filename
        string tempdir = Path.GetTempPath();
        return Path.Combine(tempdir, "T_K", filename);
    }
    #endregion Create a filename in the temp folder

    #region Set NLog logging level
    /// <summary>
    /// Set the NLog logging level to Debug or Info
    /// </summary>
    /// <param name="debug">If true set level to Debug, otherwise set to Info</param>
    public static void SetLogLevel(bool debug)
    {
        LoggingConfiguration? config = LogManager.Configuration;

        LoggingRule? rule = config!.FindRuleByName("LogToFile");
        if (rule != null)
        {
            LogLevel level = debug ? LogLevel.Debug : LogLevel.Info;
            rule.SetLoggingLevels(level, LogLevel.Fatal);
            LogManager.ReconfigExistingLoggers();
        }
    }
    #endregion Set NLog logging level

    #region Get the log file name
    /// <summary>
    /// Gets the filename for the NLog _log file
    /// </summary>
    /// <returns>Path to log file.</returns>
    public static string GetLogfileName()
    {
        LoggingConfiguration? config = LogManager.Configuration;
        Target? target = config!.FindTargetByName("LogFile");
        if (target is FileTarget ft)
        {
            return ft.FileName.ToString()!;
        }
        return string.Empty;
    }
    #endregion Get the log file name
}
