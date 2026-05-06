static class LogLine
{
    public static string Message(string logLine)
    {
        int charPos = logLine.IndexOf(" ");
        return logLine.Substring(charPos).Trim();
    }

    public static string LogLevel(string logLine)
    {
        int charStart = logLine.IndexOf("[") + 1;
        int textToRemove = logLine.IndexOf("]");
        
        return logLine.Substring(charStart, textToRemove - charStart).ToLower();
    }

    public static string Reformat(string logLine)
    {
        int charStart = logLine.IndexOf("[") + 1;
        int charEnd = logLine.IndexOf("]");
        string logLineText = logLine.Substring(charStart, charEnd - charStart).ToLower();
        
        int charPos = logLine.IndexOf(" ");
        string logLineMessage = logLine.Substring(charPos).Trim();
        
        
        return $"{logLineMessage} ({logLineText})";
    }
}
