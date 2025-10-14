using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageStringifier;

public class MessageMdStringifier : IMessageStringifier
{
    private readonly int _headerLevel;

    public MessageMdStringifier(int headerLevel)
    {
        // oh really, your analyzer thinks "headerLevel < 0 || 6 < headerLevel" is bad?
        // and it thinks that this is better???
        if (headerLevel < 0 || headerLevel > 6)
        {
            throw new ArgumentOutOfRangeException($"Expected header level between 0 and 6, got {headerLevel}");
        }

        _headerLevel = headerLevel;
    }

    public string Stringify(Message message)
    {
        return StringifyHeader(message) + Environment.NewLine + StringifyBody(message);
    }

    public string StringifyHeader(Message message)
    {
        return new string('#', _headerLevel) + " " + message.Header;
    }

    public string StringifyBody(Message message)
    {
        return message.Body;
    }
}