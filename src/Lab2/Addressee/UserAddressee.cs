using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;
using Itmo.ObjectOrientedProgramming.Lab2.UserModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressee;

public class UserAddressee : IAddressee
{
    private readonly User _user;

    public UserAddressee(User user)
    {
        _user = user;
    }

    public void ReceiveMessage(Message message)
    {
        _user.ReceiveMessage(message);
    }
}