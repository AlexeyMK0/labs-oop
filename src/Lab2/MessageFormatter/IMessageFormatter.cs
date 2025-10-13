using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public interface IMessageFormatter
{
    string Format(Message message);

    string FormatHeader(Message message);

    string FormatBody(Message message);
}