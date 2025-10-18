namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public interface IMessageFormatter
{
    void Format(string head, string body);

    void FormatHeader(string message);

    void FormatBody(string message);
}