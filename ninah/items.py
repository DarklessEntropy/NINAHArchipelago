# Filename: items.py
# APWorld Version: 1.0.0
# Author: DarklessEntropy
# Date: 12/23/2026
# Description: Archipelago Multiworld Randomizer implementation for 'No, I'm Not a Human'
# Status: In Development (Alpha)
# Python Version: 3.13.17


from __future__ import annotations
from typing import TYPE_CHECKING
import itertools

from BaseClasses import Item, ItemClassification

if TYPE_CHECKING:
    from .world import NINAHWorld


id_gen = itertools.count(1278960001)


items = [
    "TV",
    "Phone",
    "Radio",
    "Teeth Identifier",
    "Hands Identifier",
    "Eyes Identifier",
    "Armpits Identifier",
    "Aura Cam Identifier",
    "Ears Identifier",
    "Kombucha License",
    "Coffee License",
    "Cigarettes License",
    "EnerJeka License",
    "Cat Food License",
    "Kombucha",
    "Coffee",
    "Cigarettes",
    "EnerJeka",
    "Cat Food",
    "Moonshine",
    "Seductive Woman",
    "Death Cultists",
    "FEMA Agent",
    "Pale Visitor",
    "Prophetic Man",
    "Cat Lady",
    "Mushroom Eater",
    "Vigilante",
    "Immortal Man",
    "Bandana Guy",
    "Big Momma",
    "Suit Guy",
    "Coat Guy",
    "Widowed Woman",
    "Disfigured Firefighter",
    "Armchair Lawyer Guy",
    "Kindergarten Teacher",
    "Blinded Man",
    "Wheelchair Guy",
    "Sun Guy",
    "Man in Hazmat",
    "Stoner",
    "Fortune Teller",
    "Bar Guy",
    "Sleepless Man",
    "Little Girl",
    "Cashier Girl",
    "Energy Drain Trap",
    "Human to Visitor Trap"
]

ITEM_NAME_TO_ID = {}

for item in items:
    ITEM_NAME_TO_ID[item] = next(id_gen)

DEFAULT_ITEM_CLASSIFICATIONS = {
    "TV": ItemClassification.progression,
    "Phone": ItemClassification.progression,
    "Radio": ItemClassification.progression,
    "Teeth Identifier": ItemClassification.progression | ItemClassification.useful,
    "Hands Identifier": ItemClassification.progression | ItemClassification.useful,
    "Eyes Identifier": ItemClassification.progression | ItemClassification.useful,
    "Armpits Identifier": ItemClassification.progression | ItemClassification.useful,
    "Aura Cam Identifier": ItemClassification.progression | ItemClassification.useful,
    "Ears Identifier": ItemClassification.progression | ItemClassification.useful,
    "Kombucha License": ItemClassification.progression,
    "Coffee License": ItemClassification.progression,
    "Cigarettes License": ItemClassification.progression,
    "EnerJeka License": ItemClassification.progression,
    "Cat Food License": ItemClassification.progression,
    "Kombucha": ItemClassification.useful | ItemClassification.filler,
    "Coffee": ItemClassification.useful | ItemClassification.filler,
    "Cigarettes": ItemClassification.useful | ItemClassification.filler,
    "EnerJeka": ItemClassification.useful | ItemClassification.filler,
    "Cat Food": ItemClassification.useful | ItemClassification.filler,
    "Moonshine": ItemClassification.useful | ItemClassification.filler,
    "Seductive Woman": ItemClassification.progression,
    "Death Cultists": ItemClassification.progression,
    "FEMA Agent": ItemClassification.progression,
    "Pale Visitor": ItemClassification.progression,
    "Prophetic Man": ItemClassification.progression,
    "Cat Lady": ItemClassification.progression,
    "Mushroom Eater": ItemClassification.progression,
    "Vigilante": ItemClassification.progression,
    "Immortal Man": ItemClassification.progression,
    "Bandana Guy": ItemClassification.progression,
    "Big Momma": ItemClassification.progression,
    "Suit Guy": ItemClassification.progression,
    "Coat Guy": ItemClassification.progression,
    "Widowed Woman": ItemClassification.progression,
    "Disfigured Firefighter": ItemClassification.progression,
    "Armchair Lawyer Guy": ItemClassification.progression,
    "Kindergarten Teacher": ItemClassification.progression,
    "Blinded Man": ItemClassification.progression,
    "Wheelchair Guy": ItemClassification.progression,
    "Sun Guy": ItemClassification.progression,
    "Man in Hazmat": ItemClassification.progression,
    "Stoner": ItemClassification.progression,
    "Fortune Teller": ItemClassification.progression,
    "Bar Guy": ItemClassification.progression,
    "Sleepless Man": ItemClassification.progression,
    "Little Girl": ItemClassification.progression,
    "Cashier Girl": ItemClassification.progression,
    "Energy Drain Trap": ItemClassification.trap,
    "Human to Visitor Trap": ItemClassification.trap
}

FILLER_ITEMS = [
    "Kombucha",
    "Coffee",
    "Cigarettes",
    "EnerJeka",
    "Cat Food",
    "Moonshine"
]

TRAP_ITEMS = ["Energy Drain Trap", "Human to Visitor Trap"]


class NINAHItem(Item):
    game = "No, I'm Not a Human"


def trap_generation(world: NINAHWorld) -> str:
    trap_weight = world.options.trap_weight.value

    if trap_weight > 0 and world.random.randint(1, 100) <= trap_weight:
        energy_drain_weight = world.options.energy_drain_trap_weight.value
        human_to_visitor_weight = world.options.human_to_visitor_trap_weight.value

    # Safety check for if trap_chance > 0, but individual weights == 0.
        if energy_drain_weight + human_to_visitor_weight > 0:
            return world.random.choices(
                TRAP_ITEMS, weights = [energy_drain_weight, human_to_visitor_weight], k = 1
            )[0]
        
    return world.random.choice(FILLER_ITEMS)


def create_classifications(world: NINAHWorld, name: str) -> NINAHItem:
    classification = DEFAULT_ITEM_CLASSIFICATIONS[name]

    return NINAHItem(name, classification, ITEM_NAME_TO_ID[name], world.player)


def create_all_items(world: NINAHWorld) -> None:
    itempool: list[Item] = []

    for item in items:
        if item not in FILLER_ITEMS and item not in TRAP_ITEMS:
            itempool.append(world.create_item(item))

    number_of_items = len(itempool)

    number_of_unfilled_locations = len(world.multiworld.get_unfilled_locations(world.player))

    needed_number_of_filler_items = number_of_unfilled_locations - number_of_items

    itempool += [world.create_filler() for _ in range(needed_number_of_filler_items)]

    world.multiworld.itempool += itempool