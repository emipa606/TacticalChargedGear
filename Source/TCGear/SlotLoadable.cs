using System.Collections.Generic;
using System.Linq;
using Verse;

namespace TCGear;

public class SlotLoadable : Thing, IThingHolder
{
    private Thing owner;

    private ThingOwner<Thing> slot;

    public SlotLoadable()
    {
    }

    public SlotLoadable(SlotLoadableDef slotDef, Thing slotOwner)
    {
        def = slotDef;
        owner = slotOwner;
        ThingIDMaker.GiveIDTo(this);
        slot = new ThingOwner<Thing>(this, false);
    }

    public SlotLoadableDef Def => def as SlotLoadableDef;

    public Thing SlotOccupant => slot?.FirstOrDefault();

    public List<ThingDef> SlottableTypes => Def?.slottableThingDefs ?? [];

    private Pawn Holder
    {
        get
        {
            var pawn = ParentComp?.GetPawn;
            return pawn is { Spawned: true } ? pawn : null;
        }
    }

    private CompSlotLoadable ParentComp
    {
        get
        {
            if (field == null && owner is ThingWithComps thingWithComps)
            {
                field = thingWithComps.GetComp<CompSlotLoadable>();
            }

            return field;
        }
    }

    private Map ParentMap => Holder?.Map ?? owner?.Map;

    private IntVec3 ParentLoc
    {
        get
        {
            if (Holder is { } holder)
            {
                return holder.Position;
            }

            return owner?.Position ?? IntVec3.Invalid;
        }
    }

    public void GetChildHolders(List<IThingHolder> outChildren)
    {
        ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, slot);
    }

    public ThingOwner GetDirectlyHeldThings()
    {
        return slot;
    }

    public bool IsEmpty()
    {
        return SlotOccupant == null;
    }

    public bool CanLoad(ThingDef thingDef)
    {
        return SlottableTypes.Contains(thingDef);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        if (Scribe.mode == LoadSaveMode.Saving && thingIDNumber == -1)
        {
            ThingIDMaker.GiveIDTo(this);
        }

        Scribe_Deep.Look(ref slot, "slot", this);
        Scribe_References.Look(ref owner, "owner");
        slot ??= new ThingOwner<Thing>(this, false);
    }

    public Map GetMap()
    {
        return ParentMap;
    }

    public ThingOwner GetInnerContainer()
    {
        return slot;
    }

    public IntVec3 GetPosition()
    {
        return ParentLoc;
    }

    public bool TryLoadSlot(Thing thingToLoad, bool emptyIfFilled = false)
    {
        if (thingToLoad == null || !CanLoad(thingToLoad.def))
        {
            return false;
        }

        if (SlotOccupant != null && (!emptyIfFilled || !TryEmptySlot()))
        {
            return false;
        }

        if (!slot.CanAcceptAnyOf(thingToLoad, false))
        {
            return false;
        }

        if (thingToLoad.Spawned)
        {
            var map = thingToLoad.Map;
            var position = thingToLoad.Position;
            var chip = thingToLoad.SplitOff(1);
            if (slot.TryAdd(chip, false))
            {
                return true;
            }

            if (!GenPlace.TryPlaceThing(chip, position, map, ThingPlaceMode.Near))
            {
                Log.Error($"[TCGear] Could not restore {chip} after failing to load it into {owner}.");
            }

            return false;
        }

        if (thingToLoad.holdingOwner != null)
        {
            return thingToLoad.holdingOwner.TryTransferToContainer(thingToLoad, slot, 1, false) == 1;
        }

        return slot.TryAdd(thingToLoad, 1, false) == 1;
    }

    public bool TryEmptySlot()
    {
        if (slot.Count == 0)
        {
            return true;
        }

        var map = ParentMap;
        var position = ParentLoc;
        if (map == null || !position.IsValid)
        {
            return false;
        }

        // Older versions could put a still-spawned chip into the slot container.
        foreach (var chip in slot)
        {
            if (chip.Spawned)
            {
                chip.DeSpawn();
            }
        }

        return slot.TryDropAll(position, map, ThingPlaceMode.Near);
    }
}