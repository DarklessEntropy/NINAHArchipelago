# Filename: regions.py
# APWorld Version: 1.0.0
# Author: DarklessEntropy
# Date: 12/23/2026
# Description: Archipelago Multiworld Randomizer implementation for 'No, I'm Not a Human'
# Status: In Development (Alpha)
# Python Version: 3.13.17


from __future__ import annotations
from typing import TYPE_CHECKING

from BaseClasses import Region

if TYPE_CHECKING:
    from .world import NINAHWorld




def create_and_connect_regions(world: NINAHWorld) -> None:
    menu = Region("Menu", world.player, world.multiworld)

    global_region = Region("Global", world.player, world.multiworld)

    night31 = Region("Night 31", world.player, world.multiworld)

    world.multiworld.regions += [menu, global_region, night31]

    TOTAL_DAYS_NIGHTS = 14

    days = {}
    for day in range(1, TOTAL_DAYS_NIGHTS + 1):
        day_name = f"Day {day}"
        days[day] = Region(day_name, world.player, world.multiworld)
        world.multiworld.regions.append(days[day])

    nights = {}
    for night in range(1, TOTAL_DAYS_NIGHTS + 1):
        night_name = f"Night {night}"
        nights[night] = Region(night_name, world.player, world.multiworld)
        world.multiworld.regions.append(nights[night])




    menu.connect(global_region, "Menu to Global")

    menu.connect(night31, "Menu to Night 31")

    night31.connect(days[1], "Night 31 to Day 1")

    for i in range(1, TOTAL_DAYS_NIGHTS + 1):
        days[i].connect(nights[i], f"Day {i} to Night {i}")

        if i < TOTAL_DAYS_NIGHTS:
            nights[i].connect(days[i + 1], f"Night {i} to Day {i + 1}")