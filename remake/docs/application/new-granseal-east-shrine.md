# New Granseal, Ribble and the eastern cave approach

The ordinary private campaign advances the [Battle08 founding party](battle08-new-granseal.md) through two battles to the road to the Dark Caves. The East Shrine interior is playable from its own entrance. The field map retains the original land and warp conditions. The [Dark Caves, Polca and Bedoe route](dark-caves-bedoe.md) continues from the ordinary Battle10 return.

## Play

In the prepared checkout run `./local/issue1736/play.ps1 zh-CN Castle` or `./local/issue1736/play.ps1 en Castle`, then choose Continue and slot 2. The castle slot starts at first walking control after the year-later sequence. To see that sequence from its predecessor, select `Voyage` and Continue in slot 1. `Ribble` starts before recruiting May and `Cave` starts at the natural Battle10 return, both in slot 1. Each entry and language uses its own player namespace. Movement, interaction, battle and Save use the ordinary game controls.

1. Advance the founding and year-later messages, including 1290 and the audience in the castle. At F707 the player can walk on Map7 (11,7) facing Up. Walk south into town, visit the children and Peter, then walk north to the castle audience. After the return to town Peter follows in the field and acts automatically in combat.
2. Leave town to Map73, cross east onto Map72 and travel south into Map69. Play Battle09 with the current living active party. After winning, walk to Ribble at (44,7). Enter town, advance the confrontation and enter the mayor's house from (14,10). The mayor's story allows departure. Talk to May in town to recruit her, or leave her there. The next battle does not require her.
3. Leave Ribble south. Travel east to Map70 and play Battle10. The observed winning party returned to Map70 (17,19) facing Down. Position and facing come from the battle return. From this return, travel north onto Map71, west onto Map72 and walk to (58,50), one tile south of the cave mouth. This is the playable handoff to #1737. The cave approach uses neither the shrine visit nor its follower flags.

