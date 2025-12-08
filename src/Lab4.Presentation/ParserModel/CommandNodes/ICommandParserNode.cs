using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;

public interface ICommandParserNode
{
    bool CanEat(Token token);

    ParseCommandResult Eat(IEnumerator<Token> tokens);
}