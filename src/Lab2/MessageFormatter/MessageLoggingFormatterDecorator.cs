using Itmo.ObjectOrientedProgramming.Lab2.Logger;
using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public class MessageLoggingFormatterDecorator : IMessageFormatter
{
    private readonly IMessageFormatter _messageFormatter;
    private readonly ILogger _logger;

    public MessageLoggingFormatterDecorator(IMessageFormatter messageFormatter, ILogger logger)
    {
        _messageFormatter = messageFormatter;
        _logger = logger;
    }

    public string Format(Message message)
    {
        string retVal = _messageFormatter.Format(message);
        _logger.Write(retVal);
        return retVal;
    }

    public string FormatHeader(Message message)
    {
        string retVal = _messageFormatter.FormatHeader(message);
        _logger.Write(retVal);
        return retVal;
    }

    public string FormatBody(Message message)
    {
        string retVal = _messageFormatter.FormatBody(message);
        _logger.Write(retVal);
        return retVal;
    }
}