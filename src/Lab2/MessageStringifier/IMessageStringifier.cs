using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageStringifier;

public interface IMessageStringifier
{
    string Stringify(Message message);

    string StringifyHeader(Message message);

    string StringifyBody(Message message);
}