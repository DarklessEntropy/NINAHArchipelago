# Filename: locations.py
# APWorld Version: 1.0.0
# Author: DarklessEntropy
# Date: 12/23/2026
# Description: Archipelago Multiworld Randomizer implementation for 'No, I'm Not a Human'
# Status: In Development (Alpha)
# Python Version: 3.13.17


from __future__ import annotations
from typing import TYPE_CHECKING
import itertools

from BaseClasses import Location

if TYPE_CHECKING:
    from .world import NINAHWorld


id_gen = itertools.count(1278950001)
TOTAL_DAYS_NIGHTS = 14  # Update if additional days/nights ever become available, unless similar to Night 31.
TOTAL_ENDINGS = 14  # Update when new endings are released.
VISITOR_KILLS = 50  # KEEP THIS INSTANCE OF VISITOR_KILLS!

ACHIEVEMENTS = [
        "A House with History",
        "Breakfast of Champions",
        "Everywhere at the End of Time",
        "Family Dinner",
        "First time?",
        "Frenemy",
        "Harsh Compromise",
        "House of the Living",
        "Idiot Box",
        "Lost in the Roots",
        "Not on my watch!",
        "Phone Book",
        "Radioactive",
        "Sommelier",
        "Special Delivery",
        "Story Was a Little Dry",
        "The End?",
        "The Usual Suspects",
        "TV Made Me Do It",
        "Watch and learn",
        "Your Fluffy Master",
        "Bullets to spare",
        "Over the Garden Wall",
        "Amateurish Exorcism",
        "Bullet Dodger",
        "Come and see",
        "Do Not Disturb",
        "Embrace The Inevitable",
        "Event Horizon",
        "Happier Days",
        "Hot Potato",
        "I AM THE LAW",
        "Martyr",
        "May Death Cleanse us of Our Sins!",
        "No, I'm not a Visitor",
        "No, I'm Not Alone",
        "Shroom or Doom",
        "Soooooo...",
        "TAKE RESPONSIBILITY",
        "The Child of Doom",
        "The Whisperer in Darkness",
        "Wait...",
        "Walk A Mile in Their Shoes",
        "Welcome to FEMA",
        "What THE HELL Was That?!",
        "WHAT'S THAT SMELL?!",
        "Wrath of the Vigilante",
        "Yes, I'm a Murderer",
        "Yes, I'm Alone",
        "You Weren't Supposed to Hear That",
        "You're Fired!",
        "Pest Control",
        "The road to the Mushroom Land",
        "In the dark",
        "The Wolflord",
        "Fog-in-the-box",
        "Undulations of Capricorn",
        "A Very Sad Poem",
        "Bring me a dream",
        "Rise up and walk",
        # Append new achievements here. Do not rely on achievement order on the wiki after this point.
        "Moonshiner",
        "AND THE WINNER IS...",
        "House With No Future",
        "Never Leave the Ones You Love",
        "The void"
]
        

LOCATION_NAME_TO_ID = {"Night 31 Complete": next(id_gen)}

for i in range(1, TOTAL_DAYS_NIGHTS + 1):
    LOCATION_NAME_TO_ID[f"Day {i} Complete"] = next(id_gen)
    LOCATION_NAME_TO_ID[f"Night {i} Complete"] = next(id_gen)

for i in range(1, TOTAL_ENDINGS + 1):
    LOCATION_NAME_TO_ID[f"Ending {i}"] = next(id_gen)

for achievement in ACHIEVEMENTS:
    LOCATION_NAME_TO_ID[achievement] = next(id_gen)

for visitor_kill in range(1, VISITOR_KILLS + 1):    # KEEP THIS INSTANCE OF VISITOR_KILLS!
    if visitor_kill == 1:
        LOCATION_NAME_TO_ID[f"Shot {visitor_kill} Visitor"] = next(id_gen)

    else:
        LOCATION_NAME_TO_ID[f"Shot {visitor_kill} Visitors"] = next(id_gen)


class NINAHLocation(Location):
    game = "No, I'm Not a Human"


def get_location_names_with_ids(location_names: list[str]) -> dict[str, int | None]:
    return {location_name: LOCATION_NAME_TO_ID[location_name] for location_name in location_names}


def create_locations(world: NINAHWorld) -> None:
    global_region = world.get_region("Global")

    night31 = world.get_region("Night 31")
    night31complete = NINAHLocation(
        world.player, "Night 31 Complete", world.location_name_to_id["Night 31 Complete"], night31
    )
    night31.locations.append(night31complete)

    for i in range(1, TOTAL_DAYS_NIGHTS + 1):
        day = world.get_region(f"Day {i}")
        day_location = f"Day {i} Complete"
        day_complete = NINAHLocation(
            world.player, day_location, world.location_name_to_id[day_location], day
        )
        day.locations.append(day_complete)

        night = world.get_region(f"Night {i}")
        night_location = f"Night {i} Complete"
        night_complete = NINAHLocation(
            world.player, night_location, world.location_name_to_id[night_location], night
        )
        night.locations.append(night_complete)

    if world.options.ending_checks == True:
        for i in range(1, TOTAL_ENDINGS + 1):
            ending_location = f"Ending {i}"
            if ending_location not in world.options.excluded_endings:
                ending_complete = NINAHLocation(
                    world.player, ending_location, world.location_name_to_id[ending_location], global_region
                )
                global_region.locations.append(ending_complete)

    if world.options.achievement_checks == True:
        for achievement in ACHIEVEMENTS:
            if achievement not in world.options.excluded_achievements:
                achievement_complete = NINAHLocation(
                    world.player, achievement, world.location_name_to_id[achievement], global_region
                )
                global_region.locations.append(achievement_complete)

    for visitor_kill in range(1, world.options.visitor_kill_checks.value + 1):
        if visitor_kill == 1:
            visitor_location = f"Shot {visitor_kill} Visitor"

        else:
            visitor_location = f"Shot {visitor_kill} Visitors"

        visitor_killed = NINAHLocation(
            world.player, visitor_location, world.location_name_to_id[visitor_location], global_region
        )
        global_region.locations.append(visitor_killed)