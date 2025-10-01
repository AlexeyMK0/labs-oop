namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public class PassengerFlow
{
    public PassengerFlow(int passengerIn, int passengerOut)
    {
        if (passengerIn < 0)
        {
            throw new ArgumentException("Passenger In must be non-negative");
        }

        if (passengerOut < 0)
        {
            throw new ArgumentException("Passenger Out must be non-negative");
        }

        PassengerIn = passengerIn;
        PassengerOut = passengerOut;
    }

    public int PassengerDelta => PassengerIn - PassengerOut;

    public int PassengerIn { get; }

    public int PassengerOut { get; }
}