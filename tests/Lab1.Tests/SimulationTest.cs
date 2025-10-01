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
        return Assert.IsType<T>(
            Assert.IsType<SimulationResult.Failure>(result).Reason);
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
    public void ForceSimpleSuccessTest()
    {
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(10); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        SimulationResult.Success successResult
            = Assert.IsType<SimulationResult.Success>(result);
        Assert.Equal(successResult.Time, Time.FromSeconds(8));
    }

    // Scenario 2
    [Fact]
    public void MaxFinishSpeedExceededTest()
    {
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)),
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(5); // finish speed will be 10
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        SimulationResult.Failure failureResult
            = Assert.IsType<SimulationResult.Failure>(result);
        AssertRouteErrorType<FinishSpeedExceededError>(failureResult);
    }

    // Scenario 3
    [Fact]
    public void StationSucessTest()
    {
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
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        SimulationResult.Success successResult
            = Assert.IsType<SimulationResult.Success>(result);
        Assert.Equal(successResult.Time, Time.FromSeconds(11));
    }

    // Scenario 4
    [Fact]
    public void StationSpeedExceedingTest()
    {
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
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        AssertRailErrorType<StationEnterSpeedExceededError>(result);
        SimulationResult.Failure failureResult
            = Assert.IsType<SimulationResult.Failure>(result);
    }

    // Scenario 5
    [Fact]
    public void StationSuccessRouteSpeedExceedingTest()
    {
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
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        SimulationResult.Failure successResult
            = Assert.IsType<SimulationResult.Failure>(result);
    }

    // Scenario 6
    [Fact]
    public void AccelerationThenSlowingTest()
    {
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
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        SimulationResult.Success successResult
            = Assert.IsType<SimulationResult.Success>(result);
        Assert.Equal(Time.FromSeconds(21), successResult.Time);
    }

    // Scenario 7
    [Fact]
    public void NullSpeedOnSimpleRailTest()
    {
        var railList = new List<IRail>()
        {
            new SimpleRail(Length.FromMetres(30)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(9);
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        SimulationResult.Failure failureResult
            = Assert.IsType<SimulationResult.Failure>(result);
    }

    // Scenario 8
    [Fact]
    public void MinusSpeedTest()
    {
        var railList = new List<IRail>()
        {
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(2)),
            new ForceRail(Length.FromMetres(30), Force.FromNewtons(-4)),
        };
        var maxFinishSpeed = Speed.FromMetresPerSecond(9);
        var route = new Route(maxFinishSpeed, railList);
        var accuracy = Time.FromSeconds(1);
        var toyTrain = new SimpleTrain(
            Force.FromNewtons(100),
            Mass.FromKilograms(1));

        SimulationResult result = route.Simulate(toyTrain, accuracy);

        AssertRideErrorType<UnexpectedStopError>(result);
    }
}