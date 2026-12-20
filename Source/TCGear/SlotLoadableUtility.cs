using System.Collections.Generic;
using RimWorld;
using Verse;

namespace TCGear;

internal static class SlotLoadableUtility
{
    public static List<SlotLoadable> GetSlots(this Thing thing)
    {
        return thing is ThingWithComps thingWithComps
            ? thingWithComps.GetComp<CompSlotLoadable>()?.Slots
            : null;
    }

    public static float CheckThingSlotsForStatAugment(Thing thing, StatDef stat)
    {
        var result = 0f;
        var slots = thing.GetSlots();
        if (slots == null)
        {
            return result;
        }

        foreach (var slot in slots)
        {
            if (slot.Def?.doesChangeStats == true)
            {
                result += slot.SlotOccupant?.TryGetComp<CompSlottedBonus>()?.GetStatOffset(stat) ?? 0f;
            }
        }

        return result;
    }
}