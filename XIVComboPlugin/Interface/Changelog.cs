using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XIVCombo.Interface
{
	public class Changelog
	{
		public static Dictionary<string, string[]> GetChangelog()
		{
			return new Dictionary<string, string[]>()
				{
					{
						"v2.0.16.0",
						[
							"DNC: Added the Single Target to Procs option (Cascade/Fountain into Reverse Cascade/Fountainfall).",
							"DNC: Added the Auto Step option - while dancing, step buttons show and cast the next required step.",
							"DNC: Removed the Last Dance Feature - put Last Dance on your hotbar yourself; it no longer occupies a slot or fights the native Standard Finish / Finishing Move replacements.",
						]
					},
					{
						"v2.0.15.3",
						[
							"BST: Added the Shieldsplitter Combo option by @Rakibei.",
						]
					},
					{
						"v2.0.15.2",
						[
							"Icon coloring is now available for cross hotbars. Sorry, I forgot controller players existed!",
						]
					},
					{
						"v2.0.15.1",
						[
							"New feature: icon coloring. Combos that can show the same action as another combo can now be given their own hotbar tint, \nso you can tell at a glance which button a shared action belongs to.",
							"Pick a color per combo in the Combos tab. The color's transparency is the strength of the tint, and right-clicking the swatch resets it.",
							"Three coloring methods are available in the Settings tab (Vibrant, Shade and Glow), and each combo can override the global \none from inside its color picker.",
							"RDM: Added a sub-option to color the Verfire Jolt separately from the Verstone one.",
						]
					},
					{
						"v2.0.15.0",
						[
							"API 15 update.",
						]
					},
					{
						"v2.0.3.0",
						[
							"API 14 update.",
						]
					},
					{
						"v2.0.2.0",
						[
							"API 13 update.",
						]
					},
					{
						"v2.0.1.1",
						[
							"Fixed DRK's Stalwart Soul combo not working if you were level 40 (thanks esotericist and .necrosis666 for the feedback).",
						]
					},				
					{
						"v2.0.1.0",
						[
							"API 12 update.",
							"Fixed MNK's Coeurl feature not working if you were level 30 (thanks CGRocky for the feedback).",
						]
					},						
					{
						"v2.0.0.6",
						[
							"Fixed MCH's Hypercharge and Spreadshot combos being swapped.",
						]
					},			
					{
						"v2.0.0.5",
						[
							"Fixed DRK's Stalwart Soul not reverting to Unleash when below level 40.",
						]
					},				
					{
						"v2.0.0.4",
						[
							"Fixed RDM's Verstone/Verfire Feature procs overwriting Scorch and Resolution.",
							"Fixed RDM's AoE Combo icons displaying Energy Drain instead of Swiftcast",
							"Fixed an issue with RPR's Communio not turning properly into Perfectio when using the Enshroud Communio Feature."
						]
					},				
					{
						"v2.0.0.3",
						[
							"Fixed PCT's Substractive applying to both Fire in Red and Blizzard in Cyan, only applying to Fire in Red now as it used to."
						]
					},							
					{
						"v2.0.0.2",
						[
							"Fixed MCH's Hypercharge Blaster not replacing the correct action like it used to."
						]
					},					
					{
						"v2.0.0.1",
						[
							"Added back BLM's Flare/Freeze in the Enochian combo line."
						]
					},
					{
						"v2.0.0.0",
						[
							"Initial re-release!",
							"Every job is Dawntrail updated.",
							"XIVCombo is a tool designed for accessibility.",
							"Some new features may be added in the future.",
							"You may run into potential bugs or issue ; if you do, please use the Dalamud Feedback feature.",
						]
					},
				};
		}
	}
}
