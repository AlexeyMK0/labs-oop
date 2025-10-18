using Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;
using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageArchiver;

public class FormattingArchiver : IMessageArchiver
{
    private readonly IMessageFormatter _formatter;

    public FormattingArchiver(IMessageFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Archive(Message message)
    {
        _formatter.FormatHeader(message.Header);
        _formatter.FormatBody(message.Body);
    }
}