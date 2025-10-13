namespace Itmo.ObjectOrientedProgramming.Lab2.Logger;

public class FileLogger : ILogger
{
    private readonly string _filename;

    public FileLogger(string filename)
    {
        _filename = filename;
    }

    public void Write(string data)
    {
        using var sw = new StreamWriter(new FileStream(_filename, FileMode.Append, FileAccess.Write));
        sw.Write(sw);
    }
}