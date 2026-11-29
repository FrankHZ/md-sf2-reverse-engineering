extends "res://probes/engine_exploration_observation.gd"

# Drive ordinary Main through mapped events. Keep only compact stop-boundary observations.
var variant := OS.get_environment("SF2_DIALOGUE_SKIP_CASE")
var latest_sequence := -1
var stops: Array = []
var handoffs: Array = []
var began := Time.get_ticks_msec()

func facts() -> Dictionary:
    if not is_instance_valid(view):
        view = host.find_child("ExplorationSessionView", true, false)
    if not is_instance_valid(view): return {}
    return JSON.parse_string(view.call("ReadObservationJson"))

func receipt(json: String) -> void:
    var result: Dictionary = JSON.parse_string(json)
    for row in result.get("observations", []):
        if int(row.Sequence) <= latest_sequence: continue
        if row.Kind == "dialogue-skip-stopped":
            stops.append(row.Detail)
        if row.Kind == "map-transferred" or row.Kind == "program-instruction" and row.Detail == "LoadSceneMap":
            handoffs.append([row.Kind, row.Detail])
        latest_sequence = int(row.Sequence)

func wait_until(predicate: Callable, label: String, seconds := 60.0) -> bool:
    var deadline := Time.get_ticks_msec() + int(seconds * 1000)
    while Time.get_ticks_msec() < deadline:
        var current := facts()
        if current.get("failure") != null:
            _check(false, label + ": " + str(current.failure))
            return false
        if not current.is_empty() and predicate.call(current): return true
        await process_frame
    var current := facts()
    _check(false, label + ": deadline, state " + str(current.get("map")) + " " + str(current.get("wait")))
    return false

func sample(label: String, current: Dictionary) -> void:
    var row := {"label":label, "focused":root.has_focus(), "elapsedMs":Time.get_ticks_msec() - began,
        "skipStops":stops.duplicate(), "handoffs":handoffs.duplicate()}
    for key in ["map", "wait", "cursor", "callers", "textId", "flags", "entities", "mainSeed", "thinkingSeed",
        "randomSeedCopy", "simulationTick", "party", "partyLists", "itemCustody", "gold", "logicalView", "logicalText",
        "textWindow", "portraitWindow", "music", "hint", "dialogueSkip", "dialogueSkipRequiresRelease",
        "menuEntryPending", "canWaitForChoice", "canWaitAtInput", "failure"]:
        row[key] = current.get(key)
    if variant.begins_with("dock-"):
        row.layout = []
        for y in range(0, 64, 4):
            var region: Dictionary = view.call("ReadLayoutRegion", 0, y, 64, 4)
            row.layout.append_array(region.words)
    else:
        row.dialoguePanel = current.get("dialoguePanel")
    samples.append(row)

func focus_cancel() -> void:
    var other := Window.new()
    other.hide()
    other.force_native = true
    other.transient = true
    other.title = "Dialogue skip focus witness"
    other.size = Vector2i(240, 100)
    root.add_child(other)
    cancel_event(true)
    if not await wait_until(func(s): return s.dialogueSkip != null, "request before focus transfer", 1): return
    other.show()
    other.grab_focus()
    if not await wait_until(func(s): return not root.has_focus() and s.dialogueSkip == null, "focus disarms the request", 2): return
    sample("focus lost", facts())
    _check(stops == ["cancelled"] and facts().wait != "ChoiceWait", "focus loss preserves the in-flight prefix")
    other.hide()
    root.grab_focus()
    if not await wait_until(func(_s): return root.has_focus(), "focus returns", 2): return
    other.queue_free()
    cancel_event(true, true)
    await process_frame
    _check(facts().dialogueSkip == null, "held echo after focus loss cannot restart")
    cancel_event(false)
    if not await wait_until(func(s): return s.wait == "ChoiceWait", "ordinary work resumes to the choice", 55): return
    cancel_event(true)
    cancel_event(false)
    if not await wait_until(func(s): return s.canWaitAtInput, "fresh Back after focus return", 8): return
    sample("focus returned", facts())

