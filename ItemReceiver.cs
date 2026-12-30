// Filename: ItemReceiver.cs
// Client Version: 1.0.0
// Author: DarklessEntropy
// Date: 12/23/2026
// Description: Archipelago Multiworld Randomizer client for 'No, I'm Not a Human'
// Status: In Development (Alpha)
// C# Version: 14.0

using System;
using System.Collections.Generic;
using UnityEngine;
using _Code.Characters;
using _Code.DialogSystem;
using _Code.Infrastructure.Consumables;
using _Code.Infrastructure.Rooms;

namespace NINAHArchipelago
{
    public class ArchipelagoUpdater : MonoBehaviour
    {
        public static DialogManager ActiveDialogManager;
        private static readonly System.Random _rng = new System.Random();

        private static readonly Dictionary<string, EConsumable> SupplyToConsumable = new Dictionary<string, EConsumable>
        {
            { "Kombucha", EConsumable.Kombucha },
            { "Coffee", EConsumable.Coffee },
            { "Cigarettes", EConsumable.Cigarette },
            { "EnerJeka", EConsumable.Enerjeka },
            { "Cat Food", EConsumable.CatFood },
            { "Moonshine", EConsumable.Moonshine },
        };

        private void Update()
        {
            if (!ArchipelagoClient.IsConnected) return;

            while (ArchipelagoClient.IncomingItemQueue.TryDequeue(out string itemName))
            {
                ProcessIncomingItem(itemName);
            }
        }

        private static void ProcessIncomingItem(string itemName)
        {
            // 1. Supply Consumables
            if (SupplyToConsumable.TryGetValue(itemName, out EConsumable consumable))
            {
                if (ConsumablePatches.Instance != null)
                {
                    ConsumablePatches.Instance.Add(consumable, 1, true);
                    Plugin.Log.LogInfo($"[AP Supply Granted] Added 1x {itemName}");
                }
                return;
            }

            // 2. License Items
            if (itemName.EndsWith(" License"))
            {
                ConsumablePatches.FlushUnlockedSupplies(itemName);
                return;
            }

            // 3. Energy Drain Trap
            if (itemName == "Energy Drain Trap")
            {
                if (ActiveDialogManager != null)
                {
                    // Drain up to 10 energy ticks to ensure current energy hits 0
                    for (int i = 0; i < 10; i++)
                    {
                        ActiveDialogManager.OnEnergyConsumed();
                    }
                    Plugin.Log.LogInfo("[AP Trap Triggered] Drained player energy to 0!");
                }
                return;
            }

            // 4. Human to Visitor Trap
            if (itemName == "Human to Visitor Trap")
            {
                TriggerHumanToVisitorTrap();
            }
        }

        private static void TriggerHumanToVisitorTrap()
        {
            if (CharacterPatches.Instance == null) return;

            var validHumans = new List<CharacterSOData>();
            var insideList = CharacterPatches.Instance.CharactersInside.TryCast<Il2CppSystem.Collections.Generic.List<ECharacterType>>();
            if (insideList == null) return;

            for (int i = 0; i < insideList.Count; i++)
            {
                ECharacterType charType = insideList[i];
                CharacterSOData data = CharacterPatches.Instance.GetCharacter(charType);
                if (data != null && !data.IsImposter && !data.IsPreset)
                {
                    validHumans.Add(data);
                }
            }

            if (validHumans.Count == 0)
            {
                Plugin.Log.LogInfo("[AP Trap Triggered] Human to Visitor Trap had no valid humans in the house.");
                return;
            }

            CharacterSOData target = validHumans[_rng.Next(validHumans.Count)];
            target.SetImposter(true);
            Plugin.Log.LogInfo($"[AP Trap Triggered] Converted {target.CharacterType} into a Visitor!");
        }
    }
}