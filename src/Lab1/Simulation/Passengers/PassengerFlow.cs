namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public class PassengerFlow
{
    public PassengerFlow(uint passengerIn, uint passengerOut)
    {
        PassengerIn = passengerIn;
        PassengerOut = passengerOut;
    }

    public int PassengerDelta => (int)PassengerIn - (int)PassengerOut;

    // TODO: replace uint with int (Don't 23)
    public uint PassengerIn { get; }

    public uint PassengerOut { get; }
}