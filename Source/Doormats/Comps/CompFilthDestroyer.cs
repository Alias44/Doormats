using RimWorld;
using Verse;

namespace SyrDoormats;

public class CompFilthDestroyer : CompPseudoTrap
{
	public override bool PawnCanUse(Pawn pawn)
	{
		return pawn.filth != null;
	}

	protected override void OccupiedAction(Pawn pawn)
	{
		var carriedFilth = (List<Filth>)(carriedFilthList.GetValue(pawn.filth) ??
		                                 throw new NullReferenceException("Attempted to get value of pawn.filth and got null"));

		 carriedFilth.Clear();
	}

	protected override bool ShouldTick => base.ShouldTick && ((Building_CleanGate)parent).BarrierOn; 
}