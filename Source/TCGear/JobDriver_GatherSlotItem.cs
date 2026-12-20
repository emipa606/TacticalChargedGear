using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace TCGear;

public class JobDriver_GatherSlotItem : JobDriver
{
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        yield return Toils_Reserve.Reserve(TargetIndex.A);

        var goToItem = new Toil
        {
            initAction = () => pawn.pather.StartPath(TargetThingA, PathEndMode.ClosestTouch),
            defaultCompleteMode = ToilCompleteMode.PatherArrival
        };
        goToItem.FailOnDespawnedNullOrForbidden(TargetIndex.A);
        yield return goToItem;

        yield return new Toil
        {
            initAction = LoadChip,
            defaultCompleteMode = ToilCompleteMode.Instant
        };
    }

    private void LoadChip()
    {
        var item = job.targetA.Thing;
        if (item == null || pawn.equipment?.Primary is not { } weapon ||
            weapon.GetComp<CompSlotLoadable>() is not { } slots)
        {
            return;
        }

        var chip = item.def.stackLimit > 1 && item.stackCount > 1 ? item.SplitOff(1) : item;
        if (!slots.TryLoadSlot(chip) && !chip.Spawned && chip.holdingOwner == null)
        {
            GenPlace.TryPlaceThing(chip, pawn.Position, pawn.Map, ThingPlaceMode.Near);
        }
    }
}