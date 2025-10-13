using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserModels;

public class User
{
    private enum MessageStatus
    {
        Unread,
        Read,
    }

    private readonly Dictionary<Message, MessageStatus> _messageStatusMap = new();

    public void ReceiveMessage(Message message)
    {
        _messageStatusMap[message] = MessageStatus.Unread;
    }

    public MessageReadResult MarkMessageAsRead(Message message)
    {
        if (!_messageStatusMap.TryGetValue(message, out MessageStatus status))
        {
            return new MessageReadResult.MessageNotFound();
        }

        if (status == MessageStatus.Read)
        {
            return new MessageReadResult.MessageIsAlreadyRead();
        }

        _messageStatusMap[message] = MessageStatus.Read;
        return new MessageReadResult.Success();
    }
}