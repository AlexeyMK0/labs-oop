using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Potions;

public class MagicShieldPotion : IPotion
{
    public ICreature Apply(ICreature creature)
    {
        return new MagicShieldModifier(creature);
    }
}