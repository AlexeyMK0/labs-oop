using Itmo.ObjectOrientedProgramming.Lab3.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class CreatureTest
{
    [Fact]
    public void SimpleCreature_KillCreature_CreatureIsNotAlive()
    {
        // Arrange
        var creature = new SimpleCreature(new Health(1), new Attack(1));
        var attackOnCreature = new Attack(2);

        // Act
        creature.ReceiveAttack(attackOnCreature);

        // Assert
        Assert.False(creature.IsAlive);
    }

    [Fact]
    public void AttackEqualsToHealth_AttackCreature_CreatureIsNotAlive()
    {
        // Arrange
        var creature = new SimpleCreature(new Health(1), new Attack(1));
        var attackOnCreature = new Attack(1);

        // Act
        creature.ReceiveAttack(attackOnCreature);

        // Assert
        Assert.False(creature.IsAlive);
    }

    [Fact]
    public void SimpleCreature_AttackCreature_CreatureIsAlive()
    {
        // Arrange
        var creature = new SimpleCreature(new Health(2), new Attack(2));
        var attackOnCreature = new Attack(1);

        // Act
        creature.ReceiveAttack(attackOnCreature);

        // Assert
        Assert.True(creature.IsAlive);
    }
}