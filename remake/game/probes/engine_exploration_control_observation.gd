extends "res://probes/engine_exploration_observation.gd"

# Small authored host witness. All gameplay arrives through mapped InputEvents.
var requests := 0
var last_sequence := -1
var unknowns: Array = []
var inputs: Array = []
var identity := ""
var began := Time.get_ticks_msec()
var ended := false
var unavailable: Array = []
var focus_requested := false
var intentional_focus := false
var interrupted_hold := false
var held_keys: Dictionary = {}
var held_axis := false
var cadence: Array = []
var measuring := false
var was_moving := false
var control_case := OS.get_environment("SF2_CONTROL_CASE")
var random_zone := control_case.begins_with("random-zone")
var random_checks: Array = []

func stop_unavailable(message: String) -> bool:
    if not ended:
        unavailable.append(message)
        _finish()
    return false

func require(ok: bool, message: String) -> bool:
    if ended: return false
    if not intentional_focus and (interrupted_hold or not root.has_focus()):
        return stop_unavailable("Focus invalidated observation: " + message)
    if not ok:
        failures.append(message)
        _finish()
    return ok

func focus_ready(label: String) -> bool:
    if ended: return false
    if Time.get_ticks_msec() - began > 180000:
        return require(false, "180-second observer deadline")
    if intentional_focus: return true
    if interrupted_hold:
        return stop_unavailable("External focus loss interrupted held input: " + label)
    if not root.has_focus():
        if focus_requested: return stop_unavailable("Root lost focus again: " + label)
        focus_requested = true
        root.grab_focus() # At most one unplanned request; never fight another window.
        var deadline := Time.get_ticks_msec() + 1000
        while not root.has_focus() and Time.get_ticks_msec() < deadline:
            await process_frame
        await process_frame
        if not root.has_focus(): return stop_unavailable("Root focus unavailable: " + label)
    return true

func wait_until(test: Callable, label: String, seconds := 3.0, environment := false) -> bool:
    var deadline := Time.get_ticks_msec() + int(seconds * 1000)
    while Time.get_ticks_msec() < deadline:
        if not await focus_ready(label): return false
        if is_instance_valid(view) and not require(state().failure == null, "healthy session: " + label): return false
        if test.call(): return true
        await process_frame
    if environment: return stop_unavailable(label)
    return require(false, "Deadline waiting for " + label)

func tap(code: Key) -> bool:
    if not await key(code, true): return false
    return await key(code, false)

func text_ready() -> bool:
    return await wait_until(func(): return state().visibleCharacters < 0 or state().visibleCharacters >= state().totalCharacters, "actual text reveal")

func observe(node: Node) -> void:
    if node.has_signal("SessionResultObserved") and not node.is_connected("SessionResultObserved", result_observed):
        node.connect("SessionResultObserved", result_observed)

func result_observed(json: String) -> void:
    var result: Dictionary = JSON.parse_string(json)
    var moved := false
    for event in result.get("observations", []):
        if int(event.Sequence) <= last_sequence: continue
        if event.Kind == "movement-requested":
            requests += 1
            moved = true
        if random_zone and event.Kind in ["random-battle-deferred", "random-battle-requested"]:
            var current := state()
            random_checks.append({"kind":event.Kind, "battle":event.Detail, "steps":current.stepCounter,
                "seed":current.mainSeed, "direction":current.movementDirection, "targetY":player().targetY,
                "requests":requests})
        last_sequence = int(event.Sequence)
    if measuring and is_instance_valid(view):
        var current := state()
        var actor := player()
        var moving: bool = actor.moving
        if moved or was_moving and not moving:
            cadence.append({"kind":"submit" if moved else "complete", "usec":Time.get_ticks_usec(),
                "frame":Engine.get_process_frames(), "tick":current.simulationTick,
                "direction":current.movementDirection,
                "x":actor.x, "y":actor.y, "targetX":actor.targetX, "targetY":actor.targetY,
                "ready":current.canWaitAtInput})
        was_moving = moving

