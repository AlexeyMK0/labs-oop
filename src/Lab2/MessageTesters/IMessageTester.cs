using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;

public interface IMessageTester
{
    bool Test(Message message);
}