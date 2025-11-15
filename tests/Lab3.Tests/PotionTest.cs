using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Potions;
using Itmo.ObjectOrientedProgramming.Lab3.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class PotionTest
{
    [Fact]
    public void AttackIncreasePotionSimpleCreature_ApplyPotion_AttackIncreased()
    {
        // Arrange
        var attackIncrease = new Attack(5);
        var potion = new AttackIncreasePotion(attackIncrease);
        var startAttack = new Attack(4);
        ICreature character = new SimpleCreature(new Health(5), startAttack);

        // Act
        character = potion.Apply(character);

        // Assert
        Assert.Equal(startAttack.IncreasedBy(attackIncrease), character.Attack);
    }

    [Fact]
    public void StaminaPotionSimpleCreature_ApplyPotion_HealthIncreased()
    {
        var healthIncrease = new Health(5);
        var potion = new StaminaPotion(healthIncrease);
        var startHealth = new Health(4);
        ICreature character = new SimpleCreature(startHealth, new Attack(1));

        // Act
        character = potion.Apply(character);

        // Assert
        Assert.Equal(startHealth.IncreasedBy(healthIncrease), character.Health);
    }

    [Fact]
    public void MagicMirrorPotionSimpleCreature_ApplyPotion_StatsChanged()
    {
        // Arrange
        var startHealth = new Health(5);
        var startAttack = new Attack(10);
        var potion = new MagicMirrorPotion();
        ICreature character = new SimpleCreature(startHealth, startAttack);

        // Act
        character = potion.Apply(character);

        // Assert
        Assert.Equal(new Attack(startHealth.Value), character.Attack);
        Assert.Equal(new Health(startAttack.Value), character.Health);
    }

    [Fact]
    public void MagicShieldPotionSimpleCreature_ApplyPotionAttackCreature_CreatureIsAlive()
    {
        // Arrange
        ICreature character = new SimpleCreature(new Health(1), new Attack(0));
        var attackingCreature = new SimpleCreature(new Health(100), new Attack(100));
        var potion = new MagicShieldPotion();

        // Act
        character = potion.Apply(character);
        attackingCreature.AttackOther(character);

        // Assert
        Assert.True(character.IsAlive);
    }
}