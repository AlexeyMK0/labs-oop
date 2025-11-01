using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class FightTest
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
    public void TwoTables_OneCreature_FirstWins()
    {
        // Arrange
        var tableBuilder = new LimitedCreaturesTableBuilder(1);
        tableBuilder.AddCreature(new SimpleCreature(new Health(3), new Attack(5)));

        // Act
        Table t1 = tableBuilder.Build();
        Table t2 = tableBuilder.Build();

        // Assert
        Assert.Throws<ArgumentException>(() =>
            tableBuilder.AddCreature(new SimpleCreature(new Health(5), new Attack(5))));
    }
}