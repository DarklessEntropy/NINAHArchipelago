// Filename: Patches.cs
// Client Version: 1.0.0
// Author: DarklessEntropy
// Date: 12/23/2026
// Description: Archipelago Multiworld Randomizer client for 'No, I'm Not a Human'
// Status: In Development (Alpha)
// C# Version: 14.0

using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using _Code.Infrastructure;
using _Code.Infrastructure.DayNight;
using _Code.Infrastructure.DataModel.Models.Meta;
using _Code.Infrastructure.Endings;
using _Code.Infrastructure.Consumables;
using _Scripts.Services.DataModel;
using _Code.Rooms;
using _Code.Infrastructure.Rooms;
using Cysharp.Threading.Tasks;
using _Code.Infrastructure.CloseUps;
using _Code.Infrastructure.CloseUps.Views;
using _Code.Infrastructure.CloseUps.Views.Phone;
using _Code.Infrastructure.CloseUps.Views.Radio;
using _Code.Characters;
using _Code.DialogSystem;
using _Code.DialogSystem.Commands;
using _Scripts.Services.DataModel.DataStorages;
using _Scripts.Services.DataModel.Models;
using _Scripts.Services.DataModel.Models.Meta;
using _Code.Infrastructure._NINAH__InteractableObjects.Objects.Moonshine;


namespace NINAHArchipelago
{
    [HarmonyPatch(typeof(DayNightController))]
    public static class DayNightPatches
    {
        // Set to true when an ending cutscene forces the calendar forward
        public static bool IsEndingTriggered = false;

        // Fires after InitNewDay finishes transitioning from Night -> Morning
        [HarmonyPatch(nameof(DayNightController.InitNewDay))]
        [HarmonyPostfix]
        public static void OnInitNewDay(DayNightController __instance, bool isFromSaveData)
        {
            if (isFromSaveData || __instance.IsEndingDay) return;

            int currentDay = __instance.Day;

            if (currentDay == 1)
            {
                MetaPrefsPatches.MoonshineUnlockedInRun = false;
                ArchipelagoClient.SendLocationCheck("Night 31 Complete");
            }
            else if (currentDay >= 2 && currentDay <= 15)
            {
                ArchipelagoClient.SendLocationCheck($"Night {currentDay - 1} Complete");
            }
        }

        // Fires after InitNewNight finishes transitioning from Day -> Night
        [HarmonyPatch(nameof(DayNightController.InitNewNight))]
        [HarmonyPostfix]
        public static void OnInitNewNight(DayNightController __instance, bool isFromSaveData)
        {
            if (isFromSaveData || __instance.IsEndingDay) return;

            int currentDay = __instance.Day;

            if (currentDay >= 1 && currentDay <= 14)
            {
                ArchipelagoClient.SendLocationCheck($"Day {currentDay} Complete");
            }
        }

        // Prevents SetDayForEnding from falsely granting Day 13/14 Complete
        [HarmonyPatch(nameof(DayNightController.SetDayForEnding))]
        [HarmonyPrefix]
        public static void OnSetDayForEnding()
        {
            IsEndingTriggered = true;
        }
    }

    [HarmonyPatch(typeof(MetaPrefsData))]
    public static class MetaPrefsPatches
    {
        public static int VisitorsKilled = 0;
        public static bool MoonshineUnlockedInRun = false;
        public static readonly HashSet<string> CompletedEndings = new HashSet<string>();

        private static readonly Dictionary<EEnding, string> EndingToLocation = new Dictionary<EEnding, string>
        {
            { EEnding.Baby, "Ending 1" },
            { EEnding.Basement, "Ending 2" },
            { EEnding.BasementWithThem, "Ending 3" },
            { EEnding.BasementAlone, "Ending 4" },
            { EEnding.Cult, "Ending 5" },
            { EEnding.FEMA, "Ending 6" },
            { EEnding.KilledBySuper, "Ending 7" },
            { EEnding.Killer, "Ending 8" },
            { EEnding.Mushroom, "Ending 9" },
            { EEnding.TheDeath, "Ending 10" },
            { EEnding.Rage, "Ending 11" },
            { EEnding.ColdHole, "Ending 12" },
            { EEnding.Daughter, "Ending 13" },
            { EEnding.Wife, "Ending 14" },
        };

