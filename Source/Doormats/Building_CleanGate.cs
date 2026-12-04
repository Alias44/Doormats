using RimWorld;
using UnityEngine;
using Verse;

namespace SyrDoormats;

// Building_VacBarrier
public class Building_CleanGate : Building_SupportedDoor
{
	private CompPowerTrader intPowerTrader;
	private CompPowerTrader PowerTrader => intPowerTrader ?? (intPowerTrader = GetComp<CompPowerTrader>());
	private bool BarrierOn => PowerTrader.PowerOn;
	
	public override bool FreePassage => true;
	protected override bool AlwaysOpen => true;
	
	protected override float OpenPct => 1f;
	protected override bool CanDrawMovers => false;
	
	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (BarrierOn && this.Rotation.IsVertical)
		{
			Graphic.Draw(drawLoc, flip ? base.Rotation.Opposite : base.Rotation, this);
		}
	}
}