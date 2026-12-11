# Intro2 camera staging candidate

[Issue #2841](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2841) ·
[Camera composition decision](../application/camera-composition-review.md#first-implementation-slice) ·
[Accepted source-order comparison](camera-composition-audit.md#opening-actor-reveal-and-follow)

## Content and reader boundary

**Confirmed, private remake candidate.** The `--stage-intro2-reveal` mode consumes the closed
`media/opening/hd-v1` role selected at base `6021eb9f1cde085e7e32612fc44564357fa827bc`.
Its complete package retains base provenance, including the world document's source bindings.
The one intentional composition revision moves the `reload-scene-map` at Map65 (7,2) from
instruction 10 to instruction 9 and moves the first `FadeIn` from 9 to 10. The reset at 7,
its black tick at 8, the next tick at 11 and portrait/dialogue at 12–14 retain their sequence.
The later black cut and positive Map65 `scene-map` stay at 19–22. The original extraction owner
continues to emit source order. The selected opening still uses the accepted base package.

Run the [program-only preparation](../content/asset-production-guide.md#program-only-opening-preparation)
twice in fresh output directories. Keep the JSON producer receipt beside each role. Both outputs
contained 13 files and 27,249,369 bytes. All 13 members were byte-equal between fresh runs. Compare
the source and candidate members by relative path and bytes. The 12 copied members matched the
source. Parsing `world.json` and inverting the candidate's swap restored equality with the entire
source document, including all other programs and their locations, visual data and text. The other
three roles resolve from the same four-role selection with only the opening path overridden for the
private process. The first candidate and its stdout receipt are kept for independent relocation and
readback. The duplicate output serves the producer comparison.

For the managed check, select the candidate with `SF2_STAGED_OPENING_CONTENT` set to its absolute
`opening.json` path and use the [locked SDK workflow](../development-and-verification.md#locked-net-workflow).
With the test project restored in locked mode:

```powershell
& $env:DOTNET_BIN test remake/tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj `
    -c Release --no-restore -m:1 -nr:false -p:UseSharedCompilation=false `
    --filter 'FullyQualifiedName~OpeningCompositionTests|FullyQualifiedName~CastleSceneLifecycleTests'
```

The candidate test enters the actual `OpeningSequenceReader` → `GameSession` with act 2, uses the
loaded display catalog, and services the session until entry into the first full fade. The engine
marks the display transition at fade entry with the current colors still black. The test reads the
live view, detached target, active area, inactive roof, closed logical windows and blank working
layout at that boundary. It checks that the blank stage survives the dialogue and the later
positive load has nonzero layout while the display is black.

## Native reproduction

Use the accepted native launch and join method in the
[baseline observation](camera-composition-audit.md#native-reproduction-and-exits). Launch ordinary
`--entry` against the private candidate and the three selected companion roles, with the registered
Windows GUI Godot and Dummy audio. Keep preferences and save slots in fresh disposable external
run directories. Read `ReadCapturePrefix` for routing and `ReadCaptureState(false, false)` for the
named samples. Connect `ResourceDrawObserved` only on `OpeningScene` and match draw to session
revision and wait token. Read a bounded layout region and the logical windows, palette and roof at
the reset, fade and first populated draw. Observe actual Win32 client size and per-monitor DPI,
alongside the Godot logical viewport. Input routes through normal mapped key events.

Use `E` for the mapped Skip, `Enter` for a fresh Title gesture and a held `Shift` for Accelerate.
For the live resize, change the native client during the Intro2 text 4202 wait. For focus pause,
move focus to a second native window on the same test desktop with `runInBackground` disabled.
Read revision and simulation tick before and after the pause, then regain focus and read the next
advancing state. For Continue, publish a compatible disposable v6 field slot against the current
roles using the [Map3 commission consumer's controlled start and Save](../verification/map3-commission-save.md).
Use Map3 (32,13) with F609/F610 and the named carried party, then use a copy of the published slot
in a fresh process. Run the ordinary Witch dialogue, slot selection and next legal directional input. Compare
primary and backup bytes before launch and after the first step. Keep each run's launch, state,
geometry, input and exit observations in its isolated run directory.

## Native geometry and renderer resources

**Confirmed.** At the Intro2 reset, both planes are still at zero under black. At the first
fade entry and the first joined nonblack actor-only submission, logical A/B are both
(2688,768), the target is detached, and the actual B origin is (48,45). The live area is
(0,0)–(17,18) with no active roof, the palette base is `(3716,36)`, and at fade entry the
committed current pair is `(0,0)`. Both windows were closed at that entry. The first
positive Map65 load drew at the same origin under black before its fade became visible.

| Intro2 draw joined to live state | Original at 1920×1080 | HD at 3456×1944, resized to 2560×1440 at text 4202 |
| --- | --- | --- |
| Fade entry, instruction 10 | Tick 5074, brightness 0, 0 B draws | Tick 4, brightness 0, 0 B draws |
| First joined nonblack actor-only draw | Tick 5074, brightness 0.009, 0 B draws | Tick 8, brightness 0.225, 0 B draws |
| Actor-only text 4202 | Tick 5131, 0 B draws | Tick 61 before and after resize, 0 B draws |
| First joined positive B draw, instruction 21 | Tick 5361, brightness 0, 1,614 B draws | Tick 291, brightness 0, 1,614 B draws |
| First joined visible positive B draw, instruction 22 | Tick 5363, brightness 0.001 | Tick 296, brightness 0.010 |

The logical canvas is 1920×1080 throughout. The Map65 staged world clip is
(0,0,1536,1080). The king at (960,364) and three nearby actors fit within that clip.
The guard intersects its lower edge at (960,1036) with a 96×96 rectangle, the same
placement as the accepted source-order draw. The parked slot 0 is outside the clip and
the visible set contains only the five staged actors. During text, the panel is
(240,744,1440,304), the body is (264,768,1176,197), and portrait 32 is
(1464,768,192,256) with its texture submitted. The panel and portrait stay within the
logical canvas at both physical sizes. The two samples around resize share the wait token
and world projection. Original actors selected 24-pixel inputs and HD actors and the
first positive terrain selected 96-pixel resources.

In the HD run, the detached-to-guard switch at 88 → 90 kept logical B at (2688,1536),
delivered B at (48,93) and the king at (960,172). The later detached pan returned B
to (2688,768) before mapped Skip at 103, tick 2780. The held Skip key left Title waiting
with its release barrier, opening session and audio gone, and no mounted journey.
The released key followed by a new Confirm entered the Witch greeting. The empty
slot set matched before entry, at Title and after Quit. The 3456×1944 and 2560×1440
client measurements both reported DPI 216, PID 45080, native exit 0 and an empty Job.

## Opening completion, focus and Continue

**Confirmed.** A fresh ordinary 1920×1080 Original entry at DPI 216 drew Intro1 → Intro2 and
Intro3 → Intro4 in sequence. The first joined incoming draws for Intro2 and Intro4 were black.
At Intro3's negative control the reset selected (0,0)–(14,15), leaving logical B (0,0), drawn
B (−120,−3) and zero B draws. Slade entered the clip after the later reload at B (8064,384),
followed by 1,704 positive B draws under black. A single held `Shift` began in Intro1 and read
`held=true`, rate `3.0` during the Intro2 prefix and dialogue. It was released at Intro4's first
draw. All four acts then completed through their own clocks with opening result `completed`.
At Title, the opening session, audio and surface were released and the campaign had no live
session. A fresh Confirm entered Witch and the empty slot set matched before launch, at Title
and after mapped Quit. PID 46204, native exit 0 and empty Job.

The 1920×1080 HD reveal run moved actual native focus away during Intro2 instruction 10.
While unfocused for 350 ms, revision 38, tick 12 and wait token 30 stayed fixed and the opening
audio reported paused. Focus returned and the same fade advanced to tick 13. Mapped `E` skipped
at that tick. Title kept the release barrier while `E` was held. Opening audio and session
were removed and the journey stayed unmounted. Releasing `E` and pressing a new Confirm reached
Witch, which selected Continue for the prepared slot. Texts 225, 226 and 224 and the numbered
slot panel ran before the field mount. The settled Map3 snapshot at (32,13) matched the seed's
party, visit body, working layout, population, player, roof, flags, refuge, names, step counter,
text cursor and text settings. The next Left reached (31,13) and returned to ordinary field
input. Primary and backup matched their launch bytes at Title and after movement. The registered
seed remained in a separate disposable directory. PID 25312, DPI 216, native exit 0 and empty Job.

The serial 2-GiB SDK and 4-GiB native Jobs used the locked SDK and the registered Windows Godot
`4.7.2.stable.mono.official.ed1daf0bf`. The clean Debug consumer build and headless import exited
0. All three completed windowed journeys returned the adapter module ID
`b44b38e9-ddbd-4e86-9b89-80144da59035` through wire-v2 `hello`, matching the built PE. PE CodeView
and PDB IDs matched at `c9cfda1d-2451-4fde-88fc-92777c9efc92` and stamp `3349854005`.
The known two-instance ObjectDB exit warning was observed. State and draw data were sampled
without screenshots.

## Completed failures and limits

- The initial Original run reached Intro3 at the default rate before the 245-second
  observer deadline. It exited 1 with an empty Job and retained the Intro2 draws in
  the table. Its OS client measurement failed from outside the test desktop. Godot's
  own client read returned 1920×1080. Attaching the Win32 reader to the owned desktop
  recovered independent client measurements in later runs. A one-time wire
  `observe state` request repeated the accepted `NotSupportedException`; the direct
  structured capture remained available and supplied the table.
- The first HD focus attempt created the control window while it was shown. Godot refused
  `force_native` and the focus witness failed. The run reached Title with a semantic Skip.
  The older disposable Galam slot supplied for that run did not receive Continue default focus
  against the current roles. The copy remained byte-equal. The exact admission failure is
  **Unknown**. A current disposable v6 Map3 field slot was published for the follow-up.
- The tracked Map3 commissioning probe's calls at lines 139, 146, 178 and 204 expect a
  Boolean from the inherited `check()` that currently returns `void`, so its direct launch
  exited 1 at parse time. A scratch copy keeps the existing check output and returns the
  checked predicate at those sites. The same production Save and Quit route then published
  slot 3 and exited 0. The tracked probe and production host were read-only.
- Early runs of the new managed test exposed its missing catalog namespace, its missing
  sprite-delivery acknowledgement at Intro2 instruction 4 and overbroad assertions on
  the display enum at fade entry and inactive camera speeds at dialogue. The affected test
  and all 11 existing Castle lifecycle cases passed after those test corrections.

**Unknown:** Player judgment of the revised reveal, dialogue framing and pacing. The separate
cache-removal slice owns the cache-disabled comparison and prior-package compatibility decision.
