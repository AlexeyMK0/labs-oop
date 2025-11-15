using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class CreatureTypesTest
{
    [Fact]
    public void CombatAnalyst_Attack_AttackIsIncreased()
    {
        // Arrange
        var attackIncrease = new Attack(1);
        ICreature combatAnalyst = new CombatAnalystBuilderFactory(attackIncrease).CreateBuilder().Build();
        Attack startAttack = combatAnalyst.Attack;
        var simpleCreature = new SimpleCreature(new Health(1), new Attack(1));

        // Act
        combatAnalyst.AttackOther(simpleCreature);

        // Assert
        Assert.Equal(combatAnalyst.Attack, startAttack.IncreasedBy(attackIncrease));
    }

    [Fact]
    public void MimicChess_Attack_StealsStats()
    {
        // Arrange
        ICreature mimicChess = new MimicChessBuilderFactory().CreateBuilder().Build();
        var startAttack = new Attack(5);
        var startHealth = new Health(5);
        var simpleCreature = new SimpleCreature(startHealth, startAttack);

        // Act
        mimicChess.AttackOther(simpleCreature);

        // Assert
        Assert.Equal(mimicChess.Health, startHealth);
        Assert.Equal(mimicChess.Attack, startAttack);
    }

    [Fact]
    public void UndyingNightmare_IsAttacked_Reborn()
    {
        // Arrange
        var rebornHealth = new Health(5);
        ICreature undyingNightmare = new UndyingNightmareBuilderFactory(rebornHealth).CreateBuilder().Build();
        var startAttack = new Attack(100);
        var startHealth = new Health(5);
        var simpleCreature = new SimpleCreature(startHealth, startAttack);

        // Act
        simpleCreature.AttackOther(undyingNightmare);

        // Assert
        Assert.True(undyingNightmare.IsAlive);
        Assert.Equal(undyingNightmare.Health, rebornHealth);
    }

    [Fact]
    public void ViciousWarrior_IsAttacked_AttackIsDoubled()
    {
        // Arrange
        ICreature viciousWarrior = new ViciousWarriorBuilderFactory().CreateBuilder()
            .WithHealth(new Health(100)).WithAttack(new Attack(5)).Build();
        Attack startWarriorAttack = viciousWarrior.Attack;
        var simpleCreature = new SimpleCreature(new Health(5), new Attack(1));

        // Act
        simpleCreature.AttackOther(viciousWarrior);

        // Assert
        Assert.Equal(startWarriorAttack.MultipliedBy(2), viciousWarrior.Attack);
    }

    [Fact]
    public void AmuletMaster_IsAttacked_ShieldWorked()
    {
        // Arrange
        ICreature amuletMaster = new AmuletMasterBuilderFactory().CreateBuilder()
            .WithHealth(new Health(1)).Build();
        Health startMasterHealth = amuletMaster.Health;
        var simpleCreature = new SimpleCreature(new Health(5), new Attack(100));

        // Act
        simpleCreature.AttackOther(amuletMaster);

        // Assert
        Assert.True(amuletMaster.IsAlive);
        Assert.Equal(startMasterHealth, amuletMaster.Health);
    }

    [Fact]
    public void AmuletMaster_Attacks_AttacksTwice()
    {
        // Arrange
        ICreature amuletMaster = new AmuletMasterBuilderFactory().CreateBuilder().Build();
        Attack startMasterAttack = amuletMaster.Attack;
        var startCreatureHealth = new Health(100);
        var simpleCreature = new SimpleCreature(startCreatureHealth, new Attack(100));

        // Act
        amuletMaster.AttackOther(simpleCreature);

        // Assert
        Assert.Equal(startCreatureHealth.ReceiveAttack(startMasterAttack.MultipliedBy(2)), simpleCreature.Health);
    }
}