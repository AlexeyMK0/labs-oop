namespace Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

public class Message
{
    public string Header { get; }

    public string Body { get; }

    public ImportanceLevel ImportanceLevel { get; }

    public Message(string header, string body, ImportanceLevel importanceLevel)
    {
        Header = header;
        Body = body;
        ImportanceLevel = importanceLevel;
    }

    public override string ToString()
    {
        return Header + Environment.NewLine + Body;
    }
}