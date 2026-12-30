# Filename: rules.py
# APWorld Version: 1.0.0
# Author: DarklessEntropy
# Date: 12/23/2026
# Description: Archipelago Multiworld Randomizer implementation for 'No, I'm Not a Human'
# Status: In Development (Alpha)
# Python Version: 3.13.17


from __future__ import annotations
from typing import TYPE_CHECKING

from rule_builder.rules import Has, HasAll, HasAny, Rule
from .options import GoalCondition
from .locations import ACHIEVEMENTS, TOTAL_ENDINGS

if TYPE_CHECKING:
    from .world import NINAHWorld


def set_all_rules(world: NINAHWorld) -> None:
    logic_rules = set_all_location_rules(world)
    set_completion_condition(world, logic_rules)


def set_all_location_rules(world: NINAHWorld) -> dict[str, Rule]:
    active_locations = {loc.name for loc in world.get_locations()}

    def set_location_rule(location_name: str, rule: Rule) -> None:
        if location_name in active_locations:
            world.set_rule(world.get_location(location_name), rule)
    
    # Achievement Rules
    ahousewithhistoryrule: Rule = Has("TV")
    set_location_rule("A House with History", ahousewithhistoryrule)

    breakfastofchampionsrule: Rule = HasAll(
        "TV",
        "Phone",
        "Cigarettes License",
        "Coffee License"
    )
    set_location_rule("Breakfast of Champions", breakfastofchampionsrule)

    everywhereattheendoftimerule: Rule = HasAll(
        "TV",
        "Phone",
        "Seductive Woman",
        "Death Cultists",
        "FEMA Agent",
        "Pale Visitor",
        "Prophetic Man",
        "Cat Lady",
        "Mushroom Eater",
        "Vigilante"
    )

    identifierrule: Rule = HasAny(
        "Teeth Identifier", 
        "Hands Identifier", 
        "Eyes Identifier", 
        "Armpits Identifier", 
        "Aura Cam Identifier", 
        "Ears Identifier"
    )

    moonshinerule: Rule = HasAll("TV", "Phone")

    visitordetectionrule = identifierrule | moonshinerule

    everywhereattheendoftimerule = everywhereattheendoftimerule & identifierrule
    set_location_rule("Everywhere at the End of Time", everywhereattheendoftimerule)

    idiotboxrule: Rule = Has("TV")
    set_location_rule("Idiot Box", idiotboxrule)

    lostintherootsrule: Rule = Has("Immortal Man")
    set_location_rule("Lost in the Roots", lostintherootsrule)

    phonebookrule: Rule = HasAll("TV", "Phone")
    set_location_rule("Phone Book", phonebookrule)

    radioactiverule: Rule = Has("Radio")
    set_location_rule("Radioactive", radioactiverule)

    sommelierrule: Rule = HasAll(
        "TV",
        "Phone",
        "Coffee License",
        "EnerJeka License",
        "Kombucha License",
        "Cat Lady",
        "Mushroom Eater",
        "Cigarettes License"
    )
    set_location_rule("Sommelier", sommelierrule)

    specialdeliveryrule: Rule = HasAll("TV", "Phone")
    set_location_rule("Special Delivery", specialdeliveryrule)

    theendrule = visitordetectionrule
    set_location_rule("The End?", theendrule)

    theusualsuspectsrule: Rule = HasAll(
        "TV",
        "Phone",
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
        "Cashier Girl"
    )
    set_location_rule("The Usual Suspects", theusualsuspectsrule)

    tvmademedoitrule = identifierrule
    set_location_rule("TV Made Me Do It", tvmademedoitrule)

    watchandlearnrule: Rule = Has("Bandana Guy")
    set_location_rule("Watch and learn", watchandlearnrule)

    yourfluffymasterrule: Rule = HasAll(
        "TV",
        "Phone",
        "Cat Lady",
        "Cat Food License"
    )
    set_location_rule("Your Fluffy Master", yourfluffymasterrule)

    amatuerishexorcismrule: Rule = HasAll("Radio", "Phone")
    set_location_rule("Amateurish Exorcism", amatuerishexorcismrule)

    bulletdodgerrule: Rule = Has("Cat Lady")
    set_location_rule("Bullet Dodger", bulletdodgerrule)

    donotdisturbrule: Rule = HasAny("Big Momma", "Suit Guy")
    set_location_rule("Do Not Disturb", donotdisturbrule)

    embracetheinevitablerule: Rule = HasAll("Cat Lady", "Prophetic Man")
    set_location_rule("Embrace The Inevitable", embracetheinevitablerule)

    eventhorizonrule: Rule = Has("Coat Guy")
    set_location_rule("Event Horizon", eventhorizonrule)

    happierdaysrule: Rule = Has("Widowed Woman")
    set_location_rule("Happier Days", happierdaysrule)

    hotpotatorule: Rule = Has("Disfigured Firefighter")
    set_location_rule("Hot Potato", hotpotatorule)

    iamthelawrule: Rule = Has("Armchair Lawyer Guy")
    set_location_rule("I AM THE LAW", iamthelawrule)

    martyrrule: Rule = Has("Kindergarten Teacher")
    set_location_rule("Martyr", martyrrule)

    maydeathcleanseusofoursinsrule: Rule = Has("Death Cultists")
    set_location_rule("May Death Cleanse us of Our Sins!", maydeathcleanseusofoursinsrule)

    noimnotavisitorrule: Rule = HasAny(
        "Teeth Identifier",
        "Hands Identifier",
        "Eyes Identifier",
        "Armpits Identifier",
        "Ears Identifier"
    )
    set_location_rule("No, I'm not a Visitor", noimnotavisitorrule)

    shroomordoomrule: Rule = HasAll("Cat Lady", "Mushroom Eater")
    set_location_rule("Shroom or Doom", shroomordoomrule)

    soooooorule: Rule = Has("Pale Visitor")
    set_location_rule("Soooooo...", soooooorule)

    takeresponsiblityrule: Rule = Has("Seductive Woman")
    set_location_rule("TAKE RESPONSIBILITY", takeresponsiblityrule)

    thechildofdoomrule: Rule = Has("Seductive Woman")
    set_location_rule("The Child of Doom", thechildofdoomrule)

    thewhispererindarknessrule: Rule = Has("Blinded Man")
    set_location_rule("The Whisperer in Darkness", thewhispererindarknessrule)

    waitrule: Rule = HasAll("Wheelchair Guy", "Hands Identifier")
    set_location_rule("Wait...", waitrule)

    welcometofemarule: Rule = HasAll("Phone", "FEMA Agent")
    set_location_rule("Welcome to FEMA", welcometofemarule)

    whatsthatsmellrule: Rule = Has("Sun Guy")
    set_location_rule("WHAT'S THAT SMELL?!", whatsthatsmellrule)

    wrathofthevigilanterule: Rule = Has("Vigilante")
    wrathofthevigilanterule = wrathofthevigilanterule & identifierrule
    set_location_rule("Wrath of the Vigilante", wrathofthevigilanterule)

    yesimamurdererrule: Rule = Has("Prophetic Man")
    set_location_rule("Yes, I'm a Murderer", yesimamurdererrule)

    yesimalonerule: Rule = Has("Pale Visitor")
    set_location_rule("Yes, I'm Alone", yesimalonerule)

    youwerentsupposedtohearthatrule: Rule = Has("Phone")
    set_location_rule("You Weren't Supposed to Hear That", youwerentsupposedtohearthatrule)

    yourefiredrule: Rule = Has("Man in Hazmat")
    set_location_rule("You're Fired!", yourefiredrule)

    theroadtothemushroomlandrule: Rule = HasAll("Cat Lady", "Mushroom Eater")
    set_location_rule("The road to the Mushroom Land", theroadtothemushroomlandrule)

    thewolflordrule: Rule = Has("Suit Guy")
    set_location_rule("The Wolflord", thewolflordrule)

    fogintheboxrule: Rule = Has("Stoner")
    set_location_rule("Fog-in-the-box", fogintheboxrule)

    undulationsofcapricornrule: Rule = Has("Fortune Teller")
    set_location_rule("Undulations of Capricorn", undulationsofcapricornrule)

    averysadpoemrule: Rule = Has("Bar Guy")
    set_location_rule("A Very Sad Poem", averysadpoemrule)

    bringmeadreamrule: Rule = Has("Sleepless Man")
    set_location_rule("Bring me a dream", bringmeadreamrule)

    riseupandwalkrule: Rule = Has("Wheelchair Guy")
    set_location_rule("Rise up and walk", riseupandwalkrule)

    moonshinerrule = moonshinerule
    set_location_rule("Moonshiner", moonshinerrule)

    andthewinnerisrule = moonshinerule
    set_location_rule("AND THE WINNER IS...", andthewinnerisrule)

    housewithnofuturerule: Rule = HasAll("Little Girl", "Kindergarten Teacher")
    set_location_rule("House With No Future", housewithnofuturerule)

    neverleavetheonesyouloverule: Rule = HasAll("TV", "Phone", "Cashier Girl") & HasAny("EnerJeka License", "Coffee License")
    set_location_rule("Never Leave the Ones You Love", neverleavetheonesyouloverule)

    thevoidrule = eventhorizonrule
    set_location_rule("The void", thevoidrule)

    # Ending Rules
    ending1rule = thechildofdoomrule
    set_location_rule("Ending 1", ending1rule)

    ending2rule = theendrule
    set_location_rule("Ending 2", ending2rule)

    ending5rule = maydeathcleanseusofoursinsrule
    set_location_rule("Ending 5", ending5rule)

    ending6rule = welcometofemarule
    set_location_rule("Ending 6", ending6rule)

    ending7rule = yesimalonerule
    set_location_rule("Ending 7", ending7rule)

    ending8rule = yesimamurdererrule
    set_location_rule("Ending 8", ending8rule)

    ending9rule = shroomordoomrule
    set_location_rule("Ending 9", ending9rule)

    ending10rule = embracetheinevitablerule
    set_location_rule("Ending 10", ending10rule)

    ending11rule = wrathofthevigilanterule
    set_location_rule("Ending 11", ending11rule)

    ending12rule = thevoidrule
    set_location_rule("Ending 12", ending12rule)

    ending13rule = housewithnofuturerule
    set_location_rule("Ending 13", ending13rule)

    ending14rule = neverleavetheonesyouloverule
    set_location_rule("Ending 14", ending14rule)
    

    return {
        "A House with History": ahousewithhistoryrule,
        "Breakfast of Champions": breakfastofchampionsrule,
        "Everywhere at the End of Time": everywhereattheendoftimerule,
        "Idiot Box": idiotboxrule,
        "Lost in the Roots": lostintherootsrule,
        "Phone Book": phonebookrule,
        "Radioactive": radioactiverule,
        "Sommelier": sommelierrule,
        "Special Delivery": specialdeliveryrule,
        "The End?": theendrule,
        "The Usual Suspects": theusualsuspectsrule,
        "TV Made Me Do It": tvmademedoitrule,
        "Watch and learn": watchandlearnrule,
        "Your Fluffy Master": yourfluffymasterrule,
        "Amateurish Exorcism": amatuerishexorcismrule,
        "Bullet Dodger": bulletdodgerrule,
        "Do Not Disturb": donotdisturbrule,
        "Embrace The Inevitable": embracetheinevitablerule,
        "Event Horizon": eventhorizonrule,
        "Happier Days": happierdaysrule,
        "Hot Potato": hotpotatorule,
        "I AM THE LAW": iamthelawrule,
        "Martyr": martyrrule,
        "May Death Cleanse us of Our Sins!": maydeathcleanseusofoursinsrule,
        "No, I'm not a Visitor": noimnotavisitorrule,
        "Shroom or Doom": shroomordoomrule,
        "Soooooo...": soooooorule,
        "TAKE RESPONSIBILITY": takeresponsiblityrule,
        "The Child of Doom": thechildofdoomrule,
        "The Whisperer in Darkness": thewhispererindarknessrule,
        "Wait...": waitrule,
        "Welcome to FEMA": welcometofemarule,
        "WHAT'S THAT SMELL?!": whatsthatsmellrule,
        "Wrath of the Vigilante": wrathofthevigilanterule,
        "Yes, I'm a Murderer": yesimamurdererrule,
        "Yes, I'm Alone": yesimalonerule,
        "You Weren't Supposed to Hear That": youwerentsupposedtohearthatrule,
        "You're Fired!": yourefiredrule,
        "The road to the Mushroom Land": theroadtothemushroomlandrule,
        "The Wolflord": thewolflordrule,
        "Fog-in-the-box": fogintheboxrule,
        "Undulations of Capricorn": undulationsofcapricornrule,
        "A Very Sad Poem": averysadpoemrule,
        "Bring me a dream": bringmeadreamrule,
        "Rise up and walk": riseupandwalkrule,
        "Moonshiner": moonshinerrule,
        "AND THE WINNER IS...": andthewinnerisrule,
        "House With No Future": housewithnofuturerule,
        "Never Leave the Ones You Love": neverleavetheonesyouloverule,
        "The void": thevoidrule,
        "Ending 1": ending1rule,
        "Ending 2": ending2rule,
        "Ending 5": ending5rule,
        "Ending 6": ending6rule,
        "Ending 7": ending7rule,
        "Ending 8": ending8rule,
        "Ending 9": ending9rule,
        "Ending 10": ending10rule,
        "Ending 11": ending11rule,
        "Ending 12": ending12rule,
        "Ending 13": ending13rule,
        "Ending 14": ending14rule
    }


def set_completion_condition(world: NINAHWorld, logic_rules: dict[str, Rule]) -> None:
    goal = world.options.goal_condition.value
    required_targets: list[str] = []

    if goal == GoalCondition.option_specific_endings:
        required_targets = list(world.options.goal_specific_endings.value or ["Ending 1"])

    elif goal == GoalCondition.option_specific_achievements:
        required_targets = list(world.options.goal_specific_achievements.value or ["The End?"])

    elif goal == GoalCondition.option_all_endings:
        required_targets = [f"Ending {i}" for i in range(1, TOTAL_ENDINGS + 1)]

    elif goal == GoalCondition.option_all_achievements:
        required_targets = ACHIEVEMENTS

    victory_rule: Rule | None = None
    for target in required_targets:
        if target in logic_rules:
            victory_rule = logic_rules[target] if victory_rule is None else (victory_rule & logic_rules[target])

    if victory_rule is not None:
        world.multiworld.completion_condition[world.player] = victory_rule.resolve(world)