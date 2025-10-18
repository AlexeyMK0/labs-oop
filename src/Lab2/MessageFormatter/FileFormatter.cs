namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;

public class FileFormatter : IMessageFormatter
{
    private readonly string _filename;

    public FileFormatter(string filename)
    {
        _filename = filename;
    }

    public void FormatHeader(string message)
    {
        using var sw = new StreamWriter(new FileStream(_filename, FileMode.Append, FileAccess.Write));
        sw.WriteLine(message);
    }

    public void FormatBody(string message)
    {
        using var sw = new StreamWriter(new FileStream(_filename, FileMode.Append, FileAccess.Write));
        sw.WriteLine(message);
    }
}