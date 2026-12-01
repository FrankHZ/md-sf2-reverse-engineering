extends "res://probes/engine_exploration_observation.gd"

# Ordinary inputs only after the authored startup. Actual view/tokens/HP/events,
# no screenshots, state writes or fabricated presentation completion.
const FallbackReading := preload("res://probes/engine_world_viewport_observation.gd")
var typography := OS.get_environment("SF2_FALLBACK_READING") == "1"
var events: Array = []
var last_sequence := -1
var started := Time.get_ticks_msec()
var phases: Dictionary = {}
var stages: Dictionary = {}
var sides: Dictionary = {}

func observe_node(node: Node) -> void:
    if node.has_signal("SessionResultObserved") and not node.is_connected("SessionResultObserved", result_observed):
        node.connect("SessionResultObserved", result_observed)

func result_observed(json: String) -> void:
    var result: Dictionary = JSON.parse_string(json)
    for event in result.get("observations", []):
        if int(event.Sequence) > last_sequence:
            if event.Kind in ["prism-laser", "rng-prism-damage", "hp", "defeats", "kills", "death-cleanup", "exp", "gold", "item-received", "field-death-ended", "player-control"]:
                events.append(event)
            last_sequence = int(event.Sequence)

func active() -> Dictionary:
    return JSON.parse_string(view.call("ReadObservationJson"))

func sample(label: String, state: Dictionary) -> void:
    samples.append({"label":label, "revision":state.get("revision"), "round":state.get("round"),
        "actor":state.get("actor"), "mainSeed":state.get("mainSeed"), "thinkingSeed":state.get("thinkingSeed"),
        "gold":state.get("gold"), "credit":state.get("deathCredit"), "actors":state.get("actors"),
        "scene":state.get("scene"), "failure":state.get("failure")})

func stay() -> bool:
    await _press(KEY_ENTER)
    var main := active()
    if not main.get("menu", {}).get("visible", false) or main.get("menu", {}).get("page") != "Main":
        sample("unexpected-prism-main", main)
        _check(false, "Focused Confirm opens the actual Main page before Stay")
        return false
    await _press(KEY_SPACE)
    return true

func player_turn(actor: String, round_: int) -> bool:
    var deadline := Time.get_ticks_msec() + 3000
    while Time.get_ticks_msec() < deadline:
        var state := active()
        if state.get("stage") == "Movement" and state.get("actor") == actor and state.get("round") == round_ and state.get("movement") == null:
            return true
        if state.get("failure") != null or state.scene.get("error") != null: break
        await process_frame
    sample("unexpected-prism-turn", active())
    _check(false, "Expected ordinary control for %s in round %s" % [actor, round_])
    return false

func move_up(actor: String) -> bool:
    var before := active()
    await _press(KEY_UP)
    if not await player_turn(actor, 2): return false
    var after := active()
    if after.previewY == before.previewY - 1: return true
    sample("unexpected-prism-movement", after)
    _check(false, "Ordinary Up brings the allied actor onto the ray")
    return false

func resize_caption(before: Dictionary) -> bool:
    var reading := FallbackReading.playback_reading(self, view, before.scene, "PrismCaption")
    samples.append({"label":"prism-reading-before-resize","reading":reading})
    if not reading.fits:
        _check(false, "Prism and Confirm hint fit the starting client")
        return false
    var usable := DisplayServer.screen_get_usable_rect(root.current_screen).size - (root.get_size_with_decorations() - root.size)
    var requested := Vector2i(mini(3800, usable.x), mini(2100, usable.y))
    if requested.x < 3200 or requested.y < 1800:
        _check(false, "Desktop has space for the near-4K client")
        return false
    root.size = requested
    await process_frame
    var native := FallbackReading.native_reading_sample(self, "prism-resize-first-frame")
    var after := active()
    native.reading = FallbackReading.playback_reading(self, view, after.scene, "PrismCaption")
    native.canvas = after.scene.canvas
    samples.append(native)
    var same_wait: bool = after.scene.waitToken == before.scene.waitToken and after.revision == before.revision
    var ok: bool = native.valid and native.client == [requested.x, requested.y] and native.reading.fits and same_wait
    _check(ok, "Resized native client redraws unscaled caption without releasing its wait")
    return ok

