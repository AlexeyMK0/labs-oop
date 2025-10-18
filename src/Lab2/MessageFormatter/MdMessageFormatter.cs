namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public class MdMessageFormatter : IMessageFormatter
{
    private readonly int _headerLevel;

    private readonly IMessageFormatter _messageFormatter;

    public MdMessageFormatter(int headerLevel, IMessageFormatter messageFormatter)
    {
        if (headerLevel < 0 || headerLevel > 6)
        {
            throw new ArgumentOutOfRangeException($"Expected header level between 0 and 6, got {headerLevel}");
        }

        _messageFormatter = messageFormatter;
        _headerLevel = headerLevel;
    }

    public void Format(string head, string body)
    {
        FormatHeader(head);
        FormatBody(body);
    }

    public void FormatHeader(string message)
    {
        _messageFormatter.FormatHeader(new string('#', _headerLevel) + " " + message);
    }

    public void FormatBody(string message)
    {
        _messageFormatter.FormatBody(message);
    }
}