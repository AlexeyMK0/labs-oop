using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;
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
        Table t1 = tableBuilder.Build();
        Table t2 = t1.Clone();
        var fight = new Fight(t1, t2);

        // Act
        FightResult result = fight.Emulate();

        // Assert
        FightResult.OneWin winResult = Assert.IsType<FightResult.OneWin>(result);
        Assert.Equal(t1, winResult.WinnerTable);
    }

    [Fact]
    public void SeveralCreaturesFight_EmulateFight_FirstWins()
    {
        // Arrange
        var tableBuilder1 = new LimitedCreaturesTableBuilder(10);
        tableBuilder1.AddCreature(new SimpleCreature(new Health(1000), new Attack(1000)));
        tableBuilder1.AddCreature(new SimpleCreature(new Health(1000), new Attack(1000)));
        tableBuilder1.AddCreature(new SimpleCreature(new Health(1000), new Attack(1000)));
        tableBuilder1.AddCreature(new SimpleCreature(new Health(1000), new Attack(1000)));
        tableBuilder1.AddCreature(new SimpleCreature(new Health(1000), new Attack(1000)));
        Table strongTable = tableBuilder1.Build();
        var tableBuilder2 = new LimitedCreaturesTableBuilder(10);
        tableBuilder2.AddCreature(new SimpleCreature(new Health(10), new Attack(10)));
        tableBuilder2.AddCreature(new SimpleCreature(new Health(5), new Attack(5)));
        Table weakTable = tableBuilder2.Build();
        var unfairFight = new Fight(strongTable, weakTable);

        // Act
        FightResult result = unfairFight.Emulate();

        // Assert
        FightResult.OneWin winResult = Assert.IsType<FightResult.OneWin>(result);
        Assert.Equal(winResult.WinnerTable, strongTable);
    }

    [Fact]
    public void EmptyTables_EmulateFight_Draw()
    {
        // Arrange
        var tableBuilder1 = new LimitedCreaturesTableBuilder(10);
        Table t1 = tableBuilder1.Build();
        Table t2 = t1.Clone();
        var fight = new Fight(t1, t2);

        // Act
        FightResult result = fight.Emulate();

        // Assert
        Assert.IsType<FightResult.Draw>(result);
    }

    [Fact]
    public void OneTableIsEmpty_EmulateFight_OneWin()
    {
        // Arrange
        var tableBuilder = new LimitedCreaturesTableBuilder(1);
        Table emptyTable = tableBuilder.Build();
        tableBuilder.AddCreature(new MimicChess(new Health(5), new Attack(5)));
        Table table = tableBuilder.Build();
        var fight = new Fight(emptyTable, table);

        // Act
        FightResult result = fight.Emulate();

        // Assert
        FightResult.OneWin winResult = Assert.IsType<FightResult.OneWin>(result);
        Assert.Equal(table, winResult.WinnerTable);
    }

    [Fact]
    public void EmptyTableAndTableWithZeroAttack_EmulateFight_Draw()
    {
        // Arrange
        var tableBuilder = new LimitedCreaturesTableBuilder(10);
        Table emptyTable = tableBuilder.Build();
        tableBuilder.AddCreature(new SimpleCreature(new Health(100), new Attack(0)));
        Table zeroAttackTable = tableBuilder.Build();
        var fight = new Fight(emptyTable, zeroAttackTable);

        // Act
        FightResult result = fight.Emulate();

        // Assert
        Assert.IsType<FightResult.Draw>(result);
    }
}