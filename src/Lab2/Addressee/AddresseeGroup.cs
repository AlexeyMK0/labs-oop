using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class AddresseeGroup : IAddressee
{
    private readonly IReadOnlyCollection<IAddressee> _addressees;

    public AddresseeGroup(IReadOnlyCollection<IAddressee> addressees)
    {
        _addressees = addressees;
    }

    public void ReceiveMessage(Message message)
    {
        // TODO: maybe needs refactoring to oneliner
        foreach (IAddressee addressee in _addressees)
        {
            addressee.ReceiveMessage(message);
        }
    }
}