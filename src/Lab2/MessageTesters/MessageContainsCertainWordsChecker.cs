using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;

public class MessageContainsCertainWordsChecker : IMessageChecker
{
    private readonly IReadOnlyCollection<string> _wordsToFind;

    private readonly StringComparison _comparison;

    public MessageContainsCertainWordsChecker(IReadOnlyCollection<string> wordsToFind, StringComparison comparison = StringComparison.CurrentCulture)
    {
        _wordsToFind = wordsToFind;
        _comparison = comparison;
    }

    public bool Check(Message message)
    {
        return TestString(message.Header) || TestString(message.Body);
    }

    private bool TestString(string str)
    {
        return _wordsToFind.Any(w => str.Contains(w, _comparison));
    }
}