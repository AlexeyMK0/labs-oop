using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;

public interface IMessageChecker
{
    bool Check(Message message);
}