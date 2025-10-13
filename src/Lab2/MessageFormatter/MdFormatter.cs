using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public class MdFormatter : IMessageFormatter
{
    public string Format(Message message)
    {
        return FormatHeader(message) + Environment.NewLine + FormatBody(message);
    }

    public string FormatHeader(Message message)
    {
        return "# " + message.Header;
    }

    public string FormatBody(Message message)
    {
        return message.Body;
    }
}