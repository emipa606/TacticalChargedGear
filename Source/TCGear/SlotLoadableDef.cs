using System.Collections.Generic;
using Verse;

namespace TCGear;

public class SlotLoadableDef : ThingDef
{
    public bool doesChangeStats;
    public List<ThingDef> slottableThingDefs;
}