using System.Reflection;
using HarmonyLib;
using Verse;

namespace TCGear;

[StaticConstructorOnStartup]
internal static class WeaponChipSlotPatches
{
    static WeaponChipSlotPatches()
    {
        new Harmony("rimworld.pelador.tcgear.weaponslots").PatchAll(Assembly.GetExecutingAssembly());
    }
}