func state() -> Dictionary:
    return JSON.parse_string(view.call("ReadObservationJson"))

func record(label: String) -> Dictionary:
    var s := state()
    samples.append({"label":label, "requests":requests, "state":s})
    require(s.failure == null and s.sessionId == identity, "healthy same-session " + label)
    return s

func key(code: Key, pressed: bool, echo := false, flush := false) -> bool:
    if not await focus_ready("mapped key edge"): return false
    inputs.append({"key":code, "pressed":pressed, "echo":echo, "flush":flush, "focused":root.has_focus(), "frame":Engine.get_process_frames()})
    var event := InputEventKey.new()
    event.keycode = code
    event.pressed = pressed
    event.echo = echo
    if pressed: held_keys[code] = true
    else: held_keys.erase(code)
    Input.parse_input_event(event)
    if flush: Input.flush_buffered_events()
    await process_frame
    await process_frame
    return await focus_ready("mapped key delivery")

func rest(seconds := 0.35) -> bool:
    var deadline := Time.get_ticks_msec() + int(seconds * 1000)
    while Time.get_ticks_msec() < deadline:
        if not await focus_ready("bounded hold interval"): return false
        await process_frame
    return true

func inert(label: String) -> bool:
    var before := requests
    if not await rest(): return false
    if not require(requests == before, "no new Move after " + label): return false
    record(label)
    return not ended

func settle() -> bool:
    return await wait_until(func(): return state().canWaitAtInput, "motion completion")

func player() -> Dictionary:
    for entity in state().entities:
        if entity.id == ("entity-0" if random_zone else "traveler"): return entity
    return {}

func action_bar_summary() -> String:
    var obs: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson")).actionBar
    return str(obs.summary) if obs.visible else ""

func face_npc() -> bool:
    if not await settle(): return false
    for attempt in range(8):
        var actor := player()
        var x := int(actor.x) / 384
        var y := int(actor.y) / 384
        if x == 1 and y == 1: break
        if not await tap(KEY_D if x < 1 else KEY_A if x > 1 else KEY_J if y < 1 else KEY_W): return false
        if not await settle(): return false
    if not await tap(KEY_D): return false
    if not await settle(): return false
    return require(action_bar_summary().contains("Talk"), "facing the real event shows mapped Talk in ActionHintBar")

func lifecycle(kind: String) -> bool:
    if not await key(KEY_J, true): return false
    if not await rest(0.3): return false
    if kind == "hidden": view.hide()
    else: paused = true
    var before := requests
    if not await rest(): return false
    if not require(requests == before, kind + " suspends movement"): return false
    if kind == "hidden": view.show()
    else: paused = false
    if not await inert(kind + " return with old key held"): return false
    if not await key(KEY_J, false): return false
    before = requests
    if not await tap(KEY_W): return false
    if not await settle(): return false
    return require(requests == before + 1, kind + " fresh direction restores movement")

func native_focus() -> bool:
    if not await key(KEY_J, true): return false
    if not await rest(0.3): return false
    var other := Window.new()
    other.hide()
    other.force_native = true
    other.transient = true
    other.title = "Exploration control focus witness"
    other.size = Vector2i(240, 100)
    root.add_child(other)
    intentional_focus = true
    other.show()
    other.grab_focus()
    if not await wait_until(func(): return other.has_focus() and not root.has_focus(), "native focus transfer unavailable", 1.0, true): return false
    if not await inert("observed native focus loss"): return false
    other.hide()
    root.grab_focus() # Planned return from the focus witness window.
    if not await wait_until(func(): return root.has_focus(), "native root focus return unavailable", 1.0, true): return false
    intentional_focus = false
    other.queue_free()
    if not await inert("native focus return with old injected key held"): return false
    if not await key(KEY_J, false): return false
    var before := requests
    if not await tap(KEY_W): return false
    if not await settle(): return false
    if not require(requests == before + 1, "fresh input after focus return"): return false
    unknowns.append("Keys/pad events are injected; physical device release across OS focus loss is not observed")
    return true