        // Fires whenever the player achieves an Ending
        [HarmonyPatch(nameof(MetaPrefsData.CheckAchievements))]
        [HarmonyPatch(new[] { typeof(EEnding) })]
        [HarmonyPostfix]
        public static void OnEndingAchieved(EEnding currentEnding)
        {
            if (!EndingToLocation.TryGetValue(currentEnding, out string endingName))
                return;

            ArchipelagoClient.SendLocationCheck(endingName);
            CompletedEndings.Add(endingName);
            CheckEndingGoal();
        }

        private static void CheckEndingGoal()
        {
            // GoalCondition: 0 = Specific Endings, 2 = All Endings
            if (ArchipelagoClient.GoalCondition == 0)
            {
                if (ArchipelagoClient.GoalSpecificEndings.Count > 0 &&
                    ArchipelagoClient.GoalSpecificEndings.IsSubsetOf(CompletedEndings))
                {
                    ArchipelagoClient.SendGoalComplete();
                }
            }

            else if (ArchipelagoClient.GoalCondition == 2)
            {
                if (CompletedEndings.Count >= EndingToLocation.Count)
                {
                    ArchipelagoClient.SendGoalComplete();
                }
            }
        }

        public static void ResetForNewArchipelagoRun(MetaPrefsData meta)
        {
            if (meta == null) return;
            meta._killedImposters?.Clear();
            meta._killedInnocents?.Clear();
            meta.WatchedTV?.Clear();
            meta.WatchedNarrativeObject?.Clear();
            meta.RadioDecryptedDays?.Clear();
            meta.CalledSubscribers?.Clear();
            meta.UsedConsumables?.Clear();
            meta.WatchedSelfSigns?.Clear();
            meta.EndingsReachedCount?.Clear();
            meta.MetCharacters?.Clear();
            meta.HasCompletedLookAllWindows = false;
            Plugin.Log.LogInfo("[AP Save Isolation] Reset MetaPrefsData counters for fresh Archipelago run!");
        }

        public static bool HasResetForSession = false;

        private static void EnsureFreshSession(MetaPrefsData meta)
        {
            if (meta != null && !HasResetForSession && ArchipelagoClient.IsConnected)
            {
                HasResetForSession = true;
                ResetForNewArchipelagoRun(meta);
            }
        }

        [HarmonyPatch(nameof(MetaPrefsData.CheckShooterAchievement))]
        [HarmonyPrefix]
        public static void BeforeShooterCheck(MetaPrefsData __instance) => EnsureFreshSession(__instance);

        [HarmonyPatch(nameof(MetaPrefsData.KillImposter))]
        [HarmonyPrefix]
        public static void BeforeKillImposter(MetaPrefsData __instance) => EnsureFreshSession(__instance);

        [HarmonyPatch(nameof(MetaPrefsData.KillInnocent))]
        [HarmonyPrefix]
        public static void BeforeKillInnocent(MetaPrefsData __instance) => EnsureFreshSession(__instance);

        [HarmonyPatch(nameof(MetaPrefsData.WatchTV))]
        [HarmonyPrefix]
        public static void BeforeWatchTV(MetaPrefsData __instance) => EnsureFreshSession(__instance);

        [HarmonyPatch(nameof(MetaPrefsData.CheckAchievements))]
        [HarmonyPatch(new[] { typeof(_Code.Rooms.ENarrativeObject) })]
        [HarmonyPrefix]
        public static void BeforeNarrativeObjectCheck(MetaPrefsData __instance) => EnsureFreshSession(__instance);

        [HarmonyPatch(nameof(MetaPrefsData.CheckAchievements))]
        [HarmonyPatch(new[] { typeof(_Code.Infrastructure.CloseUps.Views.Phone.EPhoneSubscriber) })]
        [HarmonyPrefix]
        public static void BeforePhoneSubscriberCheck(MetaPrefsData __instance) => EnsureFreshSession(__instance);

