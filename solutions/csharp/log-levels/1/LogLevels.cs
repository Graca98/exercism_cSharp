static class LogLine
{
    public static string Message(string logLine)
    {
        int charPos = logLine.IndexOf(" ");
        string text = logLine.Substring(charPos).Trim();
        return text;
    }

    public static string LogLevel(string logLine)
    {
        int charStart = logLine.IndexOf("[") + 1;
        int textToRemove = logLine.IndexOf("]");

        string result = logLine.Substring(charStart, textToRemove - charStart).ToLower();
        
        return result;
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
