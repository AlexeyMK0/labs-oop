namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public class ConsoleFormatter : IMessageFormatter
{
    public void Format(string head, string body)
    {
        FormatHeader(head);
        FormatBody(body);
    }

    public void FormatHeader(string message)
    {
        Console.WriteLine(message);
    }

    public void FormatBody(string message)
    {
        Console.WriteLine(message);
    }
}