func _run() -> void:
    node_added.connect(observe)
    root.size = Vector2i(1920, 1080)
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    await process_frame
    await process_frame
    view = host.get_node_or_null("ExplorationSessionView")
    if view == null:
        samples.append({"label":"startup", "labels":host.find_children("*", "Label", true, false).map(func(node): return node.text)})
        require(false, "ordinary exploration host mounted")
        return
    if not await focus_ready("startup"): return
    root.focus_exited.connect(func():
        if not intentional_focus and (not held_keys.is_empty() or held_axis): interrupted_hold = true)
    identity = state().sessionId
    if random_zone:
        if not await settle(): return
        await walk_random_zone()
        return
    if not require(state().canWaitAtInput, "authored field input"): return
    # The field hint now shows Talk/Party, not movement controls. Read installed remaps
    # from their actual input authority, then exercise both removed and replacement keys.
    var down_keys = InputMap.action_get_events("sf2_down").filter(func(event): return event is InputEventKey).map(func(event): return event.keycode)
    samples.append({"label":"installed-down-mapping","keys":down_keys,"hint":action_bar_summary()})
    if not require(KEY_J in down_keys and not KEY_S in down_keys, "installed Down mapping uses J instead of S"): return
    if not require(action_bar_summary().contains("Talk"), "available Talk prompt in ActionHintBar"): return
    if not await tap(KEY_S): return
    if not require(requests == 0, "old down binding removed"): return
    if control_case == "takeover":
        await map_battle_handoff()
        return
    if control_case.begins_with("cadence"):
        await walk_cadence()
        return
    if not await key(KEY_J, true): return
    if not await rest(0.55): return
    if not require(requests >= 3, "single mapped press walks multiple steps through ordinary motion waits"): return
    if not require(not action_bar_summary().contains("Talk"), "hint disappears after leaving target"): return
    if not await wait_until(func(): return player().y == 5 * 384 and state().canWaitAtInput, "actual map obstruction"): return
    var blocked := requests
    if not await rest(0.4): return
    if not require(requests == blocked, "collision stops at boundary without queued moves"): return
    if not await key(KEY_J, false): return
    if not await inert("release"): return
    if not await face_npc(): return
    var axis := InputEventJoypadMotion.new()
    axis.device = 0
    axis.axis = JOY_AXIS_LEFT_Y
    axis.axis_value = 0.8
    var axis_before := requests
    if not await focus_ready("mapped stick deflection"): return
    held_axis = true
    Input.parse_input_event(axis)
    if not await rest(0.4): return
    if not require(requests >= axis_before + 2, "mapped stick deflection repeats movement"): return
    axis = InputEventJoypadMotion.new()
    axis.device = 0
    axis.axis = JOY_AXIS_LEFT_Y
    axis.axis_value = 0.0
    if not await focus_ready("mapped stick neutral"): return
    held_axis = false
    Input.parse_input_event(axis)
    await process_frame
    if not await inert("stick neutral"): return
    if not await settle(): return
    if not await face_npc(): return
    # Last fresh direction wins; release falls back to the remaining held direction.
    if not await key(KEY_J, true): return
    if not await rest(0.25): return
    if not await key(KEY_A, true): return
    if not require(state().movementDirection == "Left", "newest direction wins"): return
    if not await key(KEY_A, false): return
    if not require(state().movementDirection == "Down", "release falls back to held direction"): return
    if not await key(KEY_J, false): return
    if not await settle(): return
    if not await face_npc(): return
    # Leave facing west, then return facing the NPC.
    if not await tap(KEY_A): return
    if not await settle(): return
    if not require(not action_bar_summary().contains("Talk"), "turning away removes hint"): return
    if not await tap(KEY_D): return
    if not await settle(): return
    if not require(action_bar_summary().contains("Talk"), "turning back restores hint"): return
    if not await lifecycle("hidden"): return
    if not await face_npc(): return
    if not await lifecycle("paused"): return
    if not await face_npc(): return
    if not await native_focus(): return
    if not await face_npc(): return
    if not await tap(KEY_ENTER): return
    if not require(state().wait == "DialogueWait" and not action_bar_summary().contains("Talk"), "Confirm enters existing target dialogue and removes hint"): return
    if not await key(KEY_J, true): return
    if not await tap(KEY_ENTER): return
    if not require(state().wait == "ChoiceWait", "one fresh Confirm advances revealing ordinary text into Yes/No"): return
    if not await text_ready(): return
    if not await inert("direction held through choice"): return
    if not await tap(KEY_X): return
    if not require(state().canWaitAtInput and state().flags.is_empty(), "No returns usable field without acceptance flag"): return
    if not await inert("dialogue completion with old direction held"): return
    if not await key(KEY_J, false): return
    var before := requests
    if not await tap(KEY_J): return
    if not await settle(): return
    if not require(requests == before + 1, "new mapped direction after dialogue"): return
    await map_battle_handoff()

