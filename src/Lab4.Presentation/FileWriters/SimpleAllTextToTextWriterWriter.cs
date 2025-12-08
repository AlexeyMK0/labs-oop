namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

public class SimpleAllTextToTextWriterWriter : IFromStreamWriter
{
    private readonly TextWriter _textWriter;

    public SimpleAllTextToTextWriterWriter(TextWriter textWriter)
    {
        _textWriter = textWriter;
    }

    public void WriteFrom(Stream stream)
    {
        using var reader = new StreamReader(stream);
        while (!reader.EndOfStream)
        {
            string? line = reader.ReadLine();
            if (line is null)
                break;
            _textWriter.WriteLine(line);
        }
    }
}