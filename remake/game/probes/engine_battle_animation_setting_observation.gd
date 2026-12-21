extends "res://probes/engine_progression_outcome_observation.gd"

const Nav = preload("res://probes/settings_navigation.gd")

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

func _run() -> void:
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    var save_root := OS.get_environment("SF2_SAVE_ROOT")
    if not space.begins_with("issue3122-") or save_root.is_empty() or OS.get_environment("SF2_EXPLORATION_OBSERVATION_OUTPUT").is_empty():
        quit(2)
        return
    root.size = Vector2i(1920, 1080)
    var args := OS.get_cmdline_user_args()
    var override := args.find("--input-settings")
    var prefs := save_root.path_join(space).path_join("sf2-preferences/input.json")
    if override >= 0:
        prefs = args[override + 1]
    var before := FileAccess.get_file_as_bytes(prefs)
    var fixture = JSON.parse_string(before.get_string_from_utf8())
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    await process_frame
    await process_frame
    if not await choose_system("Settings") or not await choose_setting("assist"):
        _finish()
        return
    var page := settings()
    samples.append({"label": "assist", "state": page})
    _check(page.readOnly == (override >= 0) and page.locale == fixture.language and
        page.applied.RunInBackground and page.applied.MusicVolume == fixture.musicVolume and
        page.applied.ReducedFlash == fixture.reducedFlash, "Selected settings load intact")
    _check(page.rows == ["flash", "guidance", "acceleration", "background", "reset-page"] and
        not page.draft.has("BattleAnimations") and not page.applied.has("BattleAnimations"),
        "Gameplay aids contains only current settings")
    await Nav.tap(self, "down")
    _check(settings().focus == "guidance", "Down reaches guidance")
    await Nav.tap(self, "down")
    _check(settings().focus == "acceleration", "Hold speed directly follows guidance")
    await Nav.tap(self, "up")
    _check(settings().focus == "guidance", "Up returns to guidance")
    await Nav.tap(self, "right")
    _check((settings().draft.ModernGuidance == page.applied.ModernGuidance) == page.readOnly,
        "Only an editable draft changes")
    await Nav.tap(self, "cancel")
    await Nav.tap(self, "cancel")
    _check(FileAccess.get_file_as_bytes(prefs) == before, "Load and Cancel preserve exact bytes")

    if OS.get_environment("SF2_OBSERVATION_EXPECT_OUTCOME") == "victory":
        host.queue_free()
        await process_frame
        await process_frame
        await super._run()
        return
    if not page.readOnly and await choose_system("Settings") and await choose_setting("assist"):
        _check(settings().draft.ModernGuidance == page.applied.ModernGuidance, "Cancel discards edits")
        await choose_setting("reset-page")
        _check(not settings().draft.RunInBackground and settings().applied.RunInBackground,
            "Page reset stages defaults")
        await choose_setting("background")
        await Nav.tap(self, "cancel")
        await choose_setting("apply")
        var saved = JSON.parse_string(FileAccess.get_file_as_string(prefs))
        _check(not saved.has("battleAnimations") and saved.musicVolume == fixture.musicVolume and
            saved.language == fixture.language and saved.runInBackground and not saved.reducedFlash,
            "Apply writes only current fields and retains other categories")
    _finish()
