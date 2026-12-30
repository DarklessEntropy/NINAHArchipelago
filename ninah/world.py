# Filename: world.py
# APWorld Version: 1.0.0
# Author: DarklessEntropy
# Date: 12/23/2026
# Description: Archipelago Multiworld Randomizer implementation for 'No, I'm Not a Human'
# Status: In Development (Alpha)
# Python Version: 3.13.17


from collections.abc import Mapping
from typing import Any

from worlds.AutoWorld import World
from . import items, locations, regions, rules, web_world
from . import options as ninah_options


class NINAHWorld(World):
    """
    "No, I'm Not a Human" is a psychological horror game centered around the terror of humanity, once so certain, no
    longer being quite so guaranteed. The player must find and kill inhuman entities (also known as "Visitors"), all
    the while attempting to let human guests in and dealing with other dangers, all in the name of staying alive.
    """

    game = "No, I'm Not a Human"

    web = web_world.NINAHWebWorld()

    options_dataclass = ninah_options.NINAHOptions
    options: ninah_options.NINAHOptions

    location_name_to_id = locations.LOCATION_NAME_TO_ID
    item_name_to_id = items.ITEM_NAME_TO_ID

    origin_region_name = "Menu"


    def create_regions(self) -> None:
        regions.create_and_connect_regions(self)
        locations.create_locations(self)


    def set_rules(self) -> None:
        rules.set_all_rules(self)


    def create_items(self) -> None:
        items.create_all_items(self)


    def create_item(self, name: str) -> items.NINAHItem:
        return items.create_classifications(self, name)


    def get_filler_item_name(self) -> str:
        return items.trap_generation(self)


    def fill_slot_data(self) -> Mapping[str, Any]:
        return self.options.as_dict(
            "goal_condition", "goal_specific_endings", "goal_specific_achievements", "ending_checks",
            "achievement_checks", "visitor_kill_checks", "excluded_endings", "excluded_achievements"
        )