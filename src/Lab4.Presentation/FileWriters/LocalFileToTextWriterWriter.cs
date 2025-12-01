using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

public class LocalFileToTextWriterWriter : IFileWriter
{
    private readonly TextWriter _writer;

    public LocalFileToTextWriterWriter(TextWriter writer)
    {
        _writer = writer;
    }

    public void WriteFile(IFile file)
    {
        _writer.Write(File.ReadAllText(file.AbsolutePath));
    }
}