func disconnect_cancel() -> void:
    cancel_event(true)
    if not await wait_until(func(s): return s.dialogueSkip != null, "request before device loss", 1): return
    # Deliver the host's normal device-loss notification. Physical unplug is a separate check.
    Input.joy_connection_changed.emit(0, false)
    _check(facts().dialogueSkip == null and stops == ["cancelled"], "device loss disarms the request")
    cancel_event(true)
    await process_frame
    _check(facts().dialogueSkip == null, "same button press cannot rearm")
    cancel_event(false)
    if not await read_until(func(s): return s.wait == "ChoiceWait", "ordinary control after device loss"): return
    cancel_event(true)
    cancel_event(false)
    if not await wait_until(func(s): return s.canWaitAtInput, "fresh Back after device loss", 8): return
    sample("device loss recovered", facts())

func reading(current: Dictionary) -> bool:
    return current.wait == "DialogueWait" or current.canWaitForText or current.get("w1") != null or (
        current.get("fieldText") != null and current.fieldText.LogicalDone)

func shift_event(pressed: bool) -> void:
    var event := InputEventKey.new()
    event.keycode = KEY_SHIFT
    event.pressed = pressed
    Input.parse_input_event(event)
    Input.flush_buffered_events()

func read_until(predicate: Callable, label: String, accelerate := false) -> bool:
    var deadline := Time.get_ticks_msec() + 60000
    var held := false
    while Time.get_ticks_msec() < deadline:
        var current := facts()
        if current.failure != null:
            _check(false, label + ": " + str(current.failure))
            return false
        if predicate.call(current):
            if held: shift_event(false)
            return true
        if accelerate:
            var eligible: bool = current.acceleration.allowed and not reading(current)
            if eligible != held:
                shift_event(eligible)
                held = eligible
        if current.dialogueSkip == null and reading(current):
            await _press(KEY_ENTER)
        else: await process_frame
    sample("deadline: " + label, facts())
    _check(false, label + ": deadline")
    return false

func at_tile(current: Dictionary, map: String, x: int, y: int) -> bool:
    if current.map != map or not current.canWaitAtInput: return false
    for actor in current.entities:
        if actor.id == "entity-0":
            return int(actor.x) == x * 384 and int(actor.y) == y * 384 and not actor.moving
    return false

