using RimWorld;
using Verse;

namespace TCGear;

[DefOf]
public static class SlotLoadableDefOf
{
    public static JobDef GatherSlotItem;

    public static StatCategoryDef SlotLoadable;

    static SlotLoadableDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(SlotLoadableDefOf));
    }
}