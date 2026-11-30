extends "res://probes/engine_progression_outcome_observation.gd"

const Nav = preload("res://probes/settings_navigation.gd")

var action_tokens: Array = []
var held_confirm_checked := false

func settings() -> Dictionary:
    var controls := host.find_child("SettingsView", true, false)
    return {} if controls == null else JSON.parse_string(controls.call("ReadSettingsObservationJson"))

func choose_system(id: String) -> bool:
    var button := host.find_child("System" + id, true, false) as Button
    if button == null or not button.is_visible_in_tree():
        await Nav.tap(self, "menu")
        button = host.find_child("System" + id, true, false) as Button
    if button == null or not button.is_visible_in_tree():
        _check(false, "ordinary system menu opens")
        return false
    for i in 5:
        if button.theme_type_variation == "EntrySelectedButton":
            await Nav.tap(self, "confirm")
            return true
        await Nav.tap(self, "down")
    _check(false, "reachable system menu row: " + id)
    return false

func choose_setting(id: String, input := "confirm") -> bool:
    if not await Nav.row(host.find_child("SettingsView", true, false), id):
        _check(false, "reachable settings row: " + id)
        return false
    await Nav.tap(self, input)
    return true

func edit_animation(input := "confirm") -> bool:
    return await choose_system("Settings") and await choose_setting("assist") and         await choose_setting("battle-animations", input)

func _run() -> void:
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    var save_root := OS.get_environment("SF2_SAVE_ROOT")
    var output := OS.get_environment("SF2_EXPLORATION_OBSERVATION_OUTPUT")
    if not space.begins_with("issue2439-") or save_root.is_empty() or output.is_empty():
        quit(2)
        return
    var outcome := OS.get_environment("SF2_OBSERVATION_EXPECT_OUTCOME")
    if outcome in ["compact-reactions", "compact-heal-status"]:
        await _run_compact_reactions(outcome == "compact-reactions")
        return
    var prefs := save_root.path_join(space).path_join("sf2-preferences/input.json")
    var legacy := FileAccess.get_file_as_bytes(prefs)
    var original = JSON.parse_string(legacy.get_string_from_utf8())
    if not original is Dictionary or original.has("battleAnimations"):
        _check(false, "disposable legacy settings fixture has no animation field")
        super._finish()
        return
    root.size = Vector2i(1920, 1080)
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    await process_frame
    await process_frame

    if not await edit_animation("right"):
        super._finish()
        return
    _check(settings().applied.BattleAnimations and not settings().draft.BattleAnimations,
        "legacy preference is On and Right edits the draft")
    await Nav.tap(self, "cancel")
    await Nav.tap(self, "cancel")
    _check(FileAccess.get_file_as_bytes(prefs) == legacy, "Cancel keeps the legacy bytes")
    if not await edit_animation():
        super._finish()
        return
    _check(settings().applied.BattleAnimations and not settings().draft.BattleAnimations,
        "reopening starts from the applied value")
    await Nav.tap(self, "cancel")
    await choose_setting("apply")
    var off := FileAccess.get_file_as_bytes(prefs)
    _check(not JSON.parse_string(off.get_string_from_utf8()).battleAnimations, "Apply persists Off")

    if not await choose_system("Settings") or not await choose_setting("assist"):
        super._finish()
        return
    await choose_setting("reset-page")
    _check(settings().draft.BattleAnimations and not settings().applied.BattleAnimations and
        FileAccess.get_file_as_bytes(prefs) == off, "Gameplay aids Reset stages On")
    await Nav.tap(self, "cancel")
    await choose_setting("apply")
    _check(JSON.parse_string(FileAccess.get_file_as_string(prefs)).battleAnimations, "Reset Apply saves On")
    if not await edit_animation():
        super._finish()
        return
    await Nav.tap(self, "cancel")
    await choose_setting("apply")
    host.queue_free()
    await process_frame
    await process_frame
    await super._run()

func _active() -> Dictionary:
    var state := super._active()
    if not state.has("scene") or state.scene.phase == null:
        return state
    var scene: Dictionary = state.scene
    if scene.fieldDeath != null or action_tokens.has(scene.waitToken):
        return state
    action_tokens.append(scene.waitToken)
    var projection: Dictionary = JSON.parse_string(view.call("ReadSceneObservationJson"))
    _check(scene.compact and projection.boardVisible and not scene.closeUpCanvasVisible and
        scene.textureCount == 0, "fresh host uses stored Off through " + scene.phase)
    return state

func _read(label: String) -> Dictionary:
    var state: Dictionary = JSON.parse_string(view.call("ReadObservationJson"))
    var scene: Dictionary = state.get("scene", {})
    var actors: Array = state.get("actors", [])
    var leader: Dictionary = actors[0] if not actors.is_empty() else {}
    samples.append({"label": label, "phase": scene.get("phase"), "message": scene.get("message"),
        "compact": scene.get("compact"), "leader": leader, "gold": state.get("gold"),
        "rules": state.get("rules"), "mainSeed": state.get("mainSeed"),
        "wait": state.get("wait"), "dialogue": state.get("dialogue"), "map": state.get("map")})
    return state