        // Flip to true when the player unlocks the Moonshine Still legitimately via the TV Quiz + Phone Host
        [HarmonyPatch(nameof(MetaPrefsData.UnlockMoonshine))]
        [HarmonyPostfix]
        public static void OnUnlockMoonshine()
        {
            MoonshineUnlockedInRun = true;
            Plugin.Log.LogInfo("[AP Moonshine] Unlocked Moonshine Still for this session!");
        }
    }

    [HarmonyPatch(typeof(MoonshineStillInteractable))]
    public static class MoonshineStillPatches
    {
        [HarmonyPatch(nameof(MoonshineStillInteractable.Interact))]
        [HarmonyPrefix]
        public static bool OnInteract()
        {
            if (!ArchipelagoClient.HasItem("TV") ||
                !ArchipelagoClient.HasItem("Phone") ||
                !MetaPrefsPatches.MoonshineUnlockedInRun)
            {
                Plugin.Log.LogInfo("Blocked Moonshine Still interaction (TV, Phone, or Quiz unlock missing).");
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(SteamAchievements))]
    public static class AchievementPatches
    {
        public static readonly HashSet<string> CompletedAchievements = new HashSet<string>();

        // Map Steam Achievement API IDs -> Your exact Archipelago Location Names
        private static readonly Dictionary<string, string> SteamIdToAchievement = new Dictionary<string, string>
        {
            { "END_LIVE_TILL_END", "The End?" },
            { "END_IMPOSTERS", "No, I'm Not Alone" },
            { "END_SUPER", "Yes, I'm Alone" },
            { "END_ENTRING_DEATH", "Embrace The Inevitable" },
            { "END_MUSHROOM", "Shroom or Doom" },
            { "END_CULTISTS", "May Death Cleanse us of Our Sins!" },
            { "END_FATAL_CHILD", "The Child of Doom" },
            { "END_KILLED", "Yes, I'm a Murderer" },
            { "END_FEMA", "Welcome to FEMA" },
            { "END_VIGILANTE", "Wrath of the Vigilante" },
            { "ALL_ENDINGS", "Everywhere at the End of Time" },
            { "SPEC_FAN_PUKE", "WHAT'S THAT SMELL?!" },
            { "SPEC_COLD_KILL", "Event Horizon" },
            { "SPEC_BALLERINA_TWIST", "Bullet Dodger" },
            { "SPEC_TEACHER_SUICIDE", "Martyr" },
            { "SPEC_BLIND_HANGED", "The Whisperer in Darkness" },
            { "SPEC_SEXY_PREG", "TAKE RESPONSIBILITY" },
            { "ALL_CHARACTERS", "The Usual Suspects" },
            { "ALL_RADIO", "Radioactive" },
            { "ALL_TV", "Idiot Box" },
            { "HOUSE_INSPECTOR", "A House with History" },
            { "PHONEBOOK", "Phone Book" },
            { "MIRROR_SELF", "No, I'm not a Visitor" },
            { "CAT_FEED", "Your Fluffy Master" },
            { "CONSUM_TRY_EACH", "Sommelier" },
            { "CONSUM_COFFEE_CIG", "Breakfast of Champions" },
            { "COURIER_ORDER", "Special Delivery" },
            { "LET_ALL_IN", "Family Dinner" },
            { "COMMERCIALISM", "Harsh Compromise" },
            { "CITY_VIEW", "Come and see" },
            { "FRENEMY", "Frenemy" },
            { "KILL_HUMAN", "First time?" },
            { "WEEK1_IMPOSTERS_DOESNT_KILL", "House of the Living" },
            { "NO_SAVE", "Story Was a Little Dry" },
            { "SPEEDYGONZALEZ", "You Weren't Supposed to Hear That" },
            { "KILL_IMPOSTER", "Not on my watch!" },
            { "REFUSE_WOLFHOUND_GREATMOTHER", "Do Not Disturb" },
            { "KILL_PROVOCATEUR", "I AM THE LAW" },
            { "KILL_RASK", "Watch and learn" },
            { "WHEELCHAIR_FINGERS", "Wait..." },
            { "YAKOB_LETIN", "Lost in the Roots" },
            { "PSYCHIC_CALL", "Amateurish Exorcism" },
            { "WTF", "What THE HELL Was That?!" },
            { "FEMA_PAPERS", "You're Fired!" },
            { "WIDOW_PHOTO", "Happier Days" },
            { "HOT_POTATO", "Hot Potato" },
            { "FIRST_CHECK", "TV Made Me Do It" },
            { "SUPER_LAST", "Soooooo..." },
            { "BODY_EATER", "Walk A Mile in Their Shoes" },
            { "COCKROACH", "Pest Control" },
            { "FORTUNE_DANCE", "Undulations of Capricorn" },
            { "WOLF_GLOCK", "The Wolflord" },
            { "DUDE_SMOKE", "Fog-in-the-box" },
            { "DREAMTRUDER", "Bring me a dream" },
            { "ESENIN_POETRY", "A Very Sad Poem" },
            { "HE_HAS_LEGS", "Rise up and walk" },
            { "END_ALONE", "In the dark" },
            { "SHOOTER", "Bullets to spare" },
            { "DREAM_MUSHROOM", "The road to the Mushroom Land" },
            { "WINDOWS", "Come and see" },
            { "END_DAUGHTER", "House With No Future" },
            { "END_COLD", "The void" },
            { "END_WIFE", "Never Leave the Ones You Love" },
            { "QUIZ", "AND THE WINNER IS..." },
            { "MOONSHINE", "Moonshiner" },
        };

