extends "res://probes/engine_exploration_observation.gd"

# Ordinary input and lifecycle events only. No state injection or fabricated completion.
const FallbackReading := preload("res://probes/engine_world_viewport_observation.gd")
var typography := OS.get_environment("SF2_FALLBACK_READING") == "1"
var events: Array = []
var last_sequence := -1
var started := Time.get_ticks_msec()
var suspended_once := false

func observe_node(node: Node) -> void:
    if node.has_signal("SessionResultObserved") and not node.is_connected("SessionResultObserved", result_observed):
        node.connect("SessionResultObserved", result_observed)

func result_observed(json: String) -> void:
    var result: Dictionary = JSON.parse_string(json)
    for event in result.get("observations", []):
        if int(event.Sequence) > last_sequence:
            if event.Kind in ["heal", "mp", "hp", "exp", "healing-recovery", "healing-exp-contribution", "player-control"] or str(event.Kind).begins_with("rng-"):
                events.append(event)
            last_sequence = int(event.Sequence)

func active() -> Dictionary:
    return JSON.parse_string(view.call("ReadObservationJson"))

func sample(label: String, state: Dictionary) -> void:
    samples.append({"label":label, "sessionId":state.get("sessionId"), "revision":state.get("revision"),
        "actor":state.get("actor"), "stage":state.get("stage"), "actors":state.get("actors"),
        "menu":state.get("menu", {}).get("page"), "row":state.get("menu", {}).get("row"),
        "preview":[state.get("previewX"), state.get("previewY")],
        "mainSeed":state.mainSeed, "thinkingSeed":state.thinkingSeed, "scene":state.scene, "failure":state.failure})

