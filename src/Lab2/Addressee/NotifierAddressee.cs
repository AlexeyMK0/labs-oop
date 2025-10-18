using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;
using Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;
using Itmo.ObjectOrientedProgramming.Lab2.Notifier;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class NotifierAddressee : IAddressee
{
    private readonly INotifier _notifier;

    private readonly IMessageChecker _checker;

    public NotifierAddressee(INotifier notifier, IMessageChecker checker)
    {
        _notifier = notifier;
        _checker = checker;
    }

    public void ReceiveMessage(Message message)
    {
        if (_checker.Check(message))
        {
            _notifier.Notify();
        }
    }
}