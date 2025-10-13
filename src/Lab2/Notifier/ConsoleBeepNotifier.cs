namespace Itmo.ObjectOrientedProgramming.Lab2.Notifier;

public class ConsoleBeepNotifier : INotifier
{
    public void Notify()
    {
        Console.Beep();
    }
}