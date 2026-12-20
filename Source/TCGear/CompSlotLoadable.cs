using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace TCGear;

public class CompSlotLoadable : ThingComp
{
    private bool isGathering;
    private bool isInitialized;

    private List<SlotLoadable> slots = [];

    public CompProperties_SlotLoadable Props => (CompProperties_SlotLoadable)props;

    public List<SlotLoadable> Slots => slots;

    public Pawn GetPawn => parent.GetComp<CompEquippable>()?.PrimaryVerb?.CasterPawn;

    private Map GetMap => parent.Map ?? GetPawn?.Map;

    public override void PostPostMake()
    {
        base.PostPostMake();
        InitializeSlots();
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref isInitialized, "isInitialized");
        Scribe_Values.Look(ref isGathering, "isGathering");
        Scribe_Collections.Look(ref slots, "slots", LookMode.Deep);
        slots ??= [];
        if (Scribe.mode == LoadSaveMode.PostLoadInit && !isInitialized)
        {
            InitializeSlots();
        }
    }

    public override void CompTick()
    {
        base.CompTick();
        InitializeSlots();
    }

    private void InitializeSlots()
    {
        if (isInitialized)
        {
            return;
        }

        isInitialized = true;
        foreach (var slotDef in Props.slots)
        {
            slots.Add(new SlotLoadable(slotDef, parent));
        }
    }

    public bool TryLoadSlot(Thing thing)
    {
        isGathering = false;
        var slot = slots.FirstOrDefault(candidate => candidate.IsEmpty() && candidate.CanLoad(thing.def))
                   ?? slots.FirstOrDefault(candidate => candidate.CanLoad(thing.def));
        return slot != null && slot.TryLoadSlot(thing, true);
    }

    public IEnumerable<Gizmo> EquippedGizmos()
    {
        foreach (var slot in slots)
        {
            yield return new Command_Action
            {
                defaultLabel = slot.Def.label,
                defaultDesc = SlotDescription(slot),
                icon = slot.SlotOccupant?.def.uiIcon ?? Command.BGTex,
                defaultIconColor = slot.SlotOccupant?.def.graphic?.Color ?? Color.white,
                action = () => ProcessInput(slot)
            };
        }

        if (isGathering)
        {
            yield return new Command_Action
            {
                defaultLabel = "Designator_Cancel".Translate(),
                defaultDesc = "Designator_CancelDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel"),
                action = TryCancel
            };
        }
    }

    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        foreach (var gizmo in base.CompGetGizmosExtra())
        {
            yield return gizmo;
        }

        if (Props.gizmosOnEquip)
        {
            yield break;
        }

        foreach (var gizmo in EquippedGizmos())
        {
            yield return gizmo;
        }
    }

    private void ProcessInput(SlotLoadable slot)
    {
        var options = new List<FloatMenuOption>();
        var pawn = GetPawn;
        var map = GetMap;
        if (slot.IsEmpty() && !isGathering && pawn != null && map != null)
        {
            foreach (var thingDef in slot.SlottableTypes)
            {
                var item = map.listerThings.ThingsOfDef(thingDef)
                    .Find(candidate => map.reservationManager.CanReserve(pawn, candidate));
                if (item != null)
                {
                    options.Add(new FloatMenuOption("TCGear.LoadChip".Translate(item.Label),
                        () => TryGiveLoadSlotJob(pawn, item)));
                }
            }
        }

        if (!slot.IsEmpty())
        {
            options.Add(new FloatMenuOption("TCGear.UnloadChip".Translate(slot.SlotOccupant.Label), () =>
            {
                if (!slot.TryEmptySlot())
                {
                    Messages.Message("TCGear.UnloadChipFailed".Translate(), MessageTypeDefOf.RejectInput);
                }
            }));
        }

        if (options.Count == 0)
        {
            options.Add(new FloatMenuOption("No load options available.", null));
        }

        Find.WindowStack.Add(new FloatMenu(options));
    }

    private void TryGiveLoadSlotJob(Pawn pawn, Thing item)
    {
        if (pawn.Drafted)
        {
            Messages.Message($"{pawn.Label} is drafted.", MessageTypeDefOf.RejectInput);
            return;
        }

        isGathering = true;
        var job = JobMaker.MakeJob(SlotLoadableDefOf.GatherSlotItem, item);
        job.count = 1;
        pawn.jobs.TryTakeOrderedJob(job);
    }

    private void TryCancel()
    {
        var pawn = GetPawn;
        if (pawn?.CurJob?.def == SlotLoadableDefOf.GatherSlotItem)
        {
            pawn.jobs.StopAll();
        }

        isGathering = false;
    }

    private static string SlotDescription(SlotLoadable slot)
    {
        var description = slot.Def.description;
        var occupant = slot.SlotOccupant;
        if (occupant == null)
        {
            return description;
        }

        description += $"\n\nLoaded: {occupant.LabelCap}";
        var bonus = occupant.TryGetComp<CompSlottedBonus>();
        if (bonus == null)
        {
            return description;
        }

        foreach (var entry in bonus.SpecialDisplayStats())
        {
            description += $"\n  {entry.LabelCap} {entry.ValueString}";
        }

        return description;
    }
}