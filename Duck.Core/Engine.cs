using System.Reflection;
using Duck.Core.Libraries;
using Duck.Core.Output;

namespace Duck.Core;

public static class Engine
{
    public const string NAME = "Duck";
    public static readonly Version VERSION = Assembly.GetEntryAssembly()?.GetName()?.Version
        ?? new();

    internal static readonly Logger LOGGER = LoggerFactory.GetLogger("Duck.Core");

    public static void Initialize(string[] programArgs)
    {
        LOGGER.IMPORTANT($"Welcome to {NAME} Engine V{VERSION}!");
        
        InitializeLibraries(programArgs);

        LOGGER.IMPORTANT("Initialized Engine Singleton");
    }

    internal static void InitializeLibraries(string[] programArgs)
    {
        OS.UseArgs(programArgs);
        
        LOGGER.IMPORTANT("Initialized Engine Libraries");
    }
}