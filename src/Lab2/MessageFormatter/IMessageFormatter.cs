using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public interface IMessageFormatter
{
    void Format(Message message);

    void FormatHeader(Message message);

    void FormatBody(Message message);
}