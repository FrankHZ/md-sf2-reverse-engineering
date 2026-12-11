# Opening camera without the outgoing-view cache

[Issue #2845](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2845) ·
[Camera composition owner and rollback](../application/camera-composition-review.md#opening-rollback-and-cache-comparison)

## Compared behavior

**Confirmed, selected remake.** Both builds resolved the same four-role selection from the registered
media root. The opening was `hd-staged-v1`. Readback placed Intro2's map reset at 7, one black tick
at 8, the blank-layout reload at (7,2) at 9 and `FadeIn` at 10. The positive terrain load remains at
20. Intro3 retained its reset at 6, fade at 8 and reload at 9. The pre-removal helper was called by
the direct logical draw only. Outside the opening it returned the live view. Its same-area
condition excluded Intro3's reset. No other runtime consumer read the cached state.

The comparison used the clean cache-enabled Debug module at
`cbe920af7824ffe195d938f3207ea1c2bf41a1b6` and a clean cache-free Debug rebuild of the adapter
sources in this change. The baseline played Intro2 through `--opening-act 2`. The final HD run
started through ordinary four-act entry. The final Original run also used ordinary entry and
skipped at the first joined nonblack actor draw in Intro2. Each run used a fresh empty save root.

| Run | Actual native client at DPI 216 | Logical draw viewport | Title outcome |
| --- | --- | --- | --- |
| Cache enabled, HD | 3456×1944 | 1920×1080 | Mapped Skip after the return pan |
| Cache free, HD | 3456×1944, then 2560×1440 at text 4202 | 1920×1080 | Natural completion |
| Cache free, Original | 1920×1080 | 1920×1080 | Mapped Skip during the actor reveal |

### Intro2

The two HD runs agreed at the joined draw boundaries below. For the actor reveal the Original
run matched the HD logical view, actual origin, actor rectangles and clip, and selected 24-pixel
actor resources. The HD actor resources were 96 pixels. Intro2 submitted the B plane in these
samples. The logical A position was also read at each boundary.

| Boundary | Live A and B | Actual B origin | Observed submission |
| --- | --- | --- | --- |
| Black reset, 8 | (0,0) | (−120,−3) | Zero B draws |
| Fade entry and first nonblack actor draw, 10 | (2688,768), detached | (48,45) | Zero B draws, both windows closed |
| Actor-only dialogue 4202, 14 | (2688,768), detached | (48,45) | Zero B draws, portrait 32 submitted |
| First populated draw after reset, 21 | (2688,768), detached | (48,45) | 1,614 B draws at brightness zero, before the visible fade at 22 |
| Detached wait to guard follow, 88 → 90 | (2688,1536), target detached → slot 3 | (48,93) at both draws | King at (960,172) at both draws |
| Return pan, 103 | (2688,768), detached | (48,45) | Settled camera at the dialogue framing |

The reset area is (0,0)–(17,18). At fade entry the sampled layout is zeroed, the roof is inactive,
the palette base pair is (3716,36) and its current pair is (0,0). The world clip for the reveal is
(0,0,1536,1080). Slots 1–5 intersect it and the parked slot 0 is outside. The king is at (960,364)
and the guard's 96×96 rectangle at (960,1036) intersects the lower edge. At text 4202, the panel
(240,744,1440,304), body (264,768,1176,197) and portrait (1464,768,192,256) stayed within the
logical viewport. Both sizes joined the same dialogue wait with identical actor geometry and
window rectangles.

### Intro3 and Title

In the ordinary HD entry, the first joined draws at Intro1 → Intro2 and Intro3 → Intro4 had
brightness zero. Intro3 moved from area (15,0)–(32,12) to (0,0)–(14,15) at its reset. Its first
nonblack fade draw had logical A (0,6144), logical B (0,0), drawn B (−120,−3) and zero terrain
draws. Slade was outside the clip. The later reload restored logical B (8064,384) and drawn
B (384,21). Slade's rectangle entered
at (960,556) on the blank layout before text 4215. The later positive Map42 load submitted 1,704 B
draws while black. The following camera targeted Slade.

Natural completion and mapped Skip both released the opening view, session and audio. Title
started `MUSIC_TITLE` with the journey unmounted. Holding Skip kept the release barrier at Title.
Releasing it left Title waiting for a new gesture. A fresh mapped Enter reached Witch dialogue,
and ordinary mapped inputs selected Quit. Each run exited 0 with an empty native Job and an empty
save slot set. Focus pause, Accelerate semantics and the prepared-slot Continue route remain
covered by the [candidate observations](opening-camera-composition.md#opening-completion-focus-and-continue)
accepted at `d279c7d7f147186df2fa9601b6dbcadfe8045904`.

## Reproduction and build identity

Use isolated Windows checkouts or serial builds from the two source revisions. Load
`./local/private-inputs.ps1` in the launching PowerShell, force the SDK PATH opt-out,
and use checkout-local NuGet, UV and TEMP state. Restore, rebuild and import with the
[locked workflow](../development-and-verification.md#locked-net-workflow) and
[bounded Job launcher](../application/campaign-ending-publication.md#reproducing-the-readback).
The SDK and Godot versions were .NET 10.0.204 and `4.7.2.stable.mono.official.ed1daf0bf`.

~~~powershell
uv sync --locked
Push-Location remake
& $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode --disable-parallel -m:1 -nr:false -p:UseSharedCompilation=false -p:NuGetAudit=false
& $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj -c Debug --no-restore -t:Rebuild -m:1 -nr:false -p:UseSharedCompilation=false -p:NuGetAudit=false
# Run Release for the final adapter as well.
& $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj -c Release --no-restore -t:Rebuild -m:1 -nr:false -p:UseSharedCompilation=false -p:NuGetAudit=false
Pop-Location
& $env:GODOT_BIN --headless --path remake/game --editor --import --quit
~~~

Both Debug rebuilds and the final Release rebuild had zero warnings and errors. The initial editor
import exited 0. SDK processes used a serial 2 GiB Job. Keep the baseline adapter DLL, portable PDB
and corresponding C# sources before replacing the build. For each native run, join the suspended
root PID and raw wire-v2 `hello` to the PE MVID. Match the CodeView GUID and stamp against the
portable PDB ID, and match the PDB document checksums for the two changed C# files with the built
source bytes.

| Build | Adapter PE MVID | Matching CodeView and PDB ID | Native PID |
| --- | --- | --- | --- |
| Cache enabled | `8ce118ad-1692-48e9-860e-c98ef0e30fd1` | `973fef7c-3ba5-4a02-a00a-6e23d27e9e3a` / 3352815850 | 22764 |
| Cache free | `d229819c-dab2-4c4a-b378-f9fc3379b6a9` | `c94e760c-09b2-42e6-9802-625397900491` / 3719447136 | 7964 (HD), 42392 (Original) |

Use `remake/tools/debug_dev.py` with the registered GUI Godot, Dummy audio, an unused loopback port,
a new external run directory per process and the tracked `--selection
remake/docs/content/metadata/selection.json`. Set `graphicsMode` to `hd` or `original` in the
disposable input settings. Use `--opening-act 2 --resolution 3456x1944` for the baseline,
`--entry --resolution 3456x1944` for the HD sequence and `--entry --resolution 1920x1080` for
the Original Skip. Use a serial 4 GiB Job and the [native draw bridge procedure](camera-composition-audit.md#native-reproduction-and-exits).
The scratch bridge adds `--script` ahead of Godot's user-argument delimiter, loads `Main.tscn`
and connects `ResourceDrawObserved` only on `OpeningScene`. From that callback read
`ReadCapturePrefix` for the program and instruction and `ReadCaptureState(false, false)`
for the draw joined by revision and wait token. Read the first samples by instruction and
black/visible state across Intro2 0–24 and 65–105, Intro3 0–30, and the first draw of each act.
Read a bounded layout region at the reset, reveal and positive load. Resample text 4202 on
the same wait after changing the client size. Read Win32 `GetClientRect` and `GetDpiForWindow`
from a reader on the owned desktop with per-monitor-v2 awareness.

Use the tracked opening startup probe's mapped `InputEventKey` gesture pattern. Hold Shift at
3× in HD up to the reported Skip or the first Intro4 draw. The baseline uses `E` on the return
pan at 103. The Original pass uses `E` on the first joined actor-only nonblack draw at 10.
On Title, release `E` before a new Enter, then use ordinary Witch navigation to Quit. Capture
host opening and entry state at the release boundary and after the new gesture. Read the held
process exit code and Job process count. This procedure samples state and draw submissions.

## Completed failures and limits

The first baseline observer launch exited 1 at GDScript parse time because the text-wait predicate
used type inference on a dictionary value. The Job was empty after exit. An explicit Boolean
annotation recovered the observation before the baseline module was replaced. The first HD four-act
attempt captured Intro2, the resize and the Intro3 seam, then exited 1 at the 235-second observer
deadline before recording Intro4. The retry used the same adapter, a 415-second observer deadline
and a mapped Shift hold after the opening view had mounted. The observer read the hold at 3×.
The original attempts and their clean Job teardowns were retained for review.

The successful HD four-act run logged the existing Godot ObjectDB shutdown warning with four
instances. The interrupted HD run reported two. The baseline HD and Original Skip runs had empty
stderr. The warning's instance identities and cause remain **Unknown**.
[Native shutdown boundary](../quickstart.md#troubleshooting)

**Unknown:** player judgment of composition, pacing and comfort. The voyage and ending samples
and the general `ScenePalette` projection policy remain with their existing owners. Historical
`hd-v1` composition is supported by the version-paired renderer and selection in the rollback
owner.
