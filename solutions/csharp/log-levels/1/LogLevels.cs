static class LogLine
{
    public static string Message(string logLine)
    {
        int startingChar = logLine.IndexOf(':');
        string message = logLine[(startingChar + 1)..];
        string formattedMessage = message.Trim();
            return formattedMessage;
            
    }
        
    

    public static string LogLevel(string logLine)
    {
        int start = logLine.IndexOf('[');
        int end = logLine.IndexOf(']');
        string message = logLine[(start + 1)..end];  
        string formattedMessage = message.Trim().ToLower();
            return formattedMessage;
        
    }

    public static string Reformat(string logLine)
    {
        string message = Message(logLine);
        string level = LogLevel(logLine);

        string formattedMessage = $"{message} ({level})";
        return formattedMessage;

        
    }
}
