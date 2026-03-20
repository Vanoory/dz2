using System;

class AuthPlugin : IPlugin
{
    public string Name => "Auth Plugin";

    public void Execute()
    {
        Console.WriteLine("Authenticating user...");
    }
}
