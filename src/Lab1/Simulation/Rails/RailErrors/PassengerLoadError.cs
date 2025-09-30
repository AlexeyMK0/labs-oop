namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;

public class PassengerLoadError : IRailError
{
    public PassengerLoadError(string message)
    {
        Message = message;
    }

    public string Message { get; }

    public override string ToString()
    {
        return Message;
    }
}