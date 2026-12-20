# GitHub Copilot Instructions for Tactical Charged Gear (Continued) RimWorld Mod

## Mod Overview and Purpose

**Tactical Charged Gear (Continued)** is a RimWorld mod that introduces advanced computerized charged weaponry, armor, and turrets known as Tactical Charged (TC) Gear. Designed for late-game use, these items represent Spacer to Ultra-tech level equipment, providing enhanced functionality and capabilities compared to vanilla RimWorld items.

## Key Features and Systems

### Chips
- **Control Chip**: Base ingredient for TC Gear to provide their capability.
- **Aim Chip**: Enhances aiming for ranged weapons.
- **Boost Chip**: Enhances operation speed for ranged weapons.
- **Power Chip**: Overclocks melee weapons.
- **Specialization Chips**: Includes Reflex, Hunter, Heatsink, and Dodge chips, each providing specific tactical benefits.

### Workbenches and Construction
- **Dedicated Workbench**: For crafting TC Gear items.
- **Chip Production Table**: Supported by a new toolbox, providing components for TC Gear.

### Armor and Weapons
- **Power Armor**: Slightly less protective but with improved movement and melee weapon capabilities.
- **Advanced Weaponry**: Ranged and melee weapons with enhanced stats and slottable chips.
- **Mini Turrets and Mortars**: Enhanced versions of vanilla turrets and mortars with new shell types.

### Research and Compatibility
- **Research Techs**: Added in a new tab after the Charged Shot tech.
- **Compatibility**: Designed to be compatible with other mods, including Rimatomics, Ground Turret Mod, JetPack, Multiplayer, and VFE.

## Coding Patterns and Conventions

### C# Coding Standards
- **HarmonyPatching.cs**: Utilizes Harmony for patching vanilla methods.
- **ApparelUtility_CanWearTogether.cs**: Postfix patches to manage apparel compatibility.
- **Gizmo_EnergyPelShieldStatus.cs**: Custom Gizmos for displaying energy shield status.

### XML Integration
- **Defs_CGear_Categories.xml**: Defines new categories for TC Gear items.
- **Defs_TCGrenadeMortar.xml**: Defines new turret and mortar definitions.
- **Recipes_CGearTable.xml**: Recipes for crafting TC Gear items.
- **Defs_TCGrenadeMortarAmmo.xml**: Defines new ammo types for mortars.

## Harmony Patching

Harmony is used extensively in this mod to patch vanilla RimWorld methods. Key patches include:
- Modifying weapon and armor behavior.
- Adjusting research and construction processes.
- Enhancing UI elements and gizmos.

### Example Patch
csharp
using HarmonyLib;
using RimWorld;
using Verse;

namespace TacticalChargedGear
{
    [HarmonyPatch(typeof(ApparelUtility), nameof(ApparelUtility.CanWearTogether))]
    public static class ApparelUtility_CanWearTogether
    {
        public static void Postfix(ref bool __result, Apparel first, Apparel second)
        {
            // Custom logic to allow certain TC Gear apparel to be worn together
            if (first is PelShieldApparel && second is PelShieldApparel)
            {
                __result = true;
            }
        }
    }
}


## Suggestions for Copilot

1. **Mod Structure**: Ensure that Copilot suggests organizing the mod files and directories based on functionality (e.g., `Defs`, `Source`, `Textures`).
2. **XML Defs**: When suggesting new XML definitions, make sure they align with existing categories and include necessary attributes (e.g., `defName`, `label`, `description`).
3. **Harmony Patches**: Provide examples of Harmony patches for modifying vanilla behavior, ensuring they are correctly applied and do not disrupt existing functionality.
4. **Chip System**: When suggesting new chips or enhancing existing ones, ensure they follow the mod's tier system and provide clear benefits.
5. **Compatibility**: Suggest checks for compatibility with other mods, especially those that use similar systems (e.g., `JecsTools`).

## Additional Considerations

- **Testing**: Ensure that Copilot suggests thorough testing of new features, including balancing and performance optimization.
- **Documentation**: Provide clear comments and documentation for patches and new features to maintain mod readability and ease of maintenance.

By following these guidelines, developers can leverage GitHub Copilot effectively to enhance the Tactical Charged Gear (Continued) mod, ensuring it remains a balanced and enjoyable addition to the RimWorld experience.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

