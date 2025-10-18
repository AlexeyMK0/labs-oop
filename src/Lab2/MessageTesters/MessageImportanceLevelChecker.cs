using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;

public class MessageImportanceLevelChecker : IMessageChecker
{
    private readonly ImportanceLevel _minimumLevelRequired;

    public MessageImportanceLevelChecker(ImportanceLevel minimumLevelRequired)
    {
        _minimumLevelRequired = minimumLevelRequired;
    }

    public bool Check(Message message)
    {
        return _minimumLevelRequired <= message.ImportanceLevel;
    }
}