using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace TCGear;

[HarmonyPatch(typeof(Pawn_EquipmentTracker), nameof(Pawn_EquipmentTracker.GetGizmos))]
internal static class WeaponChipSlotEquipmentGizmosPatch
{
    public static void Postfix(Pawn_EquipmentTracker __instance, ref IEnumerable<Gizmo> __result)
    {
        if (__instance.pawn.Faction != Faction.OfPlayer)
        {
            return;
        }

        var slotComp = __instance.Primary?.GetComp<CompSlotLoadable>();
        if (slotComp?.Props.gizmosOnEquip == true)
        {
            __result = __result.Concat(slotComp.EquippedGizmos());
        }
    }
}