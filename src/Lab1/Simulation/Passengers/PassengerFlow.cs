namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public class PassengerFlow
{
    public PassengerFlow(uint passengerIn, uint passengerOut)
    {
        PassengerIn = passengerIn;
        PassengerOut = passengerOut;
    }

    public int PassengerDelta => (int)PassengerIn - (int)PassengerOut;

    public uint PassengerIn { get; }

    public uint PassengerOut { get; }
}