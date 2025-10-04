using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class StationTest
{
    [Fact]
    public static void Staion_OnlyIn_ReturnsSuccess()
    {
        // Arrange
        var loadTime = Time.FromSeconds(10);
        IPassengerLoadStrategy passengerLoadStrategy = new AllMovedFixedTimeLoadStrategy(loadTime);
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)), // increases speed to 10 with accuracy 1
            new SimpleRail(Length.FromMetres(30)),
            new Station(Speed.FromMetresPerSecond(10), passengerLoadStrategy, new PassengerFlow(0, 0)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(10000); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var passengerTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1),
            100);

        // Act
        SimulationResult result = route.Simulate(passengerTrain, accuracy);

        // Assert
        SimulationResult.Success successResult
            = Assert.IsType<SimulationResult.Success>(result);
        Assert.Equal(successResult.Time, Time.FromSeconds(11) + loadTime);
    }
}