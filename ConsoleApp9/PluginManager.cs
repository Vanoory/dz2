using System;
using System.Collections.Generic;

class PluginManager
{
    private List<IPlugin> plugins = new List<IPlugin>();

    public void LoadPlugin(IPlugin plugin)
    {
        plugins.Add(plugin);
    }

    public void ExecuteAll()
    {
        foreach (var plugin in plugins)
        {
            Console.WriteLine("Running: " + plugin.Name);
            plugin.Execute();
        }
    }
}
