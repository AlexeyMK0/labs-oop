using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;
using Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;
using Itmo.ObjectOrientedProgramming.Lab2.Notifier;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class NotifierAddressee : IAddressee
{
    private readonly INotifier _notifier;

    private readonly IMessageTester _tester;

    public NotifierAddressee(INotifier notifier, IMessageTester tester)
    {
        _notifier = notifier;
        _tester = tester;
    }

    public void ReceiveMessage(Message message)
    {
        if (_tester.Test(message))
        {
            _notifier.Notify();
        }
    }
}