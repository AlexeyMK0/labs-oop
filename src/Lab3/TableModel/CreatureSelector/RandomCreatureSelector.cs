using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.CreatureSelector;

public class RandomCreatureSelector : ICreatureSelector
{
    public ICreature? SelectCreature(IEnumerable<ICreature> creatures)
    {
        var possibleCreatures = creatures.ToList();
        if (possibleCreatures.Count == 0)
            return null;

        return possibleCreatures[RandomNumberGenerator.GetInt32(0, possibleCreatures.Count)];
    }
}