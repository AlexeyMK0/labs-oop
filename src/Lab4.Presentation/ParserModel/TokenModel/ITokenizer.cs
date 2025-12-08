namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

public interface ITokenizer
{
    IEnumerable<Token> Tokenize(string line);
}