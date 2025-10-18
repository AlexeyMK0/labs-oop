namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public class FileFormatter : IMessageFormatter
{
    private readonly string _filename;

    public FileFormatter(string filename)
    {
        _filename = filename;
    }

    public void Format(string head, string body)
    {
        using var sw = new StreamWriter(new FileStream(_filename, FileMode.Append, FileAccess.Write));
        FormatHeader(head, sw);
        FormatBody(body, sw);
    }

    public void FormatHeader(string message)
    {
        using var sw = new StreamWriter(new FileStream(_filename, FileMode.Append, FileAccess.Write));
        FormatHeader(message, sw);
    }

    public void FormatBody(string message)
    {
        using var sw = new StreamWriter(new FileStream(_filename, FileMode.Append, FileAccess.Write));
        FormatBody(message, sw);
    }

    private void FormatHeader(string message, StreamWriter writer)
    {
        writer.WriteLine(message);
    }

    private void FormatBody(string message, StreamWriter writer)
    {
        writer.WriteLine(message);
    }
}