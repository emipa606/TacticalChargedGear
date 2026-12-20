using HarmonyLib;
using RimWorld;
using Verse;

namespace TCGear;

[HarmonyPatch(typeof(StatWorker), "StatOffsetFromGear")]
internal static class WeaponChipSlotGearOffsetPatch
{
    public static void Postfix(ref float __result, Thing gear, StatDef stat)
    {
        __result += SlotLoadableUtility.CheckThingSlotsForStatAugment(gear, stat);
    }
}