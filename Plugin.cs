// Filename: Plugin.cs
// Client Version: 1.0.0
// Author: DarklessEntropy
// Date: 12/23/2026
// Description: Archipelago Multiworld Randomizer client for 'No, I'm Not a Human'
// Status: In Development (Alpha)
// C# Version: 14.0

using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace NINAHArchipelago
{
    [BepInPlugin("com.darkless.ninah.archipelago", "NINAH Archipelago", "1.0.0")]
    public class Plugin : BasePlugin
    {
        internal static new ManualLogSource Log = null;

        public override void Load()
        {
            Log = base.Log;
            Log.LogInfo("NINAH Archipelago plugin loaded!");

            ArchipelagoClient.InitConfig(Config);
            ArchipelagoClient.Connect();

            var harmony = new Harmony("com.darkless.ninah.archipelago");
            harmony.PatchAll();
            AddComponent<ArchipelagoUpdater>();
        }
    }
}
