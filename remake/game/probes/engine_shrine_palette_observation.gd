extends "res://probes/engine_exploration_observation.gd"

# One ordinary Map34 zone entry from an external campaign start or seed.
# No scene jumps, flag edits or frame captures.
const FLASH_BASE := [0x266, 0x488, 0x244]
const BEFORE_FOURTH_REMAP := [0x02a, 0x2a2, 0x800]

var variant := OS.get_environment("SF2_SHRINE_PALETTE_CASE")
var output := OS.get_environment("SF2_EXPLORATION_OBSERVATION_OUTPUT")
var marks := {}
var skip_requested := false
var skip_observed := false
var initial_flags := []
var confirm_after := 0

func state() -> Dictionary:
    return JSON.parse_string(view.call("ReadObservationJson"))

func triplet(colors: Dictionary) -> Array:
    return [int(colors.red), int(colors.green), int(colors.blue)]

func sample(label: String, current: Dictionary) -> void:
    if marks.has(label): return
    var cue: Dictionary = current.presentationCue
    var row := {
        "label": label, "sessionId": current.sessionId, "tick": current.simulationTick,
        "cursor": current.cursor, "textId": current.textId, "wait": current.wait,
        "stop": current.stop, "map": current.map, "token": current.token,
        "colors": cue.paletteColors, "whiteOpacity": cue.whiteOpacity,
        "brightness": cue.paletteBrightness, "reducedFlash": cue.reducedFlash,
        "flashRestorations": cue.flashRestorations, "flashPulses": cue.flashPulses,
        "skip": current.dialogueSkip, "focused": root.has_focus(),
        "renderingMethod": RenderingServer.get_current_rendering_method(),
        "displayServer": DisplayServer.get_name(),
        "flags": current.flags, "failure": current.failure,
    }
    marks[label] = row
    samples.append(row)

func verify_route() -> void:
    if not _require(marks.has("explosion flash") and marks.has("post-quake restore")
            and marks.has("free exploration"), "Flash, post-quake restoration and final control were observed"): return
    var flash: Dictionary = marks["explosion flash"]
    var restore: Dictionary = marks["post-quake restore"]
    var final: Dictionary = marks["free exploration"]
    _check(triplet(flash.colors) == FLASH_BASE, "The flash displays the fourth remap target")
    _check(restore.tick - restore.colors.startedAt >= 32 and
        triplet(restore.colors) == BEFORE_FOURTH_REMAP, "The post-quake transition settles to the earlier snapshot")
    _check(triplet(final.colors) == BEFORE_FOURTH_REMAP and
        final.colors.startedAt == restore.colors.startedAt and final.colors.texture == flash.colors.texture and
        final.colors.material == flash.colors.material, "The same lookup texture carries the restored colors into play")
    _check(final.whiteOpacity == 0 and final.brightness == 1 and final.cursor == null,
        "Free exploration returns with normal brightness and no flash or scene cursor")
    _check(not initial_flags.has(784.0) and not initial_flags.has(802.0) and
        final.flags.has(784.0) and final.flags.has(802.0), "The ordinary caller writes both completion flags")
    _check(skip_observed == (variant == "skip"), "Only the independent skip route ran the dialogue skip")
    _check(restore.textId == null or int(restore.textId) < 3271, "The settled restore precedes message 3271")

func _require(condition: bool, message: String) -> bool:
    _check(condition, message)
    return condition

func run_shrine() -> void:
    var deadline := Time.get_ticks_msec() + 20000
    root.grab_focus()
    while Time.get_ticks_msec() < deadline:
        view = host.get_node_or_null("ExplorationSessionView")
        if is_instance_valid(view) and state().get("canWaitAtInput") and root.has_focus(): break
        await process_frame
    if not _require(is_instance_valid(view) and root.has_focus(), "Mapped input on the isolated game window is focused"): return
    var current := state()
    sample("controlled entry", current)
    if not _require(current.map == "map-34" and current.canWaitAtInput and current.failure == null,
            "Controlled campaign start reaches ordinary shrine movement"): return
    initial_flags = current.flags
    await _press(KEY_UP)

    deadline = Time.get_ticks_msec() + (120000 if variant == "skip" else 240000)
    while Time.get_ticks_msec() < deadline:
        current = state()
        if not _require(current.failure == null and current.map == "map-34", "Shrine play reaches no runtime failure or map departure"): return
        var cursor = current.cursor
        var instruction := int(cursor.Instruction) if cursor != null and cursor.Program == "cs-5b6c0" else -1
        var cue: Dictionary = current.presentationCue
        var colors = cue.paletteColors
        if current.dialogueSkip != null and not skip_observed:
            skip_observed = true
            sample("dialogue skip active", current)
        if instruction == 491 and cue.kind == "FlashWhite" and cue.whiteOpacity > 0 and colors != null:
            sample("explosion flash", current)
        if instruction >= 654 and colors != null and colors.startedAt == current.display.Colors.StartedAt and colors.tick - colors.startedAt >= 32:
            sample("post-quake restore", current)
        if marks.has("post-quake restore") and current.stop == "PlayerInput" and current.canWaitAtInput:
            sample("free exploration", current)
            break

        if (variant == "skip" and not skip_requested and instruction >= 0 and instruction < 20
                and current.wait in ["DialogueWait", "W1TextWait", "FieldTextWait"]):
            skip_requested = true
            await _press(KEY_X)
        elif current.dialogueSkip == null and (current.canWaitForText or current.w1 != null or
                current.fieldText != null and current.fieldText.LogicalDone):
            if Time.get_ticks_msec() >= confirm_after:
                confirm_after = Time.get_ticks_msec() + 35
                await _press(KEY_ENTER)
        await process_frame

    sample("last state", current)
    verify_route()

func _run() -> void:
    if output.is_empty() or variant not in ["normal", "skip"]:
        push_error("Select an output path and a shrine palette observation case")
        quit(2)
        return
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    await process_frame
    await run_shrine()
    var file := FileAccess.open(output, FileAccess.WRITE)
    file.store_string(JSON.stringify({"passed": failures.is_empty(), "failures": failures, "samples": samples}, "  "))
    file.close()
    # The operator drives the ordinary system-menu Quit after reading the receipt.
