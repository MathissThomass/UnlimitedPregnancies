using System;
using System.IO;
using TaleWorlds.Library;
using Debug = System.Diagnostics.Debug;

namespace UnlimitedPregnancies.Utils;

public static class UP_Log
{
    private const string LogFileName = "Unlimited PregnanciesLog.txt";
    private const string LogPrefix = "Unlimited Pregnancies";

    public static void Info(string msg, bool writeLogInFile = false)
    {
        InformationManager.DisplayMessage(new InformationMessage($"[{LogPrefix}] {msg}"));
        Debug.Print($"[{LogPrefix}] {msg}");
        if (writeLogInFile)
        {
            AppendToLogFile(msg);
        }
    }

    public static void Error(string msg, bool writeLogInFile = false)
    {
        InformationManager.DisplayMessage(new InformationMessage($"[{LogPrefix}] {msg}", Colors.Red));
        Debug.Print($"[{LogPrefix}][ERROR] {msg}");
        if (writeLogInFile)
        {
            AppendToLogFile(msg);
        }
    }

    // Logging is called from catch blocks: a failed file write must not raise a new exception there.
    private static void AppendToLogFile(string msg)
    {
        try
        {
            string logFilePath =
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), LogFileName);
            File.AppendAllText(logFilePath, msg + Environment.NewLine);
        }
        catch (Exception exception)
        {
            Debug.Print($"[{LogPrefix}][ERROR] Log file not written: {exception.Message}");
        }
    }
}