func _confirm_edge(pressed: bool, echo := false) -> void:
    var event := InputEventKey.new()
    event.keycode = KEY_ENTER
    event.pressed = pressed
    event.echo = echo
    Input.parse_input_event(event)
    await process_frame
    await process_frame

func _press(key: Key) -> void:
    if key != KEY_ENTER or held_confirm_checked or not is_instance_valid(view) or not view.has_method("ReadSceneObservationJson"):
        await super._press(key)
        return
    var start := _active()
    if start.get("scene", {}).get("phase") != "ActionMessage":
        await super._press(key)
        return
    held_confirm_checked = true
    await _confirm_edge(true)
    for i in 120:
        if _active().get("scene", {}).get("phase") == "ResultMessage":
            break
        await process_frame
    var result: Dictionary = _active().get("scene", {})
    await _confirm_edge(true, true)
    _check(result.get("phase") == "ResultMessage" and _active().get("scene", {}).get("waitToken") ==
        result.get("waitToken"), "held Confirm and echo leave the result for a fresh press")
    await _confirm_edge(false)

func _finish() -> void:
    _check(not action_tokens.is_empty() and held_confirm_checked, "ordinary compact action and held input observed")
    super._finish()

func _board() -> Dictionary:
    return JSON.parse_string(view.call("ReadObservationJson"))

func _projection() -> Dictionary:
    return JSON.parse_string(view.call("ReadSceneObservationJson"))

func _record_effects(json: String) -> void:
    var result: Dictionary = JSON.parse_string(json)
    for event in result.observations:
        if event.Kind in ["physical-first", "physical-counter", "hp", "mp", "status", "action-committed"]:
            var before = null if event.Before == null else int(event.Before)
            var after = null if event.After == null else int(event.After)
            facts.append([event.Kind, event.Actor.Value, before, after])

func _at_movement(actor: String, round_number: int) -> bool:
    var board := _board()
    return (board.get("failure") == null and board.get("stage") == "Movement" and
        board.get("actor") == actor and board.get("round") == round_number)

func _commit_attack_or_spell(target: String, spell := "", row := 0) -> bool:
    await Nav.tap(self, "confirm")
    await Nav.tap(self, "attack" if spell.is_empty() else "spell")
    if not spell.is_empty():
        for i in row:
            await Nav.tap(self, "down")
        await Nav.tap(self, "confirm")
        var selected = _board().get("spell")
        if selected == null or selected.Value != spell or selected.Level != 1:
            _check(false, "ordinary Magic selected " + spell + " 1")
            return false
    for i in 3:
        if _board().get("target") == target:
            break
        await Nav.tap(self, "target")
    var board := _board()
    if board.get("stage") != "CommitReady" or board.get("target") != target:
        _check(false, "ordinary target selection reaches " + target)
        return false
    await Nav.tap(self, "confirm")
    return true

func _wait_input(pressed: bool, echo := false) -> void:
    var key: InputEventKey = InputMap.action_get_events("sf2_wait").filter(func(e): return e is InputEventKey)[0]
    var event := InputEventKey.new()
    event.keycode = key.keycode
    event.pressed = pressed
    event.echo = echo
    Input.parse_input_event(event)
    await process_frame
    await process_frame

func _exercise_heal_wait(scene: Dictionary) -> void:
    var remaining: int = scene.healing.Remaining
    await _wait_input(true)
    var waited: Dictionary = _projection().scene
    await _wait_input(true, true)
    var held: Dictionary = _projection().scene
    await _wait_input(false)
    await Nav.tap(self, "wait")
    var fresh: Dictionary = _projection().scene
    _check(waited.waitToken == scene.waitToken and held.waitToken == scene.waitToken and
        fresh.waitToken == scene.waitToken and waited.healing.Remaining == remaining - 1 and
        held.healing.Remaining == remaining - 1 and fresh.healing.Remaining == remaining - 2,
        "Wait consumes one timed step per fresh press; held echo leaves the reader open")
    samples.append({"label": "heal-timed-wait", "token": scene.waitToken, "remaining":
        [remaining, waited.healing.Remaining, held.healing.Remaining, fresh.healing.Remaining]})

