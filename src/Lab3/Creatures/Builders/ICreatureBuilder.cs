namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

public interface ICreatureBuilder
{
    ICreatureBuilder WithHealth(Health health);

    ICreatureBuilder WithAttack(Attack attack);

    ICreature Build();
}