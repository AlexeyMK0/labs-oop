using Itmo.ObjectOrientedProgramming.Lab2.Logger;
using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;
using Itmo.ObjectOrientedProgramming.Lab2.MessageStringifier;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public class StringifierLoggerMessageFormatter : IMessageFormatter
{
    private readonly IMessageStringifier _stringifier;

    private readonly ILogger _logger;

    public StringifierLoggerMessageFormatter(IMessageStringifier stringifier, ILogger logger)
    {
        _stringifier = stringifier;
        _logger = logger;
    }

    public void Format(Message message)
    {
        _logger.Log(_stringifier.Stringify(message));
    }

    public void FormatHeader(Message message)
    {
        _logger.Log(_stringifier.StringifyHeader(message));
    }

    public void FormatBody(Message message)
    {
        _logger.Log(_stringifier.StringifyBody(message));
    }
}