func verify_retained_field() -> void:
    var before_bytes := RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TEXTURE_MEM_USED)
    if not await read_until(func(s): return not s.presentation.transition.is_empty(), "retained dock draw"): return
    var outgoing := view.get_node("OutgoingField") as CanvasGroup
    var tick = facts().simulationTick
    paused = true
    await RenderingServer.frame_post_draw
    var visible_calls := root.get_render_info(Viewport.RENDER_INFO_TYPE_CANVAS, Viewport.RENDER_INFO_DRAW_CALLS_IN_FRAME)
    outgoing.hide()
    await RenderingServer.frame_post_draw
    await RenderingServer.frame_post_draw
    var hidden_calls := root.get_render_info(Viewport.RENDER_INFO_TYPE_CANVAS, Viewport.RENDER_INFO_DRAW_CALLS_IN_FRAME)
    outgoing.show()
    outgoing.queue_redraw()
    await RenderingServer.frame_post_draw
    await RenderingServer.frame_post_draw
    var restored_calls := root.get_render_info(Viewport.RENDER_INFO_TYPE_CANVAS, Viewport.RENDER_INFO_DRAW_CALLS_IN_FRAME)
    var stopped := facts()
    paused = false
    _check(stopped.simulationTick == tick and visible_calls > hidden_calls and restored_calls > hidden_calls,
        "outgoing canvas draws again after invalidation while story time is paused")
    samples.append({"label":"canvas invalidation", "visible":visible_calls, "hidden":hidden_calls, "restored":restored_calls})
    var field := view as CanvasItem
    var start_alpha := outgoing.self_modulate.a
    _check(outgoing.top_level and outgoing.material == null and is_equal_approx(start_alpha, 1.0),
        "the retained world starts on the opaque built-in canvas group")
    var middle := {}
    var deadline := Time.get_ticks_msec() + 8000
    while is_instance_valid(outgoing) and outgoing.is_visible_in_tree() and Time.get_ticks_msec() < deadline:
        await RenderingServer.frame_post_draw
        if not is_instance_valid(outgoing) or not outgoing.is_visible_in_tree(): break
        var alpha := outgoing.self_modulate.a
        if middle.is_empty() and alpha >= 0.25 and alpha <= 0.75:
            var tint := field.modulate * field.self_modulate
            middle = {"outgoingAlpha": alpha, "fade": field.modulate.r, "incomingRgb": [tint.r, tint.g, tint.b],
                "textureBytes": RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TEXTURE_MEM_USED)}
            _check(tint.is_equal_approx(Color.WHITE) and is_equal_approx(1.0 - alpha, field.modulate.r),
                "one group opacity and a neutral incoming world give complementary weights")
    var released := not is_instance_valid(outgoing) or not outgoing.is_visible_in_tree()
    _check(not middle.is_empty() and released and field.self_modulate.is_equal_approx(Color.WHITE)
        and field.modulate.is_equal_approx(Color.WHITE), "incoming field reaches full strength after release")
    samples.append({"label":"dock dissolve", "startAlpha":start_alpha, "mid":middle, "released":released,
        "endFade":field.modulate.r, "endSelf":field.self_modulate.r, "beforeTextureBytes":before_bytes,
        "arrivedTextureBytes":RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TEXTURE_MEM_USED)})

func docks() -> void:
    var replacement := variant in ["dock-voyage-skip", "dock-voyage-hold"]
    var fast := variant in ["dock-skip", "dock-voyage-skip"]
    var sea_reading := func(s): return reading(s) and (
        (s.map == "voyage-sea" and s.textId == 2230) if replacement else s.map == "map-73")
    var passage_stop := "segment-boundary" if replacement else "warp-admission"
    if not await wait_until(func(s): return at_tile(s, "map-44", 11, 14), "ordinary path to the docks counter"): return
    await _press(KEY_LEFT)
    if not await wait_until(func(s): return at_tile(s, "map-44", 11, 14), "face the captain", 8): return
    var original_flags: Array = facts().flags
    for accept in [false, true]:
        await _press(KEY_ENTER)
        if not await read_until(func(s): return s.canWaitForChoice, "captain's choice"): return
        await _press(KEY_LEFT if accept else KEY_RIGHT)
        await _press(KEY_ENTER)
        if not accept:
            if not await read_until(func(s): return at_tile(s, "map-44", 11, 14), "No returns to the docks"): return
            _check(facts().flags == original_flags, "No leaves the docks progress alone")
    if not await read_until(func(s): return s.map == "map-44" and s.textId == 1020 and reading(s), "boarding reading"): return
    sample("boarding", facts())
    if fast:
        cancel_event(true)
        if not await wait_until(func(s): return s.dialogueSkip != null, "boarding request", 2): return
        if replacement:
            if not await wait_until(sea_reading, "landing order with Cancel held"): return
            var reading_token = facts().token
            cancel_event(true, true)
            await process_frame
            _check(reading(facts()) and facts().textId == 2230 and facts().token == reading_token,
                "held Cancel and echo leave the common landing order live")
        cancel_event(false)
        if replacement and not await wait_until(func(s):
            return not s.dialogueSkipRequiresRelease and not s.skipRequiresRelease,
            "neutral input at the landing order", 2): return
        if not await wait_until(sea_reading, "voyage reading"): return
        _check(stops == [passage_stop], "boarding skip stops at the selected passage boundary")
    else:
        if replacement: await verify_retained_field()
        if not await read_until(sea_reading, "voyage reading"): return
    if replacement and not fast:
        var before_pause := facts()
        paused = true
        await create_timer(0.2, true).timeout
        var after_pause := facts()
        paused = false
        _check(before_pause.simulationTick == after_pause.simulationTick and before_pause.token == after_pause.token,
            "paused landing order preserves its tick and input")
    sample("voyage", facts())
    _check(facts().dialogueSkip == null and 74.0 not in facts().flags and 640.0 not in facts().flags and
        700.0 not in facts().flags, "voyage reading remains with departure flags committed")
    if fast:
        cancel_event(true)
        if not await wait_until(func(s): return s.dialogueSkip != null, "fresh voyage request", 2): return
        cancel_event(false)
        if not await wait_until(func(s): return at_tile(s, "map-14", 40, 8), "landed control"): return
        _check(stops == [passage_stop, "field-input"], "voyage ends at first control")
    elif not await read_until(func(s): return at_tile(s, "map-14", 40, 8), "landed control", variant in ["dock-hold", "dock-voyage-hold"]): return
    _check(700.0 in facts().flags, "voyage completion sets F700")
    sample("landed", facts())
    await _press(KEY_DOWN)
    if not await wait_until(func(s): return at_tile(s, "map-14", 40, 9), "one legal ship step", 8): return
    sample("ship step", facts())

