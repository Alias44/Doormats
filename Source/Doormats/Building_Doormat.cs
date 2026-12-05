using RimWorld;
using Verse;
using System.Reflection;
using HarmonyLib;

namespace SyrDoormats;

/// <summary>
/// Doormat Thing code, modeled after a vanilla trap but always fires and won't cause a diplomatic incident when it does.  
/// </summary>
/// <seealso cref="RimWorld.Building_Trap"/>
public class Building_Doormat : Building, IPathFindCostProvider
{
	public override void DrawGUIOverlay()
	{
		return;
	}

	public CellRect GetOccupiedRect()
	{
		return this.OccupiedRect();
	}

	/// <summary>
	/// Pathing cost for moving over the doormat, setting this to 0 prevents pawns from avoiding doormats
	/// </summary>
	public ushort PathFindCostFor(Pawn pawn)
	{
		return 0;
	}

	/// <summary>
	/// Actual walk cost for moving over the doormat.
	/// note: def isEdifice must be true
	/// </summary>
	public override ushort PathWalkCostFor(Pawn p)
	{
		if (this.GetComp<CompFilthDropper>().PawnCanUse(p))
		{
			return DoormatsSettings.slowdown;
		}

		return base.PathWalkCostFor(p);
	}
}