        [HarmonyPatch(nameof(SteamAchievements.Unlock))]
        [HarmonyPrefix]
        public static void OnAchievementUnlock(string id)
        {
            // Plugin.Log.LogInfo($"[AP Achievement Triggered] Raw Steam ID: '{id}'");

            if (SteamIdToAchievement.TryGetValue(id, out string achName))
            {
                ArchipelagoClient.SendLocationCheck(achName);
                CompletedAchievements.Add(achName);
                CheckAchievementGoal();
            }
        }

        private static void CheckAchievementGoal()
        {
            // GoalCondition: 1 = Specific Achievements, 3 = All Achievements
            if (ArchipelagoClient.GoalCondition == 1)
            {
                if (ArchipelagoClient.GoalSpecificAchievements.Count > 0 &&
                    ArchipelagoClient.GoalSpecificAchievements.IsSubsetOf(CompletedAchievements))
                {
                    ArchipelagoClient.SendGoalComplete();
                }
            }
            else if (ArchipelagoClient.GoalCondition == 3)
            {
                if (CompletedAchievements.Count >= 60)
                {
                    ArchipelagoClient.SendGoalComplete();
                }
            }
        }

        // Achievement Dumper (USE FOR NEW ACHIEVEMENTS)
        /* [HarmonyPatch(typeof(SteamAchievements), nameof(SteamAchievements.Awake))]
        [HarmonyPostfix]
        public static void DumpAchievementIds(SteamAchievements __instance)
        {
            if (__instance.achievements == null) return;
            for (int i = 0; i < __instance.achievements.Count; i++)
            {
                Plugin.Log.LogInfo($"[Achievement Dump {i}] {__instance.achievements[i]}");
            }
        } */
    }

    [HarmonyPatch(typeof(ConsumablesController))]
    public static class ConsumablePatches
    {
        public static ConsumablesController Instance;

        // Holds received supplies (and starting Kombucha) until their License is unlocked
        public static readonly Dictionary<EConsumable, int> PendingSupplies = new Dictionary<EConsumable, int>();

        public static readonly Dictionary<EConsumable, string> ConsumableToLicense = new Dictionary<EConsumable, string>
        {
            { EConsumable.Kombucha, "Kombucha License" },
            { EConsumable.Coffee, "Coffee License" },
            { EConsumable.Cigarette, "Cigarettes License" },
            { EConsumable.Enerjeka, "EnerJeka License" },
            { EConsumable.CatFood, "Cat Food License" },
        };

