namespace Duck.Core.Libraries;

public static class OS
{
    private static Dictionary<string, string> ParsedArgs = [];

    public static bool HasArgument(string arg)
        => ParsedArgs.ContainsKey(arg);
    
    public static string GetArgument(string arg)
    {
        if (ParsedArgs.TryGetValue(arg, out string? result))
            return result;
        else
            throw new ProgramArgumentNotFoundException(arg);
    }

    public static string? GetArgumentOrNull(string arg)
    {
        TryGetArgument(arg, out string? result);
        return result;
    }

    public static bool TryGetArgument(string arg, out string? value)
        => ParsedArgs.TryGetValue(arg, out value);

    public static Dictionary<string, string> ParseArgs(string[] args)
    {
        Dictionary<string, string> parsedArgs = [];

        string currentIsValueKey = "";
        bool currentIsValue = false;

        foreach(string keyword in args)
        {
            if (keyword.StartsWith("--"))
            {
                if (currentIsValue)
                {
                    parsedArgs[currentIsValueKey] = "";
                }

                if (keyword.Contains('='))
                {
                    string[] keyValueArray = keyword[2..].Split('=');
                    parsedArgs[keyValueArray[0]] = keyValueArray[1];
                } else
                {
                    currentIsValue = true;
                    currentIsValueKey = keyword[2..];
                    continue;
                }
            }
            else if (currentIsValue)
            {
                parsedArgs[currentIsValueKey] = keyword;
            }

            currentIsValue = false;
        }

        return parsedArgs;
    }

    public static void UseArgs(string[] args)
    {
        ParsedArgs = ParseArgs(args);
    }

    public class ProgramArgumentNotFoundException(string argumentName) : Exception($"'{argumentName}' was not specified in the command line arguments.");
}