func map_battle_handoff() -> void:
    if not await face_npc(): return
    if not await tap(KEY_ENTER): return
    if not await text_ready(): return
    if not await tap(KEY_ENTER): return
    if not require(state().wait == "ChoiceWait", "second interaction choice"): return
    if not await key(KEY_J, true): return
    if not await text_ready(): return
    if not await tap(KEY_W): return # Held Down selected No; explicitly focus Yes through normal input.
    if not await tap(KEY_Z): return # Yes; holding a direction cannot repeat into this choice.
    if not await wait_until(func(): return state().map == "yard-map" and state().wait == "DialogueWait", "actual map transfer", 5.0): return
    var transferred := record("map-transfer-before-battle")
    if not require(transferred.map == "yard-map" and transferred.wait == "DialogueWait", "actual program transfer reaches pre-battle text"): return
    if not await inert("map transfer with old direction held"): return
    if not await text_ready(): return
    if not await tap(KEY_ENTER): return
    view = host.get_node_or_null("BattleSessionView")
    if not require(view != null, "battle owns completed handoff"): return
    if view != null:
        var battle := record("battle-control-with-old-key-held")
        if not await key(KEY_J, true, true): return
        if not await rest(): return
        if not require(state().stage == battle.stage and state().previewX == battle.previewX and state().previewY == battle.previewY, "old direction/echo cannot move or select in battle"): return
        if not await key(KEY_J, false): return
        if not await tap(KEY_ENTER): return
        if not require(state().stage == "ActionChoice", "fresh Confirm enters ordinary accepted battle menu"): return
        record("fresh-battle-menu")
        if not await tap(KEY_ESCAPE): return
        if not require(state().stage == "Movement", "fresh Cancel restores battle movement"): return
        record("fresh-battle-control")
    _finish()

# Same Map72 start and default bindings for the baseline, deferred checks and repeat battle.
func walk_random_zone() -> void:
    var start := record("map72-start")
    if not require(start.map == "map-72" and player().x == 6 * 384 and player().y == 42 * 384
        and start.flags.has(508.0) and not start.flags.has(523.0) and start.stepCounter == 0,
        "controlled Battle08 repeat-zone approach"): return
    if control_case == "random-zone-battle":
        await random_zone_battle()
        return
    measuring = true
    if not await key(KEY_DOWN, true): return
    if not await wait_until(func(): return player().targetY == 48 * 384 and player().moving,
        "one mapped Down press through two ordinary and four random-zone cells", 6.0): return
    if not await key(KEY_RIGHT, true, false, true): return
    if not require(state().movementDirection == "Right", "fresh Right takes precedence during zone arrival"): return
    if not await key(KEY_DOWN, false): return
    if not await wait_until(func(): return player().targetX == 7 * 384 and player().moving,
        "turn chains from zone to adjacent ordinary cell"): return
    if not await key(KEY_RIGHT, false): return
    if not await settle(): return
    measuring = false
    if not require(requests == 7 and player().x == 7 * 384 and player().y == 48 * 384,
        "release completes the admitted turn and stops movement"): return
    if not await inert("release after zone turn"): return
    if not require(cadence.size() == 14, "seven actual starts and completions"): return
    for i in range(2, 14, 2):
        var complete: Dictionary = cadence[i - 1]
        var submit: Dictionary = cadence[i]
        if not require(complete.kind == "complete" and complete.ready and submit.kind == "submit"
            and complete.tick == submit.tick and complete.frame == submit.frame,
            "ordinary and random-zone steps hand off at the same completion boundary"): return
    if not require(random_checks.size() == 4 and random_checks[0].seed != start.mainSeed,
        "first defer consumes RNG at zero steps"): return
    for i in range(4):
        var check: Dictionary = random_checks[i]
        if not require(check.kind == "random-battle-deferred" and check.battle == "8"
            and check.targetY == (45 + i) * 384 and check.seed == random_checks[0].seed and check.steps == 4 - i,
            "later nonzero counters defer without further RNG under the same held Down"): return
    if not await tap(KEY_UP): return
    if not await settle(): return
    if not await inert("fresh direction released"): return
    if not require(requests == 8 and player().x == 7 * 384 and player().y == 47 * 384,
        "fresh Up commits one ordinary step"): return
    _finish()

