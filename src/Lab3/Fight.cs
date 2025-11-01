using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Fight
{
    private readonly Table _table1;

    private readonly Table _table2;

    public Fight(Table table1, Table table2)
    {
        _table1 = table1;
        _table2 = table2;
    }

    public FightResult Emulate()
    {
        Table attackingTable = _table1;
        Table defendingTable = _table2;
        ICreature? attackingCreature = PickAttacking(attackingTable);
        ICreature? defendingCreature = PickDefending(defendingTable);
        while (attackingCreature is not null && defendingCreature is not null)
        {
            attackingCreature.AttackOther(defendingCreature);

            (attackingTable, defendingTable) = (defendingTable, attackingTable);
            attackingCreature = PickAttacking(attackingTable);
            defendingCreature = PickDefending(defendingTable);
        }

        if (attackingCreature is not null)
        {
            return new FightResult.OneWin(attackingTable);
        }

        if (defendingCreature is not null)
        {
            return new FightResult.OneWin(defendingTable);
        }

        return new FightResult.Draw();
    }

    private ICreature? PickAttacking(Table attackingTable)
    {
        return RandomCreature(attackingTable.PossibleAttackingCreatures);
    }

    private ICreature? PickDefending(Table defendingTable)
    {
        return RandomCreature(defendingTable.PossibleAttackTargets);
    }

    private ICreature? RandomCreature(IEnumerable<ICreature> creatures)
    {
        return RandomCreature(new List<ICreature>(creatures));
    }

    private ICreature? RandomCreature(List<ICreature> creatures)
    {
        return creatures.Count == 0
            ? null
            : creatures[RandomNumberGenerator.GetInt32(0, creatures.Count)];
    }
}