The mayor's caller activates Ribble's later Talk table in the same visit. The resident,
May, shop and church callbacks are available as soon as walking control returns.
[Same-visit verification and cross-map audit](live-map-event-selection.md#ribble-acceptance).

## Observed boundaries

**Confirmed** in the remake. Keyboard input on the normal Godot main scene carried the same campaign through year-later control, Peter's two scenes, Battle09, Ribble, optional recruitment and Battle10. Battle09 returned to Map69 (1,1) with 3,693 gold and Jaha still poisoned. Before and after May's recruitment, ordinary Ribble saves held eight and nine active allies respectively. An independent Continue from before recruitment reached Battle10 movement with Peter automatic and May absent. Peter stayed automatic in both battles. May was player-controlled in the Battle10 victory. The witch dropped the Power Ring and Jaha kept it. Deaths on the winning side, party resources and 5,033 gold survived the return. Separate leader defeats returned to the carried New Granseal egress with halved gold. Continuing the winning save and walking across the two overworld boundaries reached the cave approach with F510 set and F77 clear.

**Confirmed** for the conditional shrine visit in the remake. The victory tile and the Map70 (43,40) shrine warp lie in disconnected walking regions. For this observation only, a copy of the natural post-Battle10 save changed only the coordinates and facing to (43,41) Up on the other bank. An ordinary step entered Map62 (6,18). The two zone events and two interactions with the old man showed the family stone and Sky Orb story in English and Chinese. His first conversation set F728. The second assigned following and set F77, then its caller set F729. The old man remained a field follower. Ordinary Save and Continue returned to Map62, whose population allocated him as entity 30 behind Peter. Walking south returned to Map70 (43,41) and stepping back into the shrine retained that population.

**Unknown** in the original: the earliest ordinary story and travel state that can reach the shrine bank, and original runtime timing on these routes. The supplied position establishes the behavior after reaching the entrance. The source owners cover the [year-later event](../../../docs/research/chapters/eastern-parmecia/new-granseal-castle-year-later-control.md), [Peter's audience](../../../docs/research/chapters/eastern-parmecia/peter-castle-audience-through-town-return.md), [Battle09 and Ribble](../../../docs/research/chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md), [optional May and Battle10](../../../docs/research/chapters/eastern-parmecia/ribble-may-through-battle10-admission.md), [the shrine](../../../docs/research/chapters/eastern-parmecia/battle10-outcomes-through-east-shrine-visit.md) and [the cave request](../../../docs/research/chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md).

### Peter's first automatic turn

**Confirmed** in a controlled campaign session for [#3159](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3159).
Use `OpeningNewGameReader` with seeds `0x90430000` and `0x8c340000`. Start on Map69
at (2,1) facing Down, speed 32, with flags 0–7, 32–39, 67, 411, 501–508, 700–702
and 705–707. Set Peter's activation word to 4 and keep his initial empty pack.
Give Bowie a Medical Herb, Angel Wing and Healing Seed after his first item.
From independent starts, use field Give to transfer one of these items to Peter or leave
his pack empty. Step Down once to enter Battle09.

On `2ee99903` the wing and seed each stopped round 1 with
`UnsupportedCapability: source-ally-action-categories (actor.loadout)`. The empty pack
and herb reached the next player. With the [carry rule](../domain/gameplay-rules.md#jaro-conversion-and-source-ally-commandset6),
Peter moved from (7,1) to (8,2) in all four cases with his items intact.
At ally 6's Movement, supply the Map69 area 0 battle cue with empty history through
`ObserveBattleMusic`, then capture and serialize the battle record. Confirm opened the
action menu both immediately and after a fresh process restored the record.
Clearing the activation bit at the same start gave Peter manual Movement.
The reported player's encounter and inventory remain **Unknown**.

### Year-later assembly display

**Confirmed** from pinned source. At `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`cs_55832` loads the cast before `ResetCurrentMap` clears the layout and blanks block zero.
The slow fade-in restores sprite colors, and the negative `LoadMap` used by the reload
retains the blank layout for text 1290. The positive Map7 load before 1136 installs fresh
map blocks and layout. Both branches end with `ToggleRoofOnMapLoad` before the plane
updates. `csc48_loadMap` detaches the view target, so the roof check uses the main entity.
At `(11,7)`, the Map7 foreground offset `(0,24)` places that entity inside the first
`5-roof-events.asm` destination `(0,24)` of size `23×17`. The negative source coordinates
clear that region and cache the previous words. The camera origin stays `(6,2)` for the
reading scene. The original's frame-exact fade and display timing remains **Unknown**.

**Confirmed** in the remake. On the accepted predecessor `afaba2d2`, Original at 1920×1080
showed a black backdrop and 17 actors at 1290. At 1136 the foreground drew 2,040 high-priority
tiles and redrew 1,158 tiles over actor ink. Fresh logical scene loads now run the existing
roof-on-load reducer with the scene area's foreground offset and the retained player before
publishing the map. Reset and negative reload continue to keep the cleared layout for 1290.

| Native window and graphics setting | 1290 | Fresh load and 1136 |
| --- | --- | --- |
| 1920×1080 Original | Black backdrop, 17 actors, no terrain draws | The background drew 1,914 low and 126 high tiles. The foreground drew zero tiles and all 17 actors had zero occlusion draws. |
| 3586×2040 HD preference | Black backdrop, 17 HD actor draws, no terrain draws | The background drew 3,681 low and 207 high tiles using the Original map raster. The foreground drew nine high tiles starting at source row 41, beyond the cleared roof rectangle. All 17 HD actors had zero occlusion draws. |

At 1920×1080, the first settled Map7 control at `(11,7)` Up showed the interior. An ordinary
Down step reached `(11,8)`. The text sequence was 1290 then 1136–1155. F707 and F411 were set
after the scene returned, egress remained Map6, and the controlled party records, item custody
and gold matched the approach snapshot. The ordinary exterior sample at `(11,21)` retained
841 high foreground draws and 71 occlusion redraws. The near-4K observer captured both
reading waits and the load before fade-in, then a later confirm returned `action-unavailable`.
The completed control and continuity check is the 1920×1080 run.

To reproduce, use the current `voyage-v1` gameplay role and the existing
[controlled campaign-field start](../verification/debug-port.md#preparing-a-progression-start)
at Map6 `(11,1)` Up with `entity-0`, speed 32, text settings `(2,0,0)`, and flags
`0–7, 32–39, 501–508, 700`. Start a silent disposable instance with `debug_dev.py --campaign-field`.
At settled input send `field up`. Sample `observe state` when the 1290 wait first has a
matching draw token, after the fresh load of Map7, and at 1136. For the larger window,
resize the isolated native client during 1290 and read it again before confirming the text.
Match the draw token to the active wait and read both planes,
actor draws, and occlusion draws. Advance with `story confirm` through 1155. At first walking
control read the flags, egress, player position, party, custody and gold, then move Down once.
For the ordinary exterior comparison, start Map7 at `(11,22)` Up with F411 and F707 set
and inspect the foreground at settled input.

## Content and verification

Extend the [ordinary publication](battle08-new-granseal.md#build-and-review) with ordered encounter rows 09 and 10. Run the same battle-input and scene producers with `--battle 9` and `--battle 10`, including their field-death scenes. The tracked opening selection includes the shrine's MUSIC_SHRINE external wave (command 35, timer 189). Publish its reviewed WAV alongside the world under the command/timer convention. Regenerate the selected menu and battle identity icons and both Chinese catalogs for the final world. The observed world selects 26 maps, 771 programs and 1,010 localized world messages, with 65 names and six separate title aliases.

The extended SF2 package writes gameplay revision 4, field recipe 2. Its SF2 restore policy can read field recipe 1 with all seven original ally records. It initializes only the two previously unavailable, unjoined members. Both saved RNG words and all existing actors survive subsequent saves. A missing current member, unknown actor, truncated old roster, or missing actor already marked joined or active fails restore. Battle persistence keeps its own recipe.

The prepared checkout's `local/issue1736/HANDOFF.md` identifies the private inputs, replay commands, saves and observations. Public CI and distribution do not require those files.
