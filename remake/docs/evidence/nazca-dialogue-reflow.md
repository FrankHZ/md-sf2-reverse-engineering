# Nazca shootdown dialogue reflow

[Issue #2807](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2807) ·
[Map59 and the Prism handoff](../application/battle34-nazca-voyage.md#map59-first-visit-through-the-prism-firing-handoff) ·
[Reviewed source breaks](dialogue-corpus-layout.md#current-source-consumers-2496)

**Confirmed.** The reported reflow defect did not reproduce in the first-visit Map59 council
and the first three lines of the Map53 Prism deployment on accepted source
`828375d8aa6e46093771591e2653cfdd4de2725f`. The real `cs-5eb44` and `cs-5ebfc` waits
reached the field dialogue label through `GameText.Field` and `DisplayCatalog`. The sampled
source-width breaks collapsed in English and Simplified Chinese, with no locale fallback.
The selected private world and display catalog came from the four-role Search selection.
Both runs used the Windows native Debug adapter.

| Text | Boundary | Logical LF → label LF, both locales | Godot label lines |
| --- | --- | --- | ---: |
| 3699 | Council opens with a bound leader name | 1 → 0 | 1 |
| 3700 | First longer Geshp line | 2 → 0 | 1 |
| 3705 → 3706 | Automatic 3705, followed by the next reading wait | 2 → 1, then 0 → 0 | 2, then 1 |
| 3718 | Break next to a bound leader name | 1 → 0 | 1 |
| 3722 | Last council reading wait | 1 → 0 | 1 |
| 3723 | Opening Prism command | 2 → 0 | 1 |

The mounted body measured 1,176 logical pixels with a portrait and 1,392 without one at
3723. Both clients used the fixed 36 px body size and reported a 53 px line height.
`StoryTheme` uses the prepared Noto Sans CJK SC font for localized story text. The old
`largeText` values `false` and `true` were accepted as format-1 preferences and both produced
36 px. The 1,600 × 900 and 1,920 × 1,080 clients had the same dialogue width because the
field panel was already at its 1,440 logical pixel cap. This sample did not exercise an
automatic wrap or a scroll page.

3705 has one interior and one terminal `{N}`. The projected terminal LF occupies an empty
second line, consistent with `SourceTextLayout.Break` retaining row boundaries. It was visible
without direct input and cleared at 3706 in both runs. The 113 px label fit within the
197 px body at 3705. The label fit vertically at every sampled input wait, with scroll at
zero and `moreBelow` false. Portrait textures changed at the council exchanges, went away
at 3723 and Geshp's portrait ID 45 was present at 3726 in Chinese. Both runs dispatched
26 ordinary Confirms through 3725. A further Chinese observation reached the active 3726
wait, with no visible presentation error. The logical cue changed from `MUSIC_WITCH`
in the council to `MUSIC_BATTLE_THEME_1` during the Prism deployment. Both successful
runs had empty native stderr.

**Unknown.** The reporter's source revision, exact paragraph, locale and client configuration
remain unavailable. The native sample begins at the Map59 initializer and ends during the
Prism commands. The cockpit departure and later crash tail are outside this observation.

## Reproduction

1. Load the isolated checkout's private-input configuration and use the
   [locked Debug build and import](../development-and-verification.md#locked-net-workflow).
   Use the [four-role media selection](../content/metadata/selection.json). The witness used
   a fresh Debug build of the clean baseline above. The built adapter's MVID and the native
   `hello` matched at `f6cdfe87-71b6-45d0-a995-096c04fa2f74` in PID 9756 (English)
   and PID 30176 (Simplified Chinese).
2. Launch [the native debug host](../verification/debug-port.md#development-default)
   with `--campaign-field`. Use a format-1 controlled start with a described
   `controlledBoundary`. Set `start.map` to `map-59`, `player` to `entity-0`,
   position to (13,36), facing to 1 and speed to 32. Use text settings
   (message speed 2, mouth control 0, view speed 0) and flags
   0, 6, 7, 32, 38, 39, 65, 67, 70, 76, 484, 534 and 836. Enter through the
   ordinary first-visit initializer without a supplied program. This start is for the
   dialogue consumer and does not establish an Orb acquisition or cockpit-use history.
3. Use instant text and disposable preferences. Launch at 1,920 × 1,080 in English and
   1,600 × 900 in Simplified Chinese. Compare `fieldText.Projection` with `dialogue`
   in `observe state`. Read effective locale, portrait and `dialoguePanel` fields for
   body and content bounds, font size, line count, scroll and `moreBelow`. Issue
   `story confirm` on each exposed text-input token and observe the normal Map53 handoff.

The initial start at the source warp's sentinel (63,63) hit `map-entry-position` when
validated as a regular controlled start. (13,36) passed and ran the normal initializer.
An initial 1,024 × 600 Chinese launch entered window recovery before gameplay because
the client minimum is 1,600 × 900. The observer initially assumed the missing field state
was an entry error. Reading the host's window projection distinguished the two cases.
The initial English command output needed line-by-line JSON parsing, and the first
bounded source reader treated the world text array as a map. Both readers were corrected.
All native witnesses were stopped at their observation boundary and their Jobs reported
zero active processes after cleanup.
