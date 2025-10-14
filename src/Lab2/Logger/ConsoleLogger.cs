namespace Itmo.ObjectOrientedProgramming.Lab2.Logger;

public class ConsoleLogger : ILogger
{
    public void Log(string data)
    {
        Console.WriteLine(data);
    }
}