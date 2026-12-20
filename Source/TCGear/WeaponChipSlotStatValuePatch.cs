using HarmonyLib;
using RimWorld;
using Verse;

namespace TCGear;

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetValue), typeof(Thing), typeof(bool), typeof(int))]
internal static class WeaponChipSlotStatValuePatch
{
    public static void Postfix(ref float __result, Thing thing, StatDef ___stat)
    {
        __result += SlotLoadableUtility.CheckThingSlotsForStatAugment(thing, ___stat);
    }
}