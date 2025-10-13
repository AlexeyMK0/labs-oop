using Itmo.ObjectOrientedProgramming.Lab2.Logger;
using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class AddresseeLoggingDecorator : IAddressee
{
    private readonly IAddressee _addressee;

    private readonly ILogger _logger;

    public AddresseeLoggingDecorator(IAddressee addressee, ILogger logger)
    {
        _addressee = addressee;
        _logger = logger;
    }

    public void ReceiveMessage(Message message)
    {
        // TODO: maybe logger needs LogMessage
        _logger.Write(message.Header + Environment.NewLine + message.Body);
        _addressee.ReceiveMessage(message);
    }
}