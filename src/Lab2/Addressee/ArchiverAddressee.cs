using Itmo.ObjectOrientedProgramming.Lab2.MessageArchiver;
using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class ArchiverAddressee : IAddressee
{
    private readonly IMessageArchiver _archiver;

    public ArchiverAddressee(IMessageArchiver archiver)
    {
        _archiver = archiver;
    }

    public void ReceiveMessage(Message message)
    {
        _archiver.Archive(message);
    }
}