namespace Itmo.ObjectOrientedProgramming.Lab2.Notifier;

public class ConsoleTextNotifier : INotifier
{
    private readonly string _message;

    public ConsoleTextNotifier(string message)
    {
        _message = message;
    }

    public void Notify()
    {
        Console.WriteLine(_message);
    }
}