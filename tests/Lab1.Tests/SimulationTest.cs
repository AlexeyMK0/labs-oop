using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes.RouteErrors;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class SimulationTest
{
    public static T AssertRouteErrorType<T>(SimulationResult result) where T : IRouteError
    {
        return Assert.IsType<T>(Assert.IsType<SimulationResult.Failure>(result).Reason);
    }

    public static T AssertRailErrorType<T>(SimulationResult result) where T : IRailError
    {
        return Assert.IsType<T>(AssertRouteErrorType<RouteRailError>(result).Reason);
    }

    public static T AssertRideErrorType<T>(SimulationResult result) where T : IRideError
    {
        return Assert.IsType<T>(AssertRailErrorType<RailRideError>(result).Reason);
    }

    // Scenario 1
    [Fact]
    public void RouteSimulate_ForceApplying_ReturnsSuccess()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(10); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        SimulationResult.Success successResult
            = Assert.IsType<SimulationResult.Success>(result);
        Assert.Equal(successResult.Time, Time.FromSeconds(8));
    }

    // Scenario 2
    [Fact]
    public void RouteSimulate_ForceApplying_ReturnsMaxFinishSpeedExceeded()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(5); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        AssertRouteErrorType<FinishSpeedExceededError>(result);
    }

    // Scenario 3
    [Fact]
    public void RouteSimulate_StationTest_ReturnsSuccess()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)), // increases speed to 10 with accuracy 1
            new SimpleRail(Length.FromMetres(30)),
            new Station(Speed.FromMetresPerSecond(10), new AllMovedFixedTimeLoadStrategy(Time.FromSeconds(0)), new PassengerFlow(0, 0)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(10); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        SimulationResult.Success successResult
            = Assert.IsType<SimulationResult.Success>(result);
        Assert.Equal(successResult.Time, Time.FromSeconds(11));
    }

    // Scenario 4
    [Fact]
    public void RouteSimulate_StationTest_ReturnsSuccessStationSpeedExceeding()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)), // increases speed to 10 with accuracy 1
            new SimpleRail(Length.FromMetres(30)),
            new Station(Speed.FromMetresPerSecond(9.99), new AllMovedFixedTimeLoadStrategy(Time.FromSeconds(0)), new PassengerFlow(0, 0)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(10000); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        AssertRailErrorType<StationEnterSpeedExceededError>(result);
    }

    // Scenario 5
    [Fact]
    public void RouteSimulate_StationTest_ReturnsRouteSpeedExceeding()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)), // increases speed to 10 with accuracy 1
            new SimpleRail(Length.FromMetres(30)),
            new Station(Speed.FromMetresPerSecond(15), new AllMovedFixedTimeLoadStrategy(Time.FromSeconds(0)), new PassengerFlow(0, 0)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(9.99); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        AssertRouteErrorType<FinishSpeedExceededError>(result);
    }

    // Scenario 6
    [Fact]
    public void RouteSimulate_AccelerationThenSlowing_ReturnsSuccess()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)), // increases speed to 10 with accuracy 1
            new SimpleRail(Length.FromMetres(30)),
            new ForceRail(Length.FromMetres(14), Force.FromNewtons(-2)), // decreases speed from 10 to 6 with accuracy 1
            new Station(Speed.FromMetresPerSecond(7), new AllMovedFixedTimeLoadStrategy(Time.FromSeconds(0)), new PassengerFlow(0, 0)),
            new SimpleRail(Length.FromMetres(30)),
            new ForceRail(Length.FromMetres(18), Force.FromNewtons(2)), // decreases speed from 6 to 10 with accuracy 1
            new SimpleRail(Length.FromMetres(30)),
            new ForceRail(Length.FromMetres(9), Force.FromNewtons(-1)), // decreases speed from 10 to 9 with accuracy 1
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(9); // finish speed will be 9
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        SimulationResult.Success successResult
            = Assert.IsType<SimulationResult.Success>(result);
        Assert.Equal(Time.FromSeconds(21), successResult.Time);
    }

    // Scenario 7
    [Fact]
    public void RouteSimulate_NullSpeedOnSimpleRail_ReturnsFailure()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(9);
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        AssertRideErrorType<UnexpectedStopError>(result);
    }

    // Scenario 8
    [Fact]
    public void RouteSimulate_NegativeSpeed_ReturnsFailure()
    {
        // Arrange
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)),
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(-4)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(9);
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new PassengerTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        // Act
        SimulationResult result = route.Simulate(toyTrain, accuracy);

        // Assert
        AssertRideErrorType<UnexpectedStopError>(result);
    }
}
