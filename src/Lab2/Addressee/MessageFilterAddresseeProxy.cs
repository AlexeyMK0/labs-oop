using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;
using Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class MessageFilterAddresseeProxy : IAddressee
{
    private readonly IMessageTester _tester;

    private readonly IAddressee _addressee;

    public MessageFilterAddresseeProxy(IMessageTester tester, IAddressee addressee)
    {
        _tester = tester;
        _addressee = addressee;
    }

    public void ReceiveMessage(Message message)
    {
        if (_tester.Test(message))
        {
            _addressee.ReceiveMessage(message);
        }
    }
}