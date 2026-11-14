using RimWorld;
using UnityEngine;
using Verse;

namespace SyrDoormats;

public class DoormatsCore : Mod
{
	public static DoormatsSettings settings = null!;

	public DoormatsCore(ModContentPack content) : base(content)
	{
		settings = GetSettings<DoormatsSettings>();
	}

	public override string SettingsCategory() => "SyrDoormatsSettingsCategory".Translate();

	public override void DoSettingsWindowContents(Rect inRect)
	{
		checked
		{
			Listing_Standard listing = new();
			listing.Begin(inRect);
			listing.Label("SyrDoormatsSlowdown".Translate() + ": " + DoormatsSettings.slowdown, -1, tooltip: "SyrDoormatsSlowdownTooltip".Translate());
			listing.Gap(6f);
			DoormatsSettings.slowdown = (ushort)listing.Slider(GenMath.RoundTo(DoormatsSettings.slowdown, 5), 0, 100);

			listing.Gap();
			listing.CheckboxLabeled("SyrDoormatsSlowdownIfDirty".Translate(), ref DoormatsSettings.slowdownIfDirty, "SyrDoormatsSlowdownIfDirtyTip".Translate());
			
			listing.Gap();
			listing.CheckboxLabeled("SyrDoormatsAnimalsAllow".Translate(), ref DoormatsSettings.allowAnimals, "SyrDoormatsAnimalsAllowTip".Translate());

			// Animals
			if (DoormatsSettings.allowAnimals && listing.ButtonTextLabeled("SyrDoormatsAnimalsMinIntelligence".Translate(), DoormatsSettings.RequiredIntelligenceDisplay(), tooltip: "SyrDoormatsAnimalsIntelligenceToolTip".Translate()))
			{
				List<FloatMenuOption> options = [new FloatMenuOption("Disabled".Translate(), () => DoormatsSettings.RequiredIntelligence = null)];

				foreach (var def in DefDatabase<TrainabilityDef>.AllDefs.OrderBy(def => def.intelligenceOrder).Reverse())
				{
					string label = def.LabelCap;

					if(def.Equals(TrainabilityDefOf.None))
					{
						label += "SyrDoormatsAnimalsAll".Translate();
					}

					options.Add(new FloatMenuOption(label, () => DoormatsSettings.RequiredIntelligence = def));
				}

				Find.WindowStack.Add(new FloatMenu(options));
			}

			listing.Gap(24f);
			if (listing.ButtonText("RestoreToDefaultSettings".Translate(), "RestoreToDefaultSettingsLabel".Translate()))
			{
				DoormatsSettings.ResetToDefault();
			}

			listing.End();
			settings.Write();
		}
	}

	public override void WriteSettings()
	{
		base.WriteSettings();
	}
}

public class DoormatsSettings : ModSettings
{
	public static ushort slowdown = 40;
	public static bool allowAnimals = false;
	private static string? defString;
	public static bool slowdownIfDirty = false;

	public static TrainabilityDef? RequiredIntelligence
	{
		get
		{
			if (defString != null)
			{
				field = DefDatabase<TrainabilityDef>.GetNamedSilentFail(defString);
			}

			return field;
		}

		set
		{
			field = value;
			defString = field?.defName;
		}
	} = null;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look<ushort>(ref slowdown, "SyrDoormatsSlowdown", 40, true);
		Scribe_Values.Look(ref defString, "requiredIntelligence");

		if(Scribe.mode == LoadSaveMode.LoadingVars)
		{
			allowAnimals = !defString.NullOrEmpty();
		}
		
		Scribe_Values.Look(ref slowdownIfDirty, "slowdownIfDirty");
	}

	public static void ResetToDefault()
	{
		slowdown = 40;
		allowAnimals = false;
		RequiredIntelligence = null;
		slowdownIfDirty = false;
	}

	public static string RequiredIntelligenceDisplay()
	{
		return RequiredIntelligence?.LabelCap ?? "Disabled".Translate();
	}
}