func cancel_event(pressed: bool, echo := false) -> void:
    if variant in ["pad", "disconnect"]:
        var event := InputEventJoypadButton.new()
        event.button_index = JOY_BUTTON_B
        event.pressed = pressed
        Input.parse_input_event(event)
    else:
        var event := InputEventKey.new()
        event.keycode = KEY_Q if variant == "remap" else KEY_ENTER if variant == "swap" else KEY_ESCAPE
        event.pressed = pressed
        event.echo = echo
        Input.parse_input_event(event)
    Input.flush_buffered_events()

func _run() -> void:
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    if not await wait_until(func(s): return s.canWaitAtInput, "authored start"): _finish(); return
    view.connect("SessionResultObserved", receipt)
    if not root.has_focus(): root.grab_focus()
    if not await wait_until(func(_s): return root.has_focus(), "mapped-input focus", 2): _finish(); return
    if variant.begins_with("dock-"):
        await docks()
        _finish()
        return
    await _press(KEY_ESCAPE if variant == "swap" else KEY_ENTER)
    var hint_text := "跳过本段对白" if variant == "zh" else "Skip dialogue"
    if not await wait_until(func(s): return s.wait == "DialogueWait" and s.hint.contains(hint_text),
            "field reading and mapped hint", 8): _finish(); return
    sample("reading", facts())
    if variant == "focus":
        await focus_cancel()
        _finish()
        return
    if variant == "disconnect":
        await disconnect_cancel()
        _finish()
        return

    if variant == "normal":
        await _press(KEY_ENTER)
    else:
        cancel_event(true)
    if not await wait_until(func(s): return s.wait == "ChoiceWait", "choice reached", 8): _finish(); return
    sample("choice", facts())
    if variant != "normal":
        _check(stops == ["decision"], "one skip ends at the decision")
        _check(facts().dialogueSkipRequiresRelease, "held source requires release")
        cancel_event(true, true)
        await process_frame
        _check(facts().wait == "ChoiceWait" and 10.0 not in facts().flags, "repeat cannot select")
        cancel_event(false)
        await process_frame
        await process_frame
        _check(not facts().dialogueSkipRequiresRelease, "release clears the field guard")

    cancel_event(true)
    cancel_event(false)
    if not await wait_until(func(s): return s.canWaitAtInput, "fresh Back returns field control", 8): _finish(); return
    _check(facts().flags.is_empty(), "Back did not adopt the Yes route")
    _check(host.find_child("SystemMenuView", true, false) == null, "no input reached the system menu")
    sample("returned", facts())
    _finish()
