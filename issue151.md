<!-- archon:spec kind=feature -->

## Request

> ## Idea
>
> The player should be able to read what things are worth. A box should show the value of the items inside it, and a part should show its own part value next to its scrap value, which is the total of the components it contains.
>
> ## Context
>
> - The owner filed this as one of "a few small changes to add in quickly (prioritize over milestone work)".
> - The owner asked for it in these words: "the boxes should display the value of the items within them, and parts should show their part value, as well as "scrap" value (total of their contained components)"

## Goal

The player can rip a part that is still bolted to the ship free with the grapple. Each bolt still holding it makes the pull take longer, though less long than undoing that bolt with the driver, and costs the part condition, so tearing trades value for speed.

## Examples

### E11: Pulling a console held by its last bolt tears it loose and damages it

The hauler arrives with the console at 80% condition, bolted to the deck by two bolts. The player undoes one bolt with the driver. The player then hooks the console with the grapple while its last bolt still holds it, and pulls. After 1 second of pulling, the last bolt tears out and the console drifts free. Aimed at the console, the tool panel then shows "Part value 465 credits at 60% condition, scrap value 258 credits".

Without this change, the grapple refuses a part still joined to the ship, so the player has no faster way to free a part than the driver.

Source: "tearing a part loose in this way should have a delay similar to removing bolts, with more delay as more links are still connected (though less than the delay of the bolts themselves), and damage also scaling by how many points are being destroyed - basically trading speed for value." (the owner's reply on this issue)

### E12: Tearing out two bolts takes twice as long and costs twice the condition

The hauler arrives with the pump at 80% condition, bolted to the deck by two bolts. Aimed at the pump, the tool panel shows "Part value 372 credits at 80% condition, scrap value 155 credits". The player hooks the pump with the grapple without undoing either bolt, and pulls. After 2 seconds of pulling, both bolts have torn out and the pump drifts free. The tool panel then shows "Part value 178 credits at 40% condition, scrap value 148 credits", because the pump is mostly steel and copper, which keep most of their scrap value.

Without this change, the player cannot trade a part's value for a faster way to free it.

Source: "the scrap value changes less - electronics may have a steep drop from a power surge, but scrap metal retains most of its value when damaged" (the owner's reply on this issue)

### E13: A torn part's materials pay less in the bins

The player tears the console free as in E11 and drops it on the strip bench, which takes it apart into a loose block of each material. The player drops the 60 kg block of electronics into the empty electronics bin. The bin's sign then shows "Worth 216 credits", where the electronics of an untorn console show "Worth 240 credits".

Without this change, the scrap value the tool panel shows for a torn part would not be what its materials pay once sorted.

Source: "the scrap value changes less - electronics may have a steep drop from a power surge, but scrap metal retains most of its value when damaged" (the owner's reply on this issue)

## Design decisions

1. Tearing free (Q1, the owner's choice in their reply): the grapple may hook a single component still joined to the ship, and a held pull tears out the joints holding it.
2. Tear time (the owner's reply): 1 second of pulling per joint still holding, against the driver's 1.5 seconds per bolt. Joints tear one at a time, so letting go early keeps the ones already torn. Starting values in a data file the owner tunes.
3. Damage (the owner's reply): 20 condition points per torn joint, never below 0%.
4. Scrap loss (the owner's reply): each condition point a tear costs also lowers each material's scrap value by a share of a point. Metals (steel, light alloy, copper) lose 0.1, electronics, polymer and foam lose 0.5. Starting values in a data file. A power surge's steep drop is #152's.
5. Part value stays three times the scrap value times condition (#149), from the scrap value before rounding.
6. A torn joint leaves no slag, so the parts rack still takes the part.
7. Split from #129. It waits for #149, which gives parts their condition.

## Acceptance criteria

- [ ] E11: pulling the console held by its last bolt for 1 s frees it at 60% condition, part value 465 credits, scrap value 258 credits.
- [ ] E12: pulling the pump held by two bolts for 2 s frees it at 40% condition, part value 178 credits, scrap value 148 credits.
- [ ] E13: the 60 kg of electronics stripped from the torn console make the empty electronics bin's sign read "Worth 216 credits".
- [ ] Keeps: aimed at a plate or frame still joined to the ship, the grapple still reports that the tractor beams hold it.
- [ ] Keeps: a part freed with the driver keeps its condition and scrap value.

## Out of scope

- Knocks, owned by #150, and a power surge, owned by #152.

## Implementation notes

### supersedes

```json
[129]
```

