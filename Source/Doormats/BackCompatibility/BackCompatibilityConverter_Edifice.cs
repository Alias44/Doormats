using RimWorld;
using System.Xml;
using Verse;

namespace SyrDoormats;

/// <summary>
/// As part of the 1.7 changes, I set the isEdifice field to true (PathWalkCostFor requires it), this prevents doormats
/// from occupying the same cell as doors, walls, and other solid objects which is a deviation in functionality. This converter
/// moves minified mats if they happen to be parked in doorways 
/// </summary>
public class BackCompatibilityConverter_Edifice : BackCompatibilityConverter
{
	public override bool AppliesToVersion(int majorVer, int minorVer) => majorVer == 1 && minorVer <= 7;

	public override string? BackCompatibleDefName(Type defType, string defName, bool forDefInjections = false, XmlNode? node = null)
	{
		if (defType == typeof(ThingDef) && defName.Contains("DoorMat"))
		{
			return defName.Replace("DoorMat", "Doormat");
		}

		return null;
	}

	public override Type? GetBackCompatibleType(Type baseType, string providedClassName, XmlNode node)
	{
		return null;
	}

	private static HashSet<Building_Doormat> mats = [];
	public override void PostExposeData(object obj)
	{
		// Only bother on the last loading pass
		if (Scribe.mode != LoadSaveMode.PostLoadInit)
			return;

		// make a list of all doormats
		if (obj is Building_Doormat doormat) 
		{
			mats.Add(doormat);
		}

		return;
	}

	/// <summary>
	/// Moving doormats must be done during post load, since the Map object won't be populated earlier, and it'd be much
	/// more difficult to tell Spawned mats from minified ones.  
	/// </summary>
	public override void PostLoadSavegame(string loadingVersion)
	{
		// Filter down to the doormats that aren't spawned (ie minified)
		var m = mats.Where(d => !d.Spawned);
		
		foreach (var doormat in m)
		{
			var things = doormat.MapHeld.thingGrid?.ThingsAt(doormat.Position).ToList();
			// Skip the doormat if the there isn't anything at that position, there is only the doormat, or if the item is on a shelf
			// (This should prevent randomly teleporting already minified doormats on load)
			if (things == null || things.Count == 1 || things.Any(thing => thing is Building { MaxItemsInCell: > 1 }))
			{
				continue;
			}

			// Find a new empty cell and the doormat to that location
			if (RCellFinder.TryFindRandomClearCellsNear(doormat.Position, 1, doormat.MapHeld, out var cells, 1, 5))
			{
				doormat.SpawnedParentOrMe.Position = cells.First();
			}
		}
	}
}