        // Divert any locked consumable into PendingSupplies instead of putting it in the fridge
        [HarmonyPatch(nameof(ConsumablesController.Add))]
        [HarmonyPrefix]
        public static bool OnAdd(ConsumablesController __instance, EConsumable __0, int __1)
        {
            Instance = __instance;

            if (ConsumableToLicense.TryGetValue(__0, out string licenseName) &&
                !ArchipelagoClient.HasItem(licenseName))
            {
                if (!PendingSupplies.ContainsKey(__0)) PendingSupplies[__0] = 0;
                PendingSupplies[__0] += __1;
                Plugin.Log.LogInfo($"[AP Supply Held] Stored {__1}x {__0} until {licenseName} is unlocked (Total held: {PendingSupplies[__0]}).");
                return false;
            }

            return true;
        }

        // Flush held supplies into the fridge the moment a License arrives from Archipelago
        public static void FlushUnlockedSupplies(string licenseItemName)
        {
            if (Instance == null) return;

            foreach (var kvp in ConsumableToLicense)
            {
                if (kvp.Value == licenseItemName &&
                    PendingSupplies.TryGetValue(kvp.Key, out int heldCount) &&
                    heldCount > 0)
                {
                    PendingSupplies[kvp.Key] = 0;
                    Instance.Add(kvp.Key, heldCount, true);
                    Plugin.Log.LogInfo($"[AP License Unlocked] Released {heldCount}x {kvp.Key} into the fridge!");
                }
            }
        }
    }
    
    [HarmonyPatch(typeof(Bedroom))]
    public static class TVPatches
    {
        // Block starting the TV broadcast until "TV" is unlocked; works immediately once received!
        [HarmonyPatch(nameof(Bedroom.StartTVDialog))]
        [HarmonyPrefix]
        public static bool OnStartTVDialog()
        {
            if (!ArchipelagoClient.HasItem("TV"))
            {
                Plugin.Log.LogInfo("Blocked TV interaction (TV not unlocked yet).");
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(PhoneInteractable))]
    public static class PhoneInteractablePatches
    {
        [HarmonyPatch(nameof(PhoneInteractable.HardConditions), MethodType.Getter)]
        [HarmonyPostfix]
        public static void OnHardConditions(ref bool __result)
        {
            if (!ArchipelagoClient.HasItem("Phone"))
            {
                __result = false;
            }
        }

        [HarmonyPatch(nameof(PhoneInteractable.Interact))]
        [HarmonyPrefix]
        public static bool OnInteract()
        {
            if (!ArchipelagoClient.HasItem("Phone"))
            {
                Plugin.Log.LogInfo("Blocked Phone interaction (Phone not unlocked yet).");
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(RadioInteractable))]
    public static class RadioInteractablePatches
    {
        [HarmonyPatch(nameof(RadioInteractable.HardConditions), MethodType.Getter)]
        [HarmonyPostfix]
        public static void OnHardConditions(ref bool __result)
        {
            if (!ArchipelagoClient.HasItem("Radio"))
            {
                __result = false;
            }
        }

        [HarmonyPatch(nameof(RadioInteractable.Interact))]
        [HarmonyPrefix]
        public static bool OnInteract()
        {
            if (!ArchipelagoClient.HasItem("Radio"))
            {
                Plugin.Log.LogInfo("Blocked Radio interaction (Radio not unlocked yet).");
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(DialogView))]
    public static class DetectionPatches
    {
        internal static readonly Dictionary<ECharacterSign, string> SignToIdentifier = new Dictionary<ECharacterSign, string>
        {
            { ECharacterSign.Eye, "Eyes Identifier" },
            { ECharacterSign.Hands, "Hands Identifier" },
            { ECharacterSign.Teeth, "Teeth Identifier" },
            { ECharacterSign.AuraPhoto, "Aura Cam Identifier" },
            { ECharacterSign.Armpit, "Armpits Identifier" },
            { ECharacterSign.Ear, "Ears Identifier" },
        };

        [HarmonyPatch(nameof(DialogView.ShowSign))]
        [HarmonyPrefix]
        public static bool OnShowSign(ECharacterSign __0)
        {
            if (SignToIdentifier.TryGetValue(__0, out string identifierName) &&
                !ArchipelagoClient.HasItem(identifierName))
            {
                Plugin.Log.LogInfo($"Blocked {__0} check ({identifierName} not unlocked yet).");
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(CharactersManager))]
    public static class CharacterPatches
    {
        public static CharactersManager Instance;

        // ECharacterType names -> Archipelago Item Names
        private static readonly Dictionary<ECharacterType, string> CharacterToItem = new Dictionary<ECharacterType, string>
        {
            { ECharacterType.Sexy, "Seductive Woman" },
            { ECharacterType.CultistOne, "Death Cultists" },
            { ECharacterType.CultistTwo, "Death Cultists" },
            { ECharacterType.CultistThree, "Death Cultists" },
            { ECharacterType.CultistPriest, "Death Cultists" },
            { ECharacterType.Gasmask, "FEMA Agent" },
            { ECharacterType.SuperFake, "Pale Visitor" },
            { ECharacterType.Prophet, "Prophetic Man" },
            { ECharacterType.Ballerina, "Cat Lady" },
            { ECharacterType.MushroomEater, "Mushroom Eater" },
            { ECharacterType.Vigilante, "Vigilante" },
            { ECharacterType.Jacob, "Immortal Man" },
            { ECharacterType.Raskolnikov, "Bandana Guy" },
            { ECharacterType.Greatmother, "Big Momma" },
            { ECharacterType.WolfHound, "Suit Guy" },
            { ECharacterType.Cold, "Coat Guy" },
            { ECharacterType.Widow, "Widowed Woman" },
            { ECharacterType.Firefighter, "Disfigured Firefighter" },
            { ECharacterType.Provocateur, "Armchair Lawyer Guy" },
            { ECharacterType.Teacher, "Kindergarten Teacher" },
            { ECharacterType.Blind, "Blinded Man" },
            { ECharacterType.Wheelchair, "Wheelchair Guy" },
            { ECharacterType.Fan, "Sun Guy" },
            { ECharacterType.FormerFema, "Man in Hazmat" },
            { ECharacterType.Dude, "Stoner" },
            { ECharacterType.FortuneTeller, "Fortune Teller" },
            { ECharacterType.Esenin, "Bar Guy" },
            { ECharacterType.Intruder, "Sleepless Man" },
            { ECharacterType.Daughter, "Little Girl" },
            { ECharacterType.Anxiety, "Cashier Girl" },
        };

        // Capture CharactersManager and prevent letting locked guests inside
        [HarmonyPatch(nameof(CharactersManager.LetIn))]
        [HarmonyPrefix]
        public static bool OnLetIn(CharactersManager __instance, CharacterSOData __0)
        {
            Instance = __instance;

            if (__0 != null &&
                CharacterToItem.TryGetValue(__0.CharacterType, out string itemName) &&
                !ArchipelagoClient.HasItem(itemName))
            {
                Plugin.Log.LogInfo($"Blocked {__0.CharacterType} from entering ({itemName} not unlocked yet).");
                return false;
            }

            return true;
        }

        [HarmonyPatch(nameof(CharactersManager.BeginNewDay))]
        [HarmonyPostfix]
        public static void OnBeginNewDay(CharactersManager __instance)
        {
            Instance = __instance;
        }

        [HarmonyPatch(nameof(CharactersManager.GetCharacter))]
        [HarmonyPostfix]
        public static void OnGetCharacter(CharactersManager __instance)
        {
            Instance = __instance;
        }
    }

    [HarmonyPatch(typeof(DialogManager))]
    public static class DialogManagerPatches
    {
        [HarmonyPatch(nameof(DialogManager.RefreshSignChecks))]
        [HarmonyPostfix]
        public static void CaptureDialogManager(DialogManager __instance)
        {
            ArchipelagoUpdater.ActiveDialogManager = __instance;
        }
    }

    [HarmonyPatch(typeof(DialogCommandsInstance))]
    public static class BlindShootPatches
    {
        // Sends out a check for each visitor killed
        [HarmonyPatch(nameof(DialogCommandsInstance.KillCharacter))]
        [HarmonyPrefix]
        public static void OnKillCharacter(string __0)
        {
            // Plugin.Log.LogInfo($"[Yarn KillCharacter] '{__0}'");
            if (CharacterPatches.Instance == null || string.IsNullOrEmpty(__0)) return;

            if (System.Enum.TryParse(__0.Trim(), true, out ECharacterType charType))
            {
                CharacterSOData data = CharacterPatches.Instance.GetCharacter(charType);
                if (data != null && data.IsImposter)
                {
                    MetaPrefsPatches.VisitorsKilled++;
                    string locationName = MetaPrefsPatches.VisitorsKilled == 1
                        ? "Shot 1 Visitor"
                        : $"Shot {MetaPrefsPatches.VisitorsKilled} Visitors";

                    ArchipelagoClient.SendLocationCheck(locationName);
                }
            }
        }

        // Always show the Gun HUD button during guest checks so Blind Shooting works with 0 Identifiers
        [HarmonyPatch(nameof(DialogCommandsInstance.SetUpGun))]
        [HarmonyPrefix]
        public static void OnSetUpGun(ref bool __0)
        {
            __0 = true;
        }

        // Prevent the dialogue script from hiding the Gun HUD button
        [HarmonyPatch(nameof(DialogCommandsInstance.DontSetUpGun))]
        [HarmonyPrefix]
        public static bool OnDontSetUpGun()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(FakeVariableStorage))]
    public static class YarnVariablePatches
    {
        private static readonly HashSet<string> SignCheckVars = new HashSet<string>
        {
            "$teethCheck", "$eyesCheck", "$handsCheck",
            "$photoCheck", "$earsCheck", "$armpitsCheck"
        };

        // Keep all 6 test options visible in the dialogue menu so Yarn never hits a 0-button softlock
        // (DetectionPatches on DialogView.ShowSign blocks locked tests from showing any result)
        [HarmonyPatch(nameof(FakeVariableStorage.SetValue))]
        [HarmonyPatch(new[] { typeof(string), typeof(bool) })]
        [HarmonyPrefix]
        public static void OnSetBoolValue(string __0, ref bool __1)
        {
            if (SignCheckVars.Contains(__0))
            {
                // if (!__0.StartsWith("$Yarn.Internal.")) Plugin.Log.LogInfo($"[Yarn Check] '{__0}'");
                __1 = true;
            }
        }
    }

    [HarmonyPatch(typeof(DialogCommandsInstance))]
    public static class YarnSignCommandPatches
    {
        private static readonly Dictionary<string, string> RawSignToIdentifier = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "Eye", "Eyes Identifier" },
            { "Eyes", "Eyes Identifier" },
            { "Hands", "Hands Identifier" },
            { "Teeth", "Teeth Identifier" },
            { "AuraPhoto", "Aura Cam Identifier" },
            { "Photo", "Aura Cam Identifier" },
            { "Armpit", "Armpits Identifier" },
            { "Armpits", "Armpits Identifier" },
            { "Ear", "Ears Identifier" },
            { "Ears", "Ears Identifier" },
        };

        // Block the visual sign popup when the matching Identifier isn't unlocked yet,
        // while still letting the dialogue advance to the Shoot option for Blind Shooting
        [HarmonyPatch(nameof(DialogCommandsInstance.ShowSign))]
        [HarmonyPrefix]
        public static bool OnCommandShowSign(string __0, string __1)
        {
            // Plugin.Log.LogInfo($"[Yarn ShowSign] Character='{__0}', Sign='{__1}'");

            if (!string.IsNullOrEmpty(__1) &&
                RawSignToIdentifier.TryGetValue(__1.Trim(), out string identifierName) &&
                !ArchipelagoClient.HasItem(identifierName))
            {
                Plugin.Log.LogInfo($"[AP Blind Shoot] Hid '{__1}' result ({identifierName} locked) -> advancing to Shoot prompt!");
                return false;
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(EncryptedPrefsDataStorage))]
    public static class SaveIsolationPatches
    {
        [HarmonyPatch(nameof(EncryptedPrefsDataStorage.Save))]
        [HarmonyPrefix]
        public static void OnSave(ref string __0, ref bool __2)
        {
            if (ArchipelagoClient.IsConnected && !string.IsNullOrEmpty(__0) && !__0.StartsWith("AP_"))
            {
                __0 = "AP_" + __0;
                __2 = false; // Disable Steam Cloud overwrite while playing Archipelago
            }
        }
    }
}