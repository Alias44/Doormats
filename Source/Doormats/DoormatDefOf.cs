using RimWorld;
using Verse;

// These can be null if accessed before the game assigns them, but realistically that's pretty much just during early mod initalization.
#pragma warning disable CS8618
namespace SyrDoormats;

// These can be null if accessed before the game assigns them, but realistically that's pretty much just during early mod initialization. 
#pragma warning disable CS8618

[DefOf]
public static class DoormatDefOf
{
	public static ThingDef Alias_DoormatSmall;
	public static ThingDef Alias_DoormatMedium;
	public static ThingDef Alias_DoormatLarge;
	public static ThingDef Alias_DoormatLinked;
}