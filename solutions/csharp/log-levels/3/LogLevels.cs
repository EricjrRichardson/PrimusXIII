static class LogLine
{
    public static string Message(string logLine)
    {
        int startingChar = logLine.IndexOf(':');
        string message = logLine[(startingChar + 1)..];
        return message.Trim();
            
            
    }
        
    

    public static string LogLevel(string logLine)
    {
        int start = logLine.IndexOf('[');
        int end = logLine.IndexOf(']');
        string message = logLine[(start + 1)..end];  
        return message.Trim().ToLower();
            
        
    }

    public static string Reformat(string logLine)
    {
        string message = Message(logLine);
        string level = LogLevel(logLine);

        return($"{message} ({level})");
        

        
    }
}
