using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;
using Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class MessageFilterAddresseeProxy : IAddressee
{
    private readonly MessageImportanceLevelChecker _checker;

    private readonly IAddressee _addressee;

    public MessageFilterAddresseeProxy(MessageImportanceLevelChecker checker, IAddressee addressee)
    {
        _checker = checker;
        _addressee = addressee;
    }

    public void ReceiveMessage(Message message)
    {
        if (_checker.Check(message))
        {
            _addressee.ReceiveMessage(message);
        }
    }
}