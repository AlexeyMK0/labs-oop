using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public interface IAddressee
{
    void ReceiveMessage(Message message);
}