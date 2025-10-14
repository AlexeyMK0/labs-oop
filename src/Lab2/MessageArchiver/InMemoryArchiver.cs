using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageArchiver;

public sealed class InMemoryArchiver : IMessageArchiver
{
    private readonly List<Message> _container = new();

    public void Archive(Message message)
    {
        _container.Add(message);
    }

    public bool Contains(Message message)
    {
        return _container.Contains(message);
    }
}