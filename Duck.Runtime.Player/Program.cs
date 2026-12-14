using Duck.Core;

namespace Duck.Runtime.DedicatedServer;

public static class Program
{
    public static void Main(string[] args)
        => Engine.Initialize(args);
}