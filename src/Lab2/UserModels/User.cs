using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserModels;

public class User
{
    public enum MessageStatus
    {
        Unread,
        Read,
    }

    private readonly Dictionary<Message, MessageStatus> _messageStatusMap = new();

    public void ReceiveMessage(Message message)
    {
        if (FindMessageStatus(message) == null)
            _messageStatusMap[message] = MessageStatus.Unread;
    }

    public MessageStatus? FindMessageStatus(Message message)
    {
        return _messageStatusMap.TryGetValue(message, out MessageStatus status) ? status : null;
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