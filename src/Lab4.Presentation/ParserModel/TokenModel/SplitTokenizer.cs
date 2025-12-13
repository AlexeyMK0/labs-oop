namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

public class SplitTokenizer : ITokenizer
{
    private readonly string _delimiter;

    public SplitTokenizer(string delimiter = " ")
    {
        ArgumentException.ThrowIfNullOrEmpty(delimiter, nameof(delimiter));
        _delimiter = delimiter;
    }

    public IEnumerable<Token> Tokenize(string line)
    {
        return line.Split(_delimiter, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(s => new Token(s));
    }
}