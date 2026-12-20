using RimWorld;
using Verse;
using Verse.AI;

namespace TCGear;

public class FloatMenuOptionProvider_WeaponChipSlot : FloatMenuOptionProvider
{
    protected override bool Drafted => false;

    protected override bool Undrafted => true;

    protected override bool Multiselect => false;

    protected override bool AppliesInt(FloatMenuContext context)
    {
        return context.FirstSelectedPawn?.RaceProps.Humanlike == true &&
               context.FirstSelectedPawn.equipment?.Primary != null;
    }

    protected override FloatMenuOption GetSingleOptionFor(Thing clickedThing, FloatMenuContext context)
    {
        var pawn = context.FirstSelectedPawn;
        var slots = pawn.equipment.Primary.GetSlots();
        if (clickedThing is not ThingWithComps chip || chip.GetComp<CompSlottedBonus>() == null ||
            slots.NullOrEmpty() || !slots.Any(slot => slot.CanLoad(clickedThing.def)))
        {
            return null;
        }

        var label = clickedThing.Label;
        if (!pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
        {
            return new FloatMenuOption(
                "CannotEquip".Translate(label) + " (" + "Incapable".Translate() + ")", null);
        }

        if (!pawn.CanReach(clickedThing, PathEndMode.ClosestTouch, Danger.Deadly))
        {
            return new FloatMenuOption(
                "CannotEquip".Translate(label) + " (" + "NoPath".Translate() + ")", null);
        }

        if (!pawn.CanReserve(clickedThing))
        {
            return new FloatMenuOption("CannotEquip".Translate(label) + " (" + "Reserved".Translate() + ")", null);
        }

        return new FloatMenuOption("Equip".Translate(label), () =>
        {
            clickedThing.SetForbidden(false);
            pawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(SlotLoadableDefOf.GatherSlotItem, clickedThing));
            FleckMaker.Static(clickedThing.DrawPos, clickedThing.Map, FleckDefOf.FeedbackEquip);
        }, MenuOptionPriority.High);
    }
}