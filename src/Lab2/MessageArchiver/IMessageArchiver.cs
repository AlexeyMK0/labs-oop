using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageArchiver;

public interface IMessageArchiver
{
    void Archive(Message message);
}