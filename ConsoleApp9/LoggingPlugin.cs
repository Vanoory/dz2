using System;

class LoggingPlugin : IPlugin
{
    public string Name => "Logging Plugin";

    public void Execute()
    {
        Console.WriteLine("Logging data...");
    }
}
