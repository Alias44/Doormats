using RimWorld;
using Verse;

namespace SyrDoormats;

public class CompFilthDropper : CompPseudoTrap
{
	/// <summary>
	/// Logic checks for if a given animal pawn can us doormats
	/// </summary>
	public static bool AnimalCanUseDoormat(Pawn pawn)
	{

#if RELEASE_1_5
	return DoormatsSettings.allowAnimals && pawn.RaceProps.Animal && pawn.Faction.IsPlayerSafe() && CompareTrainabilityDef(pawn.RaceProps?.trainability, DoormatsSettings.RequiredIntelligence);
#else
		return DoormatsSettings.allowAnimals && pawn.IsAnimal && pawn.Faction.IsPlayerSafe() && DoormatUtility.CompareTrainabilityDef(TrainableUtility.GetTrainability(pawn), DoormatsSettings.RequiredIntelligence);
#endif
	}
	
	public static HashSet<JobDef> priorityJobs = [JobDefOf.Flee, JobDefOf.FleeAndCower, JobDefOf.TendPatient];
	
	public override bool PawnCanUse(Pawn pawn)
	{
		// Reject hostile and flying pawns
		if (pawn.HostileTo(Faction.OfPlayer) || pawn.InAggroMentalState || pawn.Flying) return false;
		
		// Reject animals unless enabled
		if (pawn.AnimalOrWildMan() && !AnimalCanUseDoormat(pawn)) return false;
		
		// Skip if setting is enabled and they don't have any dirt
		if (DoormatsSettings.slowdownIfDirty && pawn.filth.CarriedFilthListForReading.NullOrEmpty()) return false;
		
		// Reject drafted or substantially bleeding
		if (pawn.Drafted || pawn.health.hediffSet.BleedRateTotal > 0.01) return false;

		// null safety
		if (pawn.CurJob == null || pawn.CurJobDef == null) return false;
		
		// Reject when the current task is more important
		return !(priorityJobs.Contains(pawn.CurJobDef) || pawn.CurJobDef.driverClass == typeof(JobDriver_TakeToBed));
	}

	protected override void OccupiedAction(Pawn pawn)
	{
		var carriedFilth = (List<Filth>)(carriedFilthList.GetValue(pawn.filth) ??
		                                 throw new NullReferenceException("Attempted to get value of pawn.filth and got null"));

		foreach (var filth in carriedFilth.ToList())
		{
			for (var i = filth.thickness - 1; i >= 0; i--)
			{
				drop.Invoke(pawn.filth, [filth]);
			}
		}
		
		// In case terrain (like packed dirt) will not accept filth or the cell has reached max filth thickness, clear the list anyway  
		if (!carriedFilth.NullOrEmpty())
		{
			carriedFilthList.SetValue(pawn.filth, new List<Filth>());
		}
	}
}