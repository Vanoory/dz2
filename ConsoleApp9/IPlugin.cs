using System;

interface IPlugin
{
    string Name { get; }
    void Execute();
}
