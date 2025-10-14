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

    // public override bool Equals(object? obj)
    // {
    //     if (obj is not Message otherMessage)
    //     {
    //         return false;
    //     }
    //
    //     return Header == otherMessage.Header && Body == otherMessage.Body;
    // }
    //
    // public override int GetHashCode()
    // {
    //     return Header.GetHashCode(StringComparison.InvariantCulture) ^ Body.GetHashCode(StringComparison.InvariantCulture);
    // }
}