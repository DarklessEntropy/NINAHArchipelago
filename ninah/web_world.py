# Filename: web_world.py
# APWorld Version: 1.0.0
# Author: DarklessEntropy
# Date: 12/23/2026
# Description: Archipelago Multiworld Randomizer implementation for 'No, I'm Not a Human'
# Status: In Development (Alpha)
# Python Version: 3.13.17


from BaseClasses import Tutorial
from worlds.AutoWorld import WebWorld

from .options import option_groups


class NINAHWebWorld(WebWorld):
    game = "No, I'm Not a Human"

    theme = "stone"

    setup_en = Tutorial(
        "Multiworld Setup Guide",
        "A guide to setting up the 'No, I'm Not a Human' Archipelago randomizer.",
        "English",
        "setup_en.md",
        "setup/en",
        ["Darkless"]
    )

    tutorials = [setup_en]

    option_groups = option_groups