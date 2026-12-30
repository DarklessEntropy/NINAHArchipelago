// Filename: ArchipelagoClient.cs
// Client Version: 1.0.0
// Author: DarklessEntropy
// Date: 12/23/2026
// Description: Archipelago Multiworld Randomizer client for 'No, I'm Not a Human'
// Status: In Development (Alpha)
// C# Version: 14.0

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using BepInEx.Configuration;

namespace NINAHArchipelago
{
    public static class ArchipelagoClient
    {
        public const string GameName = "No, I'm Not a Human";

        private static ArchipelagoSession _session;
        public static bool IsConnected => _session != null && _session.Socket.Connected;

        // BepInEx Config Entries (generated in BepInEx\config\com.darkless.ninah.archipelago.cfg)
        public static ConfigEntry<string> ServerAddress;
        public static ConfigEntry<int> ServerPort;
        public static ConfigEntry<string> SlotName;
        public static ConfigEntry<string> Password;

        // Unlocked progression items received from Archipelago
        public static readonly HashSet<string> UnlockedItems = new HashSet<string>();

        // Queue of incoming items/traps to process safely on Unity's main thread
        public static readonly ConcurrentQueue<string> IncomingItemQueue = new ConcurrentQueue<string>();

        // Goal & Option data from slot_data
        public static int GoalCondition = 2; // Default: All Endings
        public static readonly HashSet<string> GoalSpecificEndings = new HashSet<string>();
        public static readonly HashSet<string> GoalSpecificAchievements = new HashSet<string>();

        public static void InitConfig(ConfigFile config)
        {
            ServerAddress = config.Bind("Connection", "ServerAddress", "localhost", "Archipelago server IP or hostname (e.g., archipelago.gg)");
            ServerPort = config.Bind("Connection", "ServerPort", 38281, "Archipelago server port");
            SlotName = config.Bind("Connection", "SlotName", "Player1", "Your slot name from your YAML file");
            Password = config.Bind("Connection", "Password", "", "Room password (leave blank if none)");
        }

        public static void Connect()
        {
            if (IsConnected) return;

            try
            {
                Plugin.Log.LogInfo($"Connecting to Archipelago at {ServerAddress.Value}:{ServerPort.Value} as '{SlotName.Value}'...");
                _session = ArchipelagoSessionFactory.CreateSession(ServerAddress.Value, ServerPort.Value);

                _session.Items.ItemReceived += OnItemReceived;

                LoginResult result = _session.TryConnectAndLogin(
                    GameName,
                    SlotName.Value,
                    ItemsHandlingFlags.AllItems,
                    password: string.IsNullOrEmpty(Password.Value) ? null : Password.Value
                );

                if (result is LoginSuccessful success)
                {
                    Plugin.Log.LogInfo("Successfully connected to Archipelago!");
                    ParseSlotData(success.SlotData);
                }
                else if (result is LoginFailure failure)
                {
                    Plugin.Log.LogError($"Failed to connect to Archipelago: {string.Join(", ", failure.Errors)}");
                    _session = null;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Exception connecting to Archipelago: {ex.Message}");
                _session = null;
            }
        }

        private static void ParseSlotData(Dictionary<string, object> slotData)
        {
            if (slotData == null) return;

            if (slotData.TryGetValue("goal_condition", out object goalObj))
                GoalCondition = Convert.ToInt32(goalObj);

            if (slotData.TryGetValue("goal_specific_endings", out object endingsObj) && endingsObj is IEnumerable<object> endingsList)
            {
                GoalSpecificEndings.Clear();
                foreach (var e in endingsList) GoalSpecificEndings.Add(e.ToString());
            }

            if (slotData.TryGetValue("goal_specific_achievements", out object achObj) && achObj is IEnumerable<object> achList)
            {
                GoalSpecificAchievements.Clear();
                foreach (var a in achList) GoalSpecificAchievements.Add(a.ToString());
            }
        }

        private static void OnItemReceived(Archipelago.MultiClient.Net.Helpers.ReceivedItemsHelper helper)
        {
            ItemInfo item = helper.DequeueItem();
            string itemName = item.ItemName;

            Plugin.Log.LogInfo($"[AP Received] {itemName}");
            UnlockedItems.Add(itemName);
            IncomingItemQueue.Enqueue(itemName);
        }

        public static bool HasItem(string itemName) => UnlockedItems.Contains(itemName);

        public static void SendLocationCheck(string locationName)
        {
            if (!IsConnected) return;

            long locationId = _session.Locations.GetLocationIdFromName(GameName, locationName);
            if (locationId == -1)
            {
                Plugin.Log.LogWarning($"Location '{locationName}' not found in Archipelago data package.");
                return;
            }

            if (!_session.Locations.AllLocationsChecked.Contains(locationId))
            {
                Plugin.Log.LogInfo($"[AP Check Sent] {locationName} (ID: {locationId})");
                _session.Locations.CompleteLocationChecks(locationId);
            }
        }

        public static void SendGoalComplete()
        {
            if (!IsConnected) return;

            Plugin.Log.LogInfo("[AP Victory] Sending Goal Completion packet!");
            _session.SetGoalAchieved();
        }
    }
}
