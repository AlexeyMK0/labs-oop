using Itmo.ObjectOrientedProgramming.Lab3.Potions;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;
using Itmo.ObjectOrientedProgramming.Lab3.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TableTest
{
    [Fact]
    public void LimitedTableBuilder_LimitExceeded_ThrowsError()
    {
        // Arrange
        var tableBuilder = new LimitedCreaturesTableBuilder(2);

        // Act
        tableBuilder.AddCreature(new SimpleCreature(new Health(5), new Attack(5)));
        tableBuilder.AddCreature(new SimpleCreature(new Health(5), new Attack(5)));

        // Assert
        Assert.Throws<ArgumentException>(() =>
            tableBuilder.AddCreature(new SimpleCreature(new Health(5), new Attack(5))));
    }

    [Fact]
    public void TableWithCreature_CloneTable_DifferentCreatures()
    {
        // Arrange
        var tableBuilder = new LimitedCreaturesTableBuilder(1);
        var creature = new SimpleCreature(new Health(5), new Attack(5));
        tableBuilder.AddCreature(creature);
        Table table = tableBuilder.Build();

        // Act
        Table clone = table.Clone();

        // Assert
        Assert.NotEqual(creature, clone.TryGetAttackingCreature());
    }

    [Fact]
    public void TableWithCreature_ApplyPotion_AttackChanged()
    {
        // Arrange
        var attackIncrease = new Attack(5);
        var potion = new AttackIncreasePotion(attackIncrease);
        var startAttack = new Attack(4);
        var character = new SimpleCreature(new Health(5), startAttack);
        var tableBuilder = new LimitedCreaturesTableBuilder(1);
        tableBuilder.AddCreature(character);
        Table table = tableBuilder.Build();

        // Act
        table.ApplyPotion(potion, character);

        // Assert
        Assert.Equal(startAttack.IncreasedBy(attackIncrease), table.TryGetAttackingCreature()?.Attack);
    }
}