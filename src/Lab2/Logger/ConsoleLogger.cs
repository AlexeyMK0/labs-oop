namespace Itmo.ObjectOrientedProgramming.Lab2.Logger;

public class ConsoleLogger : ILogger
{
    public void Write(string data)
    {
        Console.WriteLine(data);
    }
}