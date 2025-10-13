using Itmo.ObjectOrientedProgramming.Lab2.Addressee;
using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2;

public class Topic
{
    private readonly List<IAddressee> _addressees;

    public string Title { get; }
    
    public Topic(IEnumerable<IAddressee> addressees, string title)
    {
        _addressees = new List<IAddressee>(addressees);
        Title = title;
    }

    public Topic(string title) : this(new List<IAddressee>(), title) { }

    public void ReceiveMessage(Message message)
    {
        foreach (IAddressee addressee in _addressees)
        {
            addressee.ReceiveMessage(message);
        }
    }

    public void AddAddressee(IAddressee addressee)
    {
        _addressees.Add(addressee);
    }
}