func _run() -> void:
    node_added.connect(observe_node)
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    root.grab_focus()
    var focus_deadline := Time.get_ticks_msec() + 1500
    while not root.has_focus() and Time.get_ticks_msec() < focus_deadline: await process_frame
    for frame in range(5): await process_frame
    view = host.find_child("BattleSessionView", true, false)
    if view == null:
        _check(false, "Authored Prism startup mounts BattleSessionView")
        _finish()
        return
    if typography:
        var native := FallbackReading.native_reading_sample(self, "prism-native")
        samples.append(native)
        if not native.valid or not native.focused:
            _check(false, "Prism requires an actual focused native client")
            _finish()
            return
    var initial := active()
    sample("initial", initial)
    _check(initial.get("actor") == "leader" and initial.get("stage") == "Movement" and initial.get("movement") == null
        and int(initial.get("round", -1)) == 1 and initial.get("failure") == null, "Ordinary authored startup")
    if not failures.is_empty():
        _finish()
        return
    var bindings := {"confirm":KEY_ENTER, "stay":KEY_SPACE, "up":KEY_UP, "down":KEY_DOWN}
    var input := FallbackReading.native_input_sample(self, host, bindings)
    samples.append(input)
    if not input.ready and Input.is_key_pressed(KEY_ENTER) and not "confirm" in input.unbound:
        var release := InputEventKey.new()
        release.keycode = KEY_ENTER
        Input.parse_input_event(release)
        await process_frame
        input = FallbackReading.native_input_sample(self, host, bindings)
        samples.append(input)
    if not input.ready:
        _check(false, "Prism requires ordinary focused and released input for the initial turn")
        _finish()
        return
    var thinking = initial.thinkingSeed
    if not await stay() or not await player_turn("companion", 1) or not await stay() or not await player_turn("leader", 2):
        _finish()
        return
    var state := active()
    sample("off-ray-round", state)
    if not events.filter(func(e): return e.Kind in ["prism-laser", "rng-prism-damage"]).is_empty():
        _check(false, "Enemy-only ray stays without laser construction RNG")
        _finish()
        return
    if not await move_up("leader") or not await stay() or not await player_turn("companion", 2) \
        or not await move_up("companion") or not await stay():
        _finish()
        return
    var mark := ""
    var returned := false
    var measured := {}
    while Time.get_ticks_msec() - started < 170000:
        state = active()
        var scene: Dictionary = state.get("scene", {})
        if state.get("failure") != null or scene.get("error") != null:
            sample("failure", state)
            _check(false, "session/presenter error")
            break
        if scene.get("phase") == null:
            if state.get("stage") == "Movement" and state.get("actor") == "leader":
                returned = true
                break
            await process_frame
            continue
        var laser = scene.get("laser")
        var stage: String = str(laser.stage) if laser != null else ""
        var next_mark := str(scene.phase) + ":" + str(scene.waitToken) + ":" + stage
        if next_mark != mark:
            mark = next_mark
            sample(mark, state)
            phases[scene.phase] = true
            if laser != null:
                stages[stage] = true
                _check(laser.targets == ["companion", "leader", "sentry"], "shot hits source-ordered allies then enemy")
                if laser.get("targetSide") != null and scene.phase == "Reaction": sides[laser.targetSide] = true
                if stage == "fire": _check(laser.beamVisible, "real authored beam projection visible")
            if scene.phase == "ActionMessage":
                var announcement := "棱镜光束" if typography else "prism laser"
                _check(scene.message.contains(announcement) and scene.actionKind == "prism-laser", "laser-specific announcement")
                if typography and not await resize_caption(state):
                    _finish()
                    return
            if typography and stage in ["charge", "fire", "settle"] and not measured.has(stage):
                var reading := FallbackReading.playback_reading(self, view, scene, "PrismCaption")
                samples.append({"label":"prism-" + stage, "reading":reading})
                if not reading.fits:
                    _check(false, "Prism " + stage + " caption uses unscaled body")
                    _finish()
                    return
                measured[stage] = reading.body.text
            if scene.phase in ["FieldSpin", "FieldExit", "FieldSettle"]:
                _check(scene.fieldDeath.actors == ["companion", "sentry"], "ordered field death worklist")
        if scene.phase in ["ActionMessage", "ResultMessage", "DeathMessage"]:
            await _press(KEY_ENTER)
        else:
            await process_frame
    _check(returned, "shot completes to usable control")
    if typography:
        _check(measured == {"charge":"棱镜光束 · 蓄能中", "fire":"棱镜光束 · 发射中", "settle":"棱镜光束 · 消退中"},
            "Visible localized caption follows all three playback stages")
    _check(stages.has("charge") and stages.has("fire") and stages.has("settle"), "actual finite charge/fire/settle delivered")
    _check(sides.has("Ally") and sides.has("Enemy"), "actual reactions change target side")
    _check(phases.has("FieldSpin") and phases.has("FieldExit") and phases.has("FieldSettle"), "actual death delivery completes")
    if returned:
        sample("returned", state)
        if typography:
            var caption := view.find_child("PrismCaption", true, false) as Label
            _check(caption != null and not caption.is_visible_in_tree(), "Caption retires on return to the board")
        _check(state.deathCredit != null and state.deathCredit.Ally == null, "known-none scene credit")
        _check(state.gold == 73 and state.thinkingSeed == thinking, "gold and thinking RNG unchanged")
        var companion: Dictionary = state.actors.filter(func(a): return a.id == "companion")[0]
        var sentry: Dictionary = state.actors.filter(func(a): return a.id == "sentry")[0]
        var leader: Dictionary = state.actors.filter(func(a): return a.id == "leader")[0]
        _check(companion.hp == 0 and companion.defeats == 1 and not companion.visible, "ally defeat accounted and removed")
        _check(sentry.hp == 0 and not sentry.visible and leader.kills == 0, "enemy friendly fire removed without ally kill")
        var old_y = state.previewY
        await _press(KEY_DOWN)
        for frame in range(120):
            await process_frame
            state = active()
            if state.get("previewY") == old_y + 1: break
        sample("usable-movement", state)
        _check(state.previewY == old_y + 1 and state.failure == null, "ordinary movement works after laser")
    _check(events.filter(func(e): return e.Kind == "prism-laser").size() == 1, "one announcement/action")
    _check(events.filter(func(e): return e.Kind == "rng-prism-damage").size() == 6, "two construction draws per ordinary target")
    _check(events.filter(func(e): return e.Kind in ["kills", "exp", "gold", "item-received"]).is_empty(), "no physical awards")
    samples.append({"label":"events", "events":events, "elapsedMs":Time.get_ticks_msec()-started})
    _finish()
