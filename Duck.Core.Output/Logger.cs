namespace Duck.Core.Output;

public enum LogLevel
{
    Fatal,
    Error,
    Warning,
    Important,
    Info,
    Debug,
    Trace
}

// format & example:
// [<session_time>] [<logger_project>] [<logger_category>] [<log_level>] <message> - <game_environment> - <client_player?>
// [00:13:07:931] [Duck.Backends.TinyFFR] [Triangles] [DEBUG]: Triangle count: 12569 - client - nikaxe

public class Logger(string project, string module)
{
    public readonly string Project = project;
    public readonly string Module = module;

    public static ConsoleColor GetEnvColor(LogLevel level)
        => level switch
        {
            LogLevel.Fatal     => ConsoleColor.DarkRed,
            LogLevel.Error     => ConsoleColor.DarkRed,
            LogLevel.Warning   => ConsoleColor.DarkYellow,
            LogLevel.Important => ConsoleColor.DarkMagenta,
            LogLevel.Info      => ConsoleColor.DarkCyan,
            _                  => ConsoleColor.Gray
        };

    public static ConsoleColor GetMsgColor(LogLevel level)
        => level switch
        {
            LogLevel.Fatal     => ConsoleColor.Red,
            LogLevel.Error     => ConsoleColor.Red,
            LogLevel.Warning   => ConsoleColor.Yellow,
            LogLevel.Important => ConsoleColor.Magenta,
            LogLevel.Info      => ConsoleColor.Cyan,
            _                  => ConsoleColor.White
        };
    
    public string GenEnv()
        => $"[{DateTime.Now::HH:mm:ss:fff}] [{Project}]{(Module != "" ? $" [{Module}]" : "")}";
    
    private void LOG(LogLevel level, string message)
    {
        string env = GenEnv();

        Console.ForegroundColor = GetEnvColor(level);
        Console.Write(env + " ");

        Console.ForegroundColor = GetMsgColor(level);
        Console.Write(message);
        Console.WriteLine();

        Console.ResetColor();
    }

    public void FATAL(string message)
        => LOG(LogLevel.Fatal, message);
    
    public void ERROR(string message)
        => LOG(LogLevel.Error, message);
    
    public void WARNING(string message)
        => LOG(LogLevel.Warning, message);
    
    public void IMPORTANT(string message)
        => LOG(LogLevel.Important, message);
    
    public void INFO(string message)
        => LOG(LogLevel.Info, message);
    
    public void DEBUG(string message)
        => LOG(LogLevel.Debug, message);
    
    public void TRACE(string message)
        => LOG(LogLevel.Trace, message);
}