func _run() -> void:
    create_timer(175).timeout.connect(func(): _check(false, "native witness deadline"); _finish())
    node_added.connect(observe_node)
    if not typography:
        root.size = Vector2i(1280, 720)
        root.content_scale_size = Vector2i(1280, 720)
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    root.grab_focus()
    var focus_deadline := Time.get_ticks_msec() + 1500
    while not root.has_focus() and Time.get_ticks_msec() < focus_deadline: await process_frame
    for frame in range(5): await process_frame
    view = host.find_child("BattleSessionView", true, false)
    if view == null:
        _check(false, "Authored Aura startup mounts BattleSessionView")
        _finish()
        return
    if typography:
        var native := FallbackReading.native_reading_sample(self, "aura-native")
        samples.append(native)
        if not native.valid or not native.focused:
            _check(false, "Aura requires an actual focused native client")
            _finish()
            return
    var initial := active()
    sample("initial", initial)
    _check(initial.get("actor") == "z-priest" and initial.get("stage") == "Movement" and initial.get("movement") == null
        and initial.failure == null, "Authored caster has ordinary settled control")
    if not failures.is_empty():
        _finish()
        return
    var bindings := {"confirm":KEY_ENTER, "spell":KEY_H, "down":KEY_DOWN, "cancel":KEY_X, "left":KEY_LEFT}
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
        _check(false, "Aura requires ordinary focused and released input for the initial turn")
        _finish()
        return
    await _press(KEY_ENTER)
    var main := active()
    if main.get("stage") != "ActionChoice" or main.get("menu", {}).get("page") != "Main":
        sample("unexpected-aura-main", main)
        _check(false, "First focused Confirm opens the actual Main page")
        _finish()
        return
    await _press(KEY_H)
    var magic := active()
    if magic.get("menu", {}).get("page") != "Magic":
        sample("unexpected-aura-magic", magic)
        _check(false, "H opens the actual Magic list from Main")
        _finish()
        return
    # H opens Magic. Navigate its current list before selecting AURA4.
    for i in range(3): await _press(KEY_DOWN)
    var offer := active()
    if not offer.menu.visible or offer.menu.page != "Magic" or int(offer.menu.row) != 3:
        sample("unexpected-aura-offer", offer)
        _check(false, "Magic selects the fourth offer using ordinary navigation")
        _finish()
        return
    await _press(KEY_ENTER)
    var selected := active()
    sample("selected", selected)
    if not selected.menu.visible or selected.menu.page != "Target" or selected.spell == null or selected.spell.Level != 4 or selected.target != "z-priest":
        _check(false, "Ordinary AURA4 selects self")
        _finish()
        return
    await _press(KEY_X)
    var canceled := active()
    var vitals := func(s: Dictionary): return s.actors.map(func(a): return [a.id, a.hp, a.mp, a.exp])
    if canceled.menu.page != "Magic" or int(canceled.menu.row) != 3 or canceled.mainSeed != initial.mainSeed \
        or canceled.thinkingSeed != initial.thinkingSeed or vitals.call(canceled) != vitals.call(initial):
        sample("unexpected-aura-back", canceled)
        _check(false, "Target Back retains the actual offer, resources and RNG")
        _finish()
        return
    await _press(KEY_ENTER)
    var confirmed := active()
    if not confirmed.menu.visible or confirmed.menu.page != "Target" or confirmed.spell == null \
        or confirmed.spell.Level != 4 or confirmed.target != "z-priest" or vitals.call(confirmed) != vitals.call(initial):
        sample("unexpected-aura-target", confirmed)
        _check(false, "Reselected AURA4 target is legal and resources remain unchanged before commit")
        _finish()
        return
    await _press(KEY_ENTER)
    var mark := ""
    var returned := false
    var recovery_targets: Array = []
    var draw_count := 0
    var read_caption := false
    while Time.get_ticks_msec() - started < 170000:
        var state := active()
        var scene: Dictionary = state.scene
        if state.failure != null or scene.get("error") != null:
            sample("failure", state)
            _check(false, "session and presenter remain error-free")
            break
        if scene.get("phase") == null:
            if state.get("stage") == "Movement" and state.get("actor") != "z-priest":
                returned = true
                sample("returned", state)
                _check(state.sessionId == initial.sessionId and state.thinkingSeed == initial.thinkingSeed, "same session and thinking stream")
                var old_x = state.previewX
                await _press(KEY_LEFT)
                var moved := active()
                sample("usable-next-turn", moved)
                _check(moved.previewX == old_x - 1 and moved.failure == null, "next actor accepts ordinary movement")
                break
            await process_frame
            continue
        var aura = scene.get("aura")
        if aura != null: draw_count = maxi(draw_count, int(aura.drawCount))
        var next_mark := str(scene.waitToken)
        if next_mark != mark:
            mark = next_mark
            sample(str(scene.phase) + ":" + mark, state)
            _check(aura != null and aura.targets == ["a-edge", "b-center", "n-neutral", "m-full", "z-priest", "f-far"], "AURA4 ordered full ally scan")
            if scene.phase == "ResultMessage":
                recovery_targets.append(aura.target)
                _check(scene.message.contains("recovered") and scene.displayedAlly == aura.target and aura.visible, "actual target-specific recovery feedback")
        if typography and not read_caption and scene.phase == "ActionMessage" and draw_count > 0:
            read_caption = true
            var reading := FallbackReading.playback_reading(self, view, scene, "AuraCaption")
            samples.append({"label":"aura-reading", "reading":reading, "canvas":scene.canvas})
            if not reading.fits or reading.body.text != "Aura 4 · Recipients: 6":
                _check(false, "Aura caption uses unscaled body, with separate continuation hint")
                _finish()
                return
        if scene.phase == "SpellCost" and not suspended_once:
            suspended_once = true
            var paid_revision = state.revision
            var paid_elapsed = scene.elapsed
            view.hide()
            for i in range(8): await process_frame
            var hidden := active()
            _check(hidden.revision == paid_revision and hidden.scene.elapsed == paid_elapsed, "hidden scene retains paid prefix and wait")
            sample("hidden-after-payment", hidden)
            view.show()
            if not typography:
                root.emit_signal("focus_exited")
                for i in range(8): await process_frame
                var unfocused := active()
                _check(unfocused.revision == paid_revision and unfocused.scene.suspended, "focus suspension retains wait and resources")
                sample("suspended-after-payment", unfocused)
                root.emit_signal("focus_entered")
        if scene.phase in ["ActionMessage", "ResultMessage", "RewardMessage", "GrowthMessage"]:
            await _press(KEY_ENTER)
        else: await process_frame
    _check(returned and suspended_once, "finite scene resumes to usable next turn")
    _check(draw_count > 0 and (not typography or read_caption), "authored recovery draw and sampled caption")
    _check(recovery_targets == ["a-edge", "b-center", "n-neutral", "m-full", "z-priest", "f-far"], "all six recoveries shown in order")
    _check(events.filter(func(e):return e.Kind == "mp").size() == 1, "one MP payment")
    _check(events.filter(func(e):return e.Kind == "exp").size() == 1, "one EXP award")
    _check(events.filter(func(e):return e.Kind == "healing-recovery").size() == 6, "six recovery publications including full HP")
    _check(events.filter(func(e):return str(e.Kind).begins_with("rng-")).size() == 2, "one shared award RNG pair")
    var paid = events.filter(func(e):return e.Kind == "mp")
    if paid.size() == 1: _check(paid[0].Before == 80 and paid[0].After == 60, "AURA4 pays twenty MP")
    var contributions = events.filter(func(e):return e.Kind == "healing-exp-contribution")
    _check(contributions.map(func(e):return int(e.After)) == [24,25,25,25,25,25], "source contributions share cap25")
    samples.append({"label":"events", "events":events, "elapsedMs":Time.get_ticks_msec()-started, "drawCount":draw_count})
    _finish()
