using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace TCGear;

public class CompSlottedBonus : ThingComp
{
    private CompProperties_SlottedBonus Props => (CompProperties_SlottedBonus)props;

    public override float GetStatOffset(StatDef stat)
    {
        var statModifiers = Props.statModifiers;
        if (statModifiers == null)
        {
            return 0f;
        }

        var offset = statModifiers.GetStatOffsetFromList(stat);
        if (stat.parts.NullOrEmpty())
        {
            return offset;
        }

        var request = StatRequest.For(parent);
        foreach (var part in stat.parts)
        {
            part.TransformValue(request, ref offset);
        }

        return offset;
    }

    public override IEnumerable<StatDrawEntry> SpecialDisplayStats()
    {
        if (Props.statModifiers == null)
        {
            yield break;
        }

        var request = StatRequest.For(parent);
        foreach (var stat in Props.statModifiers.Where(modifier => modifier.stat != null)
                     .Select(modifier => modifier.stat))
        {
            yield return new StatDrawEntry(SlotLoadableDefOf.SlotLoadable, stat,
                stat.Worker.GetValue(request), request, ToStringNumberSense.Offset);
        }
    }
}