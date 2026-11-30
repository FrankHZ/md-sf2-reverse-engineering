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
