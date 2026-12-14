namespace Duck.Core.Output;

public static class LoggerFactory
{
    private static readonly Dictionary<string, Logger> RegisteredLoggers = [];

    public static Logger GetLogger(string project, string module = "")
    {
        if (RegisteredLoggers.TryGetValue($"{project}{module}", out Logger? existingLogger))
            return existingLogger;
        
        Logger logger = new(project, module);
        RegisteredLoggers[$"{project}{module}"] = logger;
        return logger;
    } 
}