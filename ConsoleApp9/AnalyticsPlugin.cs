using System;

class AnalyticsPlugin : IPlugin
{
    public string Name => "Analytics Plugin";

    public void Execute()
    {
        Console.WriteLine("Analyzing data...");
    }
}
