namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public interface IMessageFormatter
{
    void FormatHeader(string message);

    void FormatBody(string message);
}