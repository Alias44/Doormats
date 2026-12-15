using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SyrDoormats;

public abstract class CompPseudoTrap : ThingComp
{
	protected HashSet<Pawn> touchingPawns = [];

	public override void PostExposeData()
	{
		Scribe_Collections.Look(ref touchingPawns, "testees", LookMode.Reference);
		if (Scribe.mode == LoadSaveMode.PostLoadInit && touchingPawns.RemoveWhere((Pawn x) => x == null) != 0)
		{
			Log.Error("Removed null pawns from touchingPawns.");
		}
	}

	public abstract bool PawnCanUse(Pawn pawn);

	protected static readonly FieldInfo carriedFilthList = AccessTools.Field(typeof(Pawn_FilthTracker), "carriedFilth");
	protected static readonly MethodInfo drop = AccessTools.Method(typeof(Pawn_FilthTracker), "DropCarriedFilth");

	protected abstract void OccupiedAction(Pawn pawn);

	protected virtual bool ShouldTick => parent.Spawned; 
	
	/// <summary>
	/// Actions for the doormat to execute every game tick. Loosely based off of <see cref="Building_Trap.Tick()"/>
	/// note: def tickerType cannot be Never
	/// </summary>
	public override void CompTick()
	{
		base.CompTick();
		if(ShouldTick)
		{
			var pawnList = base.parent.OccupiedRect()
				.SelectMany(c => c.GetThingList(parent.Map))
				.Where(t => t is Pawn pawn && PawnCanUse(pawn) && !touchingPawns.Contains(pawn))
				.Select(t => (Pawn)t);
			
			foreach (var pawn in pawnList)
			{
				touchingPawns.Add(pawn);
				OccupiedAction(pawn);
			}
			
			// Prevents re-cleaning the same pawn multiple times as they move over the doormat 
			touchingPawns.RemoveWhere(pawn2 => pawn2 == null || !pawn2.Spawned || pawn2.Flying || !base.parent.OccupiedRect().Contains(pawn2.Position));
		}
	}
}