func random_zone_battle() -> void:
    if not await key(KEY_DOWN, true): return
    if not await wait_until(func(): return player().y == 55 * 384, "south end of the repeat zone", 8.0): return
    if not await key(KEY_DOWN, false): return
    if not await settle(): return
    if not await key(KEY_UP, true): return
    if not await wait_until(func(): return not random_checks.is_empty() and random_checks.back().kind == "random-battle-requested",
        "genuine repeat Battle08 request from the held approach", 16.0): return
    var encounter: Dictionary = random_checks.back()
    if not require(encounter.kind == "random-battle-requested" and encounter.battle == "8"
        and encounter.steps == 30000 and encounter.direction == null,
        "repeat request disarms the old direction before battle ownership"): return
    var battle_visible := func() -> bool:
        var node := host.get_node_or_null("BattleSessionView")
        return node != null and node.is_visible_in_tree()
    if not await wait_until(battle_visible, "actual battle view takeover", 12.0): return
    view = host.get_node("BattleSessionView")
    if not await wait_until(func(): return state().stage == "Movement", "actual battle movement control", 12.0): return
    if not require(requests == encounter.requests, "no field Move after a repeat request"): return
    var battle := record("repeat-battle-control-with-old-key-held")
    if not await key(KEY_UP, true, true): return
    if not await rest(): return
    var after := state()
    if not require(after.stage == battle.stage and after.previewX == battle.previewX and after.previewY == battle.previewY,
        "old Up and its echo leave battle movement alone"): return
    if not await key(KEY_UP, false): return
    _finish()

func walk_cadence() -> void:
    measuring = true
    if not await key(KEY_J, true): return
    if not await wait_until(func(): return player().y == 5 * 384 and state().canWaitAtInput, "four straight steps"): return
    measuring = false
    samples.append({"label":"straight-cadence", "boundaries":cadence.duplicate(true)})
    if OS.get_environment("SF2_CONTROL_CASE") != "cadence-baseline":
        if not require(cadence.size() == 8, "four actual step starts and completions"): return
        for i in [2, 4, 6]:
            var complete: Dictionary = cadence[i - 1]
            var submit: Dictionary = cadence[i]
            if not require(complete.kind == "complete" and submit.kind == "submit" and
                complete.tick == submit.tick and complete.frame == submit.frame,
                "held step chains at its completion service without an idle frame"): return
    var blocked := requests
    if not await rest(0.3): return
    if not require(requests == blocked and player().y == 5 * 384, "wall admits no extra steps"): return
    if not await key(KEY_J, false): return
    if not await inert("straight release"): return
    if OS.get_environment("SF2_CONTROL_CASE") == "cadence-baseline":
        _finish()
        return
    # Release before this already committed step finishes; the step completes exactly once.
    var before := requests
    if not await tap(KEY_W): return
    if not await settle(): return
    if not await inert("tap released during motion"): return
    if not require(requests == before + 1 and player().y == 4 * 384, "tap commits exactly one tile"): return
    if OS.get_environment("SF2_CONTROL_CASE") == "cadence-focus":
        if not await native_focus(): return
        _finish()
        return
    # Turn during a committed move, then release the newest direction while Up remains held.
    cadence.clear()
    measuring = true
    if not await key(KEY_W, true): return
    if not await wait_until(func(): return player().moving and abs(player().targetY - player().y) <= 96,
        "last motion service before the turn"): return
    if not await key(KEY_D, true, false, true): return
    if not require(state().movementDirection == "Right", "fresh direction wins during motion"): return
    if not await wait_until(func(): return player().x == 2 * 384, "held turn completes at next boundary"): return
    measuring = false
    samples.append({"label":"late-turn-cadence", "boundaries":cadence.duplicate(true)})
    if not require(cadence.size() >= 3 and cadence[1].kind == "complete" and cadence[2].kind == "submit" and
        cadence[2].direction == "Right" and cadence[1].tick == cadence[2].tick and
        cadence[1].frame == cadence[2].frame, "late direction press adds no successful-step cooldown"): return
    if not await key(KEY_D, false): return
    if not require(state().movementDirection == "Up", "released turn falls back to remaining held direction"): return
    if not await key(KEY_W, false): return
    if not await settle(): return
    if not await inert("all directions released"): return
    if not await face_npc(): return
    if not await lifecycle("hidden"): return
    if not await face_npc(): return
    if not await lifecycle("paused"): return
    if not await face_npc(): return
    if not await tap(KEY_F10): return
    if not await wait_until(func(): return host.find_child("SystemMenuView", true, false) != null, "real system modal"): return
    if not await key(KEY_J, true): return
    if not await inert("direction held in system modal"): return
    if not await tap(KEY_F10): return
    if not await wait_until(func(): return host.find_child("SystemMenuView", true, false) == null, "modal closes"): return
    if not await inert("modal return with old direction held"): return
    if not await key(KEY_J, false): return
    if not await tap(KEY_ENTER): return
    if not require(state().wait == "DialogueWait", "actual interaction owns control"): return
    if not await key(KEY_J, true): return
    if not require(state().visibleCharacters < state().totalCharacters, "ordinary text still revealing"): return
    if not await key(KEY_ENTER, true): return
    if not require(state().wait == "ChoiceWait", "one Confirm reaches a separate choice"): return
    var question = state().token
    if not await key(KEY_ENTER, true, true): return
    if not require(state().token == question and state().flags.is_empty(), "held Confirm cannot answer the new choice"): return
    if not await key(KEY_ENTER, false): return
    if not await text_ready(): return
    if not await tap(KEY_X): return
    if not require(state().canWaitAtInput and state().flags.is_empty(), "decline returns actual field control"): return
    if not await inert("interaction return with old direction held"): return
    if not await key(KEY_J, false): return
    before = requests
    if not await tap(KEY_J): return
    if not await settle(): return
    if not require(requests == before + 1, "fresh direction works after interaction"): return
    await map_battle_handoff()

func _finish() -> void:
    if ended: return
    ended = true
    if random_zone:
        samples.append({"label":"random-zone-boundaries", "checks":random_checks, "cadence":cadence})
    var output := OS.get_environment("SF2_EXPLORATION_OBSERVATION_OUTPUT")
    var file := FileAccess.open(output, FileAccess.WRITE)
    var terminal: Dictionary = state() if is_instance_valid(view) else {}
    file.store_string(JSON.stringify({"terminal":terminal, "rootFocused":root.has_focus(), "passed":failures.is_empty() and unavailable.is_empty(), "status":"environment-unavailable" if not unavailable.is_empty() else "failed" if not failures.is_empty() else "passed", "unavailable":unavailable, "elapsedMs":Time.get_ticks_msec()-began, "failures":failures, "unknowns":unknowns, "inputs":inputs, "samples":samples}, "  "))
    file.close()
    quit(2 if not unavailable.is_empty() else 0 if failures.is_empty() else 1)
