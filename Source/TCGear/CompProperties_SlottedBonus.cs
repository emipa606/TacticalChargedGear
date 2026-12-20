using System.Collections.Generic;
using RimWorld;
using Verse;

namespace TCGear;

public class CompProperties_SlottedBonus : CompProperties
{
    public List<StatModifier> statModifiers;

    public CompProperties_SlottedBonus()
    {
        compClass = typeof(CompSlottedBonus);
    }
}