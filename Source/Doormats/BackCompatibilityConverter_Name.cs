using RimWorld;
using System.Xml;
using Verse;

namespace SyrDoormats;

public class BackCompatibilityConverter_Name : BackCompatibilityConverter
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

	public override void PostExposeData(object obj)
	{
		return;
	}
}