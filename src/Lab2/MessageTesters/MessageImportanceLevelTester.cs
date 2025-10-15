using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;

public class MessageImportanceLevelTester : IMessageTester
{
    private readonly ImportanceLevel _minimumLevelRequired;

    public MessageImportanceLevelTester(ImportanceLevel minimumLevelRequired)
    {
        _minimumLevelRequired = minimumLevelRequired;
    }

    public bool Test(Message message)
    {
        return _minimumLevelRequired <= message.ImportanceLevel;
    }
}