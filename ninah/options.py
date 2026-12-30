# Filename: options.py
# APWorld Version: 1.0.0
# Author: DarklessEntropy
# Date: 12/23/2026
# Description: Archipelago Multiworld Randomizer implementation for 'No, I'm Not a Human'
# Status: In Development (Alpha)
# Python Version: 3.13.17


from dataclasses import dataclass

from Options import Choice, OptionGroup, OptionSet, PerGameCommonOptions, Range, Toggle
from .locations import TOTAL_ENDINGS, ACHIEVEMENTS


class GoalCondition(Choice):
    """
    The condition required to goal.

    Specific Endings: Specify the endings required to goal.
    Specific Achievements: Specify the achievements required to goal.
    All Endings: All endings must be achieved to goal.
    All Achievements: All achievements must be obtained to goal.

    WARNING: "All Achievements" is only recommended for asyncs, due to the number of achievments present in-game.
    """

    display_name = "Goal Condition"

    option_specific_endings = 0
    option_specific_achievements = 1
    option_all_endings = 2
    option_all_achievements = 3

    default = option_all_endings

class GoalSpecificEndings(OptionSet):
    """
    The specific endings required to goal when "Goal Condition" is set to "Specific Endings".

    Valid endings are "Ending 1" through "Ending 14".
    """

    display_name = "Goal: Specific Endings"

    valid_keys = [f"Ending {i}" for i in range(1, TOTAL_ENDINGS + 1)]

    default = ["Ending 1"]

class GoalSpecificAchievements(OptionSet):
    """
    The specific achievements required to goal when "Goal Condition" is set to "Specific Achievements".

    Must match the exact in-game achievements names.
    """

    display_name = "Goal: Specific Achievements"

    valid_keys = ACHIEVEMENTS

    default = ["The End?"]

class EndingChecks(Toggle):
    """
    Decides whether to enable or disable checks obtained by getting an ending.

    Endings add an additional 14 checks to the game.

    Obtaining endings will still be required if you selected either "All Endings" or "Specific Endings" for your goal
    condition.
    """

    display_name = "Ending Checks"

    default = True

class AchievementChecks(Toggle):
    """
    Decides whether to enable or disable checks obtained by getting an achievement.

    Achievements add an additional 65 checks to the game, assuming none are excluded.

    Obtaining achievements will still be required if you selected either "All Achievements" or "Specific Achievements" for your goal
    condition.
    """

    display_name = "Achievement Checks"

    default = True

class VisitorKillChecks(Range):
    """
    Decides whether to enable or disable checks obtained by killing visitors.

    This setting can be configured to add 1 - 50 additional checks, depending on the slider value set below. A value
    of 0 will disable visitor kill checks entirely.
    """

    display_name = "Visitor Kill Checks"

    range_start = 0
    range_end = 50
    default = 20

class ExcludedEndings(OptionSet):
    """
    The endings excluded from having checks when "Ending Checks" is enabled.

    This doesn't affect requirements for the "All Endings" or "Specific Endings" goals.

    Valid endings are "Ending 1" through "Ending 14".
    """

    display_name = "Excluded Endings"

    valid_keys = [f"Ending {i}" for i in range(1, TOTAL_ENDINGS + 1)]
    
    default = []

class ExcludedAchievements(OptionSet):
    """
    The achievements excluded from having checks when "Achievement Checks" is enabled.

    This doesn't affect requirements for the "All Achievements" or "Specific Achievements" goals.

    Must match the exact in-game achievements names.
    """

    display_name = "Excluded Achievements"

    valid_keys = ACHIEVEMENTS
    
    default = []

class TrapWeight(Range):
    """
    The relative weight of traps compared to useful filler items.
    
    Higher values make traps appear more frequently compared to useful filler items, while a value of 0 will disable
    traps entirely.
    """

    display_name = "Trap Weight"

    range_start = 0
    range_end = 100
    default = 15

class EnergyDrainTrapWeight(Range):
    """
    The relative weight of Energy Drain Traps compared to other traps.

    This trap will drain your current energy to 0.
    
    Higher values make this trap appear more frequently when a trap is rolled, while a value of 0 will disable Energy
    Drain Traps entirely.

    This setting will be overwritten if "Trap Weight" has a value of 0.
    """

    display_name = "Energy Drain Trap Weight"

    range_start = 0
    range_end = 100
    default = 50

class HumanToVisitorTrapWeight(Range):
    """
    The relative weight of Human To Visitor Traps compared to other traps.

    This trap will convert a human currently residing in the house to a visitor. This trap will have no effect if
    there are no humans in the house.
    
    Higher values make this trap appear more frequently when a trap is rolled, while a value of 0 will disable Human
    to Visitor Traps entirely.

    This setting will be overwritten if "Trap Weight" has a value of 0.
    """

    display_name = "Human to Visitor Trap Weight"

    range_start = 0
    range_end = 100
    default = 50


@dataclass
class NINAHOptions(PerGameCommonOptions):
    goal_condition: GoalCondition
    goal_specific_endings: GoalSpecificEndings
    goal_specific_achievements: GoalSpecificAchievements
    ending_checks: EndingChecks
    achievement_checks: AchievementChecks
    visitor_kill_checks: VisitorKillChecks
    excluded_endings: ExcludedEndings
    excluded_achievements: ExcludedAchievements
    trap_weight: TrapWeight
    energy_drain_trap_weight: EnergyDrainTrapWeight
    human_to_visitor_trap_weight: HumanToVisitorTrapWeight


option_groups = [
    OptionGroup(
        "Goal Options",
        [GoalCondition, GoalSpecificEndings, GoalSpecificAchievements]
    ),

    OptionGroup(
        "Location Options",
        [EndingChecks, AchievementChecks, VisitorKillChecks, ExcludedEndings, ExcludedAchievements]
    ),

    OptionGroup(
        "Trap Options",
        [TrapWeight, EnergyDrainTrapWeight, HumanToVisitorTrapWeight]
    ),
]