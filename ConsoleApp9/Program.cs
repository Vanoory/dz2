using System;

class Program
{
    static void Main()
    {
        PluginManager manager = new PluginManager();

        manager.LoadPlugin(new LoggingPlugin());
        manager.LoadPlugin(new AuthPlugin());
        manager.LoadPlugin(new AnalyticsPlugin());

        manager.ExecuteAll();
    }
}