func _read_action(next_actor: String) -> Array:
    var seen := {}
    var messages: Array = []
    var deadline := Time.get_ticks_msec() + 12000
    var last: Dictionary = {}
    while Time.get_ticks_msec() < deadline:
        var state := _projection()
        var scene: Dictionary = state.scene
        last = scene
        if state.failure != null or scene.error != null:
            _check(false, "consumer failure: " + str([state.failure, scene.error]))
            return messages
        if state.hasBattleControl and scene.phase == null:
            _check(not messages.is_empty() and state.actor == next_actor and _board().stage == "Movement",
                "action returns to usable Movement for " + next_actor)
            samples.append({"label": "movement", "actor": state.actor, "actors": state.actors})
            return messages
        if scene.phase != null and scene.fieldDeath == null and not seen.has(scene.waitToken):
            _check(scene.compact and state.boardVisible and not scene.closeUpCanvasVisible and
                scene.textureCount == 0, "board owns presentation through " + scene.phase)
            # The reader delivers only the action and recovery messages before input.
            # An EXP or growth acknowledgement can deliver its own healing cursor.
            var healing_message: bool = scene.healing != null and scene.phase in ["ActionMessage", "ResultMessage"]
            if scene.requiresAcknowledgement and state.pacing.reading and (not healing_message or scene.healing.Delivered):
                seen[scene.waitToken] = true
                _check(scene.messagePanel.visible and not scene.message.is_empty(), "visible reader for " + scene.phase)
                var timed: bool = scene.healing != null and scene.healing.AtTimedInput
                var message := {"phase": scene.phase, "kind": scene.actionKind, "target": scene.reactionTarget,
                    "reaction": scene.reactionKind, "amount": scene.reactionAmount, "text": scene.message,
                    "token": scene.waitToken, "timed": timed}
                messages.append(message)
                samples.append(message)
                if timed and scene.phase == "ActionMessage":
                    await _exercise_heal_wait(scene)
                await Nav.tap(self, "confirm")
            elif not scene.requiresAcknowledgement:
                seen[scene.waitToken] = true
        await process_frame
    samples.append({"label": "delivery-timeout", "phase": last.get("phase"),
        "token": last.get("waitToken"), "healing": last.get("healing")})
    _check(false, "bounded delivery to " + next_actor)
    return messages

func _run_compact_reactions(counter_only: bool) -> void:
    root.size = Vector2i(1920, 1080)
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    await process_frame
    await process_frame
    view = host.find_child("BattleSessionView", true, false)
    if view == null:
        _check(false, "ordinary controlled battle mounted")
        super._finish()
        return
    var preferences: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson"))
    var first := "mage" if counter_only else "priest"
    if preferences.applied.BattleAnimations or not _at_movement(first, 1):
        _check(false, "cold host uses persisted Off at the declared first turn")
        super._finish()
        return
    view.connect("SessionResultObserved", _record_effects)
    if counter_only:
        await _observe_counter()
    else:
        await _observe_heal_status()
    samples.append({"label": "effect-publications", "rows": facts})
    super._finish()

func _observe_counter() -> void:
    if not await _commit_attack_or_spell("smoke"):
        return
    var physical := await _read_action("priest")
    var lines: Array = physical.filter(func(m): return m.phase == "ResultMessage")
    _check(lines.map(func(m): return [m.kind, m.target, int(m.amount)]) ==
        [["physical-first", "smoke", 5], ["physical-counter", "mage", 2]],
        "one readable hit then one readable counter result")
    _check(physical.any(func(m): return m.kind == "physical-counter" and m.text.contains("counterattacks")),
        "counter notice identifies its actor")
    _check(facts == [
        ["physical-first", "mage", null, null], ["hp", "smoke", 80, 75],
        ["physical-counter", "smoke", null, null], ["hp", "mage", 20, 18],
        ["action-committed", "mage", null, null]
    ], "attack and counter each apply once within one action")

func _observe_heal_status() -> void:
    if not await _commit_attack_or_spell("mage", "heal"):
        return
    var timed: Array = (await _read_action("mage")).filter(func(m): return m.timed)
    _check(timed.map(func(m): return m.phase) == ["ActionMessage", "ResultMessage"] and
        timed[1].target == "mage" and timed[1].text.contains("12 HP"),
        "HEAL action and result both reach timed input and confirm one recovery")
    if not _at_movement("mage", 1):
        return
    if not await _commit_attack_or_spell("smoke", "dispel", 1):
        return
    var status := await _read_action("priest")
    var notice: Array = status.filter(func(m): return m.phase == "ResultMessage" and m.reaction == "Status")
    _check(notice.size() == 1 and notice[0].target == "smoke" and notice[0].text.contains("silenced"),
        "DISPEL result names its affected target")
    var smoke: Array = _board().statuses.filter(func(actor): return actor.actor == "smoke")
    _check(smoke.size() == 1 and int(smoke[0].status) == 512, "Smoke retains silence after its automatic Stay")
    _check(facts == [
        ["mp", "priest", 20, 17], ["hp", "mage", 18, 30], ["action-committed", "priest", null, null],
        ["mp", "mage", 20, 15], ["status", "smoke", 0, 768], ["action-committed", "mage", null, null],
        ["action-committed", "smoke", null, null]
    ], "HEAL and DISPEL publish each payment and effect once before the next player round")
