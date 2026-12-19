extends SceneTree

# Finite production-host witness. Real input/resize; no active-state setters or images.
var host: Node
var failures: Array = []
var samples: Array = []
var checks := 0
var ended := false
var restored: Dictionary = {}
var case_name := OS.get_environment("SF2_HOST_UI_CASE")
var output := OS.get_environment("SF2_HOST_UI_OUTPUT")

func _initialize() -> void:
    var limit := 150 if case_name.begins_with("reading-") else 55
    create_timer(limit).timeout.connect(func(): check(false, "Host observation deadline"); finish())
    call_deferred("run")

func observe_node(node: Node) -> void:
    if node.has_signal("SessionResultObserved"):
        node.connect("SessionResultObserved", func(json: String):
            var result: Dictionary = JSON.parse_string(json)
            if result.boundary == "attach": restored = observation(host, "ReadPersistenceObservationJson"))

func check(ok: bool, message: String) -> void:
    checks += 1
    if not ok: failures.append(message); push_error(message)

func frames(count: int = 3) -> void:
    for i in range(count): await process_frame

func edge(code: int, pressed: bool) -> void:
    var e := InputEventKey.new(); e.keycode = code; e.pressed = pressed
    Input.parse_input_event(e); await frames()

func key(code: int) -> void:
    await edge(code, true); await edge(code, false)

func pad(button: int) -> void:
    for pressed in [true, false]:
        var e := InputEventJoypadButton.new(); e.device = 0; e.button_index = button; e.pressed = pressed
        Input.parse_input_event(e); await frames()

func mouse(control: Control, pressed: bool) -> void:
    var e := InputEventMouseButton.new(); e.button_index = MOUSE_BUTTON_LEFT; e.pressed = pressed
    e.position = root.get_final_transform() * control.get_global_transform_with_canvas() * (control.size / 2)
    Input.parse_input_event(e); await frames()

func find(name_: String) -> Node: return host.find_child(name_, true, false)
func observation(node: Node, method: String) -> Dictionary:
    return {} if node == null else JSON.parse_string(node.call(method))
func settings() -> Dictionary: return observation(find("SettingsView"), "ReadSettingsObservationJson")
func slots() -> Dictionary: return observation(find("SaveSlotView"), "ReadSaveObservationJson")
func window() -> Dictionary: return observation(host, "ReadWindowSupportObservationJson")
func state() -> Dictionary:
    var view := find("ExplorationSessionView")
    if view == null or not (view as Control).is_visible_in_tree(): view = find("BattleSessionView")
    return observation(view, "ReadObservationJson")
func selected_menu() -> String:
    for name_ in ["Save", "Load", "Settings", "EnemyTargeting", "NewGame", "Quit"]:
        var button := find("System" + name_) as Button
        if button != null and button.is_visible_in_tree() and button.theme_type_variation == "EntrySelectedButton": return name_
    return ""

func choose_system_action(id: String) -> void:
    for i in range(6):
        if selected_menu() == id:
            await key(KEY_ENTER)
            return
        await key(KEY_DOWN)
    check(false, "reachable system action: " + id)

func open_witch_settings() -> void:
    var entry := find("SessionEntryView")
    if observation(entry, "ReadEntryObservationJson").get("stage") == "title":
        await key(KEY_ENTER)
        await key(KEY_E)
    var menu := observation(entry, "ReadEntryObservationJson")
    if menu.get("stage") != "menu":
        check(false, "Witch menu reachable")
        return
    if menu.visibleCharacters >= 0 and menu.visibleCharacters < menu.totalCharacters:
        await key(KEY_ENTER)
    var choice := entry.find_child("Settings", true, false) as Button
    for i in range(menu.buttons.size()):
        if choice.theme_type_variation == "EntrySelectedButton": break
        await key(KEY_UP)
    check(choice.is_visible_in_tree() and choice.theme_type_variation == "EntrySelectedButton", "Witch Settings choice visible and selected")
    await key(KEY_ENTER)
    check(find("SettingsView") != null, "Witch Settings opens")

func sample(label: String) -> void:
    var row := {"label": label, "window": window(), "settings": settings(), "slots": slots(), "menu": selected_menu()}
    var s := state()
    if find("SystemMenuView") != null:
        var notice := find("SystemMenuNotice") as Label
        row.notice = notice.text if notice != null else ""
    for k in ["sessionId", "revision", "map", "stage", "actor", "wait", "failure", "scene", "canWaitAtInput", "canWaitForText", "textId", "mainSeed", "thinkingSeed"]:
        if s.has(k): row[k] = s[k]
    row.controls = []
    for name_ in ["SystemMenuWindow", "SystemMenuReading", "SettingsWindow", "SettingsReading", "SettingsDetails", "SettingsActions", "HelpWindow", "HelpScroll", "SlotWindow", "SlotReading", "ActionHintBar"]:
        var c := find(name_) as Control
        if c != null and c.is_visible_in_tree(): row.controls.append({"name": name_, "rect": rect(c.get_global_rect())})
    samples.append(row)

func rect(r: Rect2) -> Array: return [r.position.x, r.position.y, r.size.x, r.size.y]
func normalized(value: Variant) -> Variant:
    if value is Dictionary:
        var result := {}
        for k in value:
            var name_: String = str(k)
            result[name_.left(1).to_lower() + name_.substr(1)] = normalized(value[k])
        return result
    if value is Array:
        return value.map(normalized)
    return value
func geometry(panel_name: String) -> void:
    var panel := find(panel_name) as Control
    check(panel != null and panel.is_visible_in_tree(), panel_name + " visible")
    if panel == null: return
    var bounds := Rect2(Vector2.ZERO, root.get_visible_rect().size)
    check(bounds.grow(1).encloses(panel.get_global_rect()), panel_name + " within client")
    for pair in [["SettingsReading", "SettingsDetails"], ["SettingsDetails", "SettingsActions"]]:
        var a := find(pair[0]) as Control; var b := find(pair[1]) as Control
        if a != null and b != null and a.is_visible_in_tree() and b.is_visible_in_tree():
            check(not a.get_global_rect().intersects(b.get_global_rect()), str(pair) + " disjoint")
    var action_bar := find("ActionHintBar") as Control
    if action_bar != null and action_bar.is_visible_in_tree():
        check(not panel.get_global_rect().intersects(action_bar.get_global_rect()), panel_name + " clears ActionHintBar")

func wait_slots(expected: String) -> bool:
    for i in range(1600):
        if slots().get("state") == expected: return true
        await process_frame
        OS.delay_msec(1)
    check(false, "slot state " + expected); sample("slot-timeout"); return false

func recover(panel_name: String) -> void:
    var before := state(); var s := settings(); var p := slots(); var menu := selected_menu()
    var pending: Control = null
    if panel_name == "SlotWindow":
        pending = find("SaveSlotView").find_children("*", "Button", true, false)[0]
        await mouse(pending, true)
    root.size = Vector2i(1280, 720); await frames(5)
    check(window().recovery != null and not window().allowed, "undersized client enters recovery")
    for name_ in ["SettingsView", "SystemMenuView", "SaveSlotView"]:
        var c := find(name_) as Control
        if c != null: check(not c.is_visible_in_tree(), name_ + " actually hidden by recovery")
    check(state().get("revision") == before.get("revision"), "recovery retains revision")
    await key(KEY_ESCAPE)
    var quit_view := find("WindowQuitView")
    check(quit_view != null, "recovery Quit has separate consequence panel")
    if quit_view != null:
        var q := observation(quit_view, "ReadSaveObservationJson")
        check(q.selected == 0, "recovery Quit defaults Cancel")
        await key(KEY_ESCAPE)
    root.size = Vector2i(1920, 1080); await frames(5)
    if pending != null: await mouse(pending, false)
    check(window().recovery == null and window().allowed, "supported resize restores covered page")
    check(state().get("revision") == before.get("revision"), "resize and Quit Cancel retain revision")
    check(settings().get("draft") == s.get("draft") and settings().get("selected") == s.get("selected"), "settings draft/focus retained through recovery")
    check(slots() == p and selected_menu() == menu, "slot/page/menu selection retained through recovery")
    geometry(panel_name); sample("recovered-" + panel_name)

func select_setting(id: String) -> void:
    check(await preload("res://probes/settings_navigation.gd").setting(find("SettingsView"), id), "reachable setting: " + id)

func cancel_settings() -> void:
    if settings().get("page") != "Root": await preload("res://probes/settings_navigation.gd").tap(self, "cancel")
    await preload("res://probes/settings_navigation.gd").tap(self, "cancel")

func settings_flow() -> void:
    geometry("SettingsWindow")
    var initial := settings()
    var read_only: bool = initial.readOnly
    if read_only:
        check((find("Setting_apply") as Button).disabled, "override prevents Apply")
    if not read_only:
        await select_setting("text"); await key(KEY_ENTER)
        check(settings().draft != initial.draft, "setting edit remains a draft")
    # Help is a child, with the same draft and focus on Back.
    await select_setting("help")
    var help_button := find("Setting_help") as Control
    await mouse(help_button, true); await mouse(help_button, false)
    check(settings().help, "pointer enters full controls help")
    geometry("HelpWindow")
    if settings().help:
        var help := find("ControlsHelpView")
        var h := observation(help, "ReadControlsHelpObservationJson")
        for i in range(h.count):
            geometry("HelpWindow")
            var page := observation(help, "ReadControlsHelpObservationJson")
            check(not page.body.is_empty() and page.rows != null, "full help page " + str(i))
            check(not "host.help" in page.body and (not settings().locale == "zh-CN" or "操作帮助" in page.title), "help uses selected catalog " + str(i))
            await key(KEY_DOWN); await key(KEY_RIGHT)
        await key(KEY_ESCAPE)
    check(not settings().help and settings().focus == "help", "help Back restores settings row")
    if find("SystemMenuView") != null: await recover("SettingsWindow")
    # Orphan pointer release after relayout cannot apply or close settings.
    await key(KEY_ESCAPE)
    var display_row := find("Setting_display") as Control
    await mouse(display_row, true)
    root.size = Vector2i(2560, 1440); await frames()
    root.size = Vector2i(1920, 1080); await frames()
    await mouse(display_row, false)
    check(settings().get("page") == "Root", "relayout cancels pending section click")
    for size_ in [Vector2i(2560, 1440), Vector2i(3840, 2160), Vector2i(2560, 1080)]:
        root.size = size_; await frames(); geometry("SettingsWindow"); sample("settings-size-" + str(size_))
    root.size = Vector2i(1920, 1080); await frames()
    await key(KEY_ESCAPE)
    var applied: Dictionary = observation(host, "ReadSettingsHostObservationJson").applied
    check(applied == initial.applied, "Settings Cancel keeps applied preferences")
    sample("settings-cancelled")

func apply_flow() -> void:
    var before := state()
    await key(KEY_ENTER)
    var initial := settings()
    check(not initial.is_empty(), "reopen Settings at original row")
    if initial.is_empty(): return
    await select_setting("text"); await key(KEY_ENTER)
    var draft: Dictionary = settings().draft
    await select_setting("apply")
    check(settings().focus == "apply", "fixed Apply receives keyboard focus")
    await edge(KEY_ENTER, true); await frames(12)
    check(find("SettingsView") == null and selected_menu() == "Settings", "held Apply returns once to originating Menu")
    var applied: Dictionary = observation(host, "ReadSettingsHostObservationJson").applied
    check(applied == draft and applied != initial.applied, "Apply publishes exactly the draft")
    check(state().revision == before.revision, "settings publication preserves paused gameplay")
    var preference_path := OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-preferences/input.json")
    var persisted: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(preference_path))
    check(persisted.textMode == applied.TextMode, "real preference file records Apply")
    await edge(KEY_ENTER, false); sample("settings-applied")

func save_flow() -> void:
    await key(KEY_F10)
    check(selected_menu() == "Settings", "new system menu starts on Settings")
    geometry("SystemMenuWindow")
    var frozen := state(); await frames(12)
    check(state().revision == frozen.revision, "system menu freezes gameplay")
    await choose_system_action("Save")
    if not await wait_slots("save-slots"): return
    geometry("SlotWindow")
    await key(KEY_DOWN); await key(KEY_ENTER)
    check(slots().state == "confirm-save" and slots().selected == 0, "second slot has separate Cancel-first confirmation")
    await recover("SlotWindow")
    await key(KEY_ENTER)
    if not await wait_slots("save-slots"): return
    check(slots().selected == 1, "cancel confirmation restores second slot")
    await key(KEY_ENTER); await key(KEY_DOWN); await key(KEY_ENTER)
    if case_name == "failure":
        if await wait_slots("error"):
            geometry("SlotWindow"); sample("real-storage-refusal")
            await key(KEY_ESCAPE); check(selected_menu() == "Save", "failure Back restores system Save")
            await key(KEY_ESCAPE)
        return
    if not await wait_slots("saved"): return
    sample("saved-second-slot"); geometry("SlotWindow")
    var slot_path := OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-opening/slot2.json")
    var saved_bytes := FileAccess.get_file_as_string(slot_path)
    await key(KEY_ENTER)
    check(find("SystemMenuView") == null and find("SaveSlotView") == null, "saved Return closes host to play")
    # Write again through occupied slot; cancellation never publishes.
    await key(KEY_F10); await choose_system_action("Save")
    if not await wait_slots("save-slots"): return
    await key(KEY_DOWN); await key(KEY_ENTER)
    check(slots().state == "confirm-save" and slots().selected == 0, "occupied slot Cancel-first overwrite")
    sample("occupied-overwrite")
    await key(KEY_ENTER)
    if not await wait_slots("save-slots"): return
    check(FileAccess.get_file_as_string(slot_path) == saved_bytes, "overwrite Cancel leaves exact slot bytes unchanged")
    await key(KEY_ENTER); await key(KEY_DOWN); await key(KEY_ENTER)
    if not await wait_slots("saved"): return
    check(FileAccess.file_exists(slot_path.trim_suffix(".json") + ".bak"), "second real write preserves backup")
    await key(KEY_ENTER)
    await key(KEY_F10); await choose_system_action("Save")
    if not await wait_slots("save-slots"): return
    await key(KEY_ESCAPE)
    check(selected_menu() == "Save", "slots Back restores originating Save row")
    # Settings is legal at this retained settled field boundary.
    await choose_system_action("Settings")
    check(find("SettingsView") != null, "settled field offers settings")
    if find("SettingsView") != null: await settings_flow()
    check(selected_menu() == "Settings", "settings Back restores originating row")
    await apply_flow()
    await key(KEY_F10)
    check(find("SystemMenuView") == null, "Menu toggles only its root")
    await key(KEY_F10)
    # Dirty/clean consequence always starts Cancel; supported pad Back returns intact.
    await choose_system_action("Quit")
    check(slots().state == "confirm-quit" and slots().selected == 0, "Quit consequence defaults Cancel")
    sample("quit-confirmation")
    await pad(JOY_BUTTON_B)
    check(selected_menu() == "Quit", "pad Cancel restores Quit row")
    await replacement_flow()

func replacement_flow() -> void:
    var identity: String = state().sessionId
    await choose_system_action("NewGame")
    var page := find("SessionEntryView")
    if page == null:
        check(false, "replacement entry opened")
        return
    var entry := observation(page, "ReadEntryObservationJson")
    check(entry.get("replacement", false) and entry.get("selectedAction") == "Settings", "replacement starts on Settings")
    var button := page.find_child("Settings", true, false) as Button
    check(button != null and button.is_visible_in_tree() and button.theme_type_variation == "EntrySelectedButton", "Settings is visibly selected")
    if entry.visibleCharacters >= 0 and entry.visibleCharacters < entry.totalCharacters: await key(KEY_ENTER)
    await key(KEY_ENTER)
    check(find("SettingsView") != null, "confirm activates replacement Settings")
    await key(KEY_ESCAPE)
    check(find("SettingsView") == null and observation(page, "ReadEntryObservationJson").get("selectedAction") == "Settings",
        "settings Cancel restores the replacement choice")
    await key(KEY_ESCAPE)
    check(find("SessionEntryView") == null and selected_menu() == "NewGame", "Cancel restores the originating New Game row")
    await key(KEY_ESCAPE)
    check(find("SystemMenuView") == null and state().sessionId == identity, "Cancel resumes the original session")

func battle_flow() -> void:
    for i in range(2400):
        var s := state()
        if s.get("stage") == "Movement" and s.get("movement") == null: break
        if s.get("wait") in ["DialogueWait", "FieldTextWait", "W1TextWait"]: await key(KEY_ENTER)
        await process_frame
        OS.delay_msec(1)
    check(state().get("stage") == "Movement", "real battle reaches player Movement")
    for phase in ["Movement", "ActionChoice"]:
        if phase == "ActionChoice": await key(KEY_ENTER)
        check(state().stage == phase, "actual phase " + phase)
        var entry_button := find("SystemMenuEntry") as Control
        await mouse(entry_button, true); await mouse(entry_button, false)
        var before := state(); await frames(15)
        check(state().revision == before.revision, phase + " paused")
        check(not (find("SystemSettings") as Button).disabled, phase + " offers general Settings")
        check((find("SystemSave") as Button).disabled == (phase != "Movement"), phase + " exact save predicate")
        check((find("SystemEnemyTargeting") as Button).disabled == (phase != "Movement"), phase + " difficulty eligibility")
        sample("battle-" + phase); geometry("SystemMenuWindow")
        await recover("SystemMenuWindow")
        if phase == "Movement":
            await choose_system_action("Save")
            if not await wait_slots("save-slots"): return
            geometry("SlotWindow"); sample("real-battle-slot-offer")
            await key(KEY_ENTER); await key(KEY_DOWN); await key(KEY_ENTER)
            if not await wait_slots("saved"): return
            geometry("SlotWindow"); sample("real-battle-saved")
            await key(KEY_ENTER)
            check(state().stage == "Movement" and state().actor == before.actor, "battle save returns to actual actor Movement")
            await reading_input("menu")
            before = state()
        await edge(KEY_ESCAPE, true); await frames(12)
        check(state().revision == before.revision and state().stage == phase, "held Cancel cannot advance " + phase)
        await edge(KEY_ESCAPE, false)
        check(find("SystemMenuView") == null, "Cancel returns to retained " + phase)

func story_flow() -> void:
    for direction in [KEY_DOWN, KEY_RIGHT]:
        for i in range(800):
            if state().get("canWaitAtInput", false): break
            await process_frame
        await key(direction)
    for i in range(1600):
        if state().get("canWaitForText", false) or state().get("canWaitForChoice", false): break
        await process_frame; OS.delay_msec(1)
    var initial := state()
    check(initial.get("wait") in ["FieldTextWait", "DialogueWait", "W1TextWait", "ChoiceWait"], "actual story reading boundary")
    var entry_button := find("SystemMenuEntry") as Control
    await mouse(entry_button, true); await mouse(entry_button, false)
    for name_ in ["Save", "Load", "Settings", "EnemyTargeting", "NewGame"]:
        check((find("System" + name_) as Button).disabled, "story prohibits " + name_)
    var story_notice := find("SystemMenuNotice") as Label
    check(story_notice != null and story_notice.is_visible_in_tree() and not story_notice.text.is_empty()
        and ("\n" in story_notice.text), "story explains deduplicated Save/Load and Settings/NewGame refusals")
    var before := state(); await frames(20)
    check(state().revision == before.revision and state().wait == before.wait, "host freezes story reading")
    geometry("SystemMenuWindow"); sample("story-paused")
    if OS.get_environment("SF2_HOST_UI_STRESS") == "1":
        var reading := find("SystemMenuReading") as ScrollContainer
        await key(KEY_RIGHT)
        check(reading.scroll_vertical > 0, "keyboard reads long unavailable reasons without selecting them")
        await key(KEY_LEFT)
    await recover("SystemMenuWindow")
    await edge(KEY_ESCAPE, true); await frames(10)
    sample("story-held-cancel")
    check(state().revision == before.revision and state().wait == before.wait, "held Cancel cannot acknowledge story")
    await edge(KEY_ESCAPE, false)
    check(find("SystemMenuView") == null, "Cancel restores the story caller")

func run() -> void:
    if case_name.begins_with("reading-"):
        await reading_run()
        return
    if output.is_empty() or not OS.get_environment("SF2_SAVE_NAMESPACE").begins_with("issue1688-"):
        push_error("Use SF2_HOST_UI_OUTPUT and a disposable issue1688-* namespace"); quit(2); return
    root.size = Vector2i(1920, 1080)
    node_added.connect(observe_node)
    if OS.get_environment("SF2_HOST_UI_STRESS") == "1":
        for path in ["res://localization/en.po", "res://localization/zh_CN.po"]:
            var catalog := load(path) as Translation
            for key_ in ["system.settings-reason", "system.new-reason", "system.settings-new-reason", "save.error.battle-selection", "host.setting-description-0", "host.help-text-1", "save.quit-dirty"]:
                catalog.add_message(key_, str(catalog.get_message(key_)).repeat(20))
            catalog.add_message("slot.record", str(catalog.get_message("slot.record")) + "\n" + "Long complete slot description · 完整的长存档说明。".repeat(30))
    host = load("res://Main.tscn").instantiate(); root.add_child(host); await frames()
    if case_name == "title":
        var entry := find("SessionEntryView")
        var visible_buttons := entry.find_children("*", "Button", true, false).filter(func(b): return b.is_visible_in_tree())
        check(visible_buttons == [find("Start")], "Start is the only visible title action")
        await key(KEY_ESCAPE)
        check(observation(entry, "ReadEntryObservationJson").get("stage") == "title" and find("SettingsView") == null, "Cancel leaves the title in place")
        await open_witch_settings()
        if find("SettingsView") != null:
            await settings_flow()
            var choice := entry.find_child("Settings", true, false) as Button
            check(observation(entry, "ReadEntryObservationJson").get("stage") == "menu" and choice.is_visible_in_tree() and choice.theme_type_variation == "EntrySelectedButton", "Back restores the Witch Settings choice")
    elif case_name == "replacement":
        await key(KEY_F10)
        check(selected_menu() == "Settings", "field system menu starts on Settings")
        await replacement_flow()
    elif case_name in ["continue", "backup", "battle-continue"]:
        await key(KEY_ENTER); await key(KEY_E)
        var entry := observation(find("SessionEntryView"), "ReadEntryObservationJson")
        if entry.visibleCharacters >= 0 and entry.visibleCharacters < entry.totalCharacters: await key(KEY_ENTER)
        await key(KEY_DOWN); await key(KEY_ENTER)
        if await wait_slots("continue-slots"):
            if case_name != "battle-continue": await key(KEY_DOWN)
            await key(KEY_ENTER)
            if case_name == "backup" and await wait_slots("recover-backup"):
                check(slots().selected == 0, "backup recovery defaults Cancel")
                geometry("SlotWindow"); sample("corrupt-primary-backup-offer")
                await key(KEY_DOWN); await key(KEY_ENTER)
            for i in range(1600):
                if (find("BattleSessionView") if case_name == "battle-continue" else find("ExplorationSessionView")) != null: break
                await process_frame; OS.delay_msec(1)
            if case_name == "battle-continue":
                check(state().get("stage") == "Movement", "ordinary Continue restores saved battle turn")
                var battle_path := OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-opening/slot1.json")
                var envelope: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(battle_path))
                var payload: Dictionary = JSON.parse_string(Marshalls.base64_to_utf8(envelope.payload))
                check(state().get("actor") == payload.data.battle.queue[payload.data.battle.cursor].actor.value, "ordinary Continue restores exact queued actor")
                sample("continued-battle"); finish(); return
            check(find("ExplorationSessionView") != null, "fresh ordinary Continue restores actual saved session")
            var slot_path := OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-opening/slot2.json")
            var record: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(slot_path))
            var payload: Dictionary = JSON.parse_string(Marshalls.base64_to_utf8(record.payload))
            check(normalized(restored.get("progress")) == payload.data, "fresh Continue restores every saved progress field at attach")
            sample("continued-field")
    else:
        var start := OS.get_environment("SF2_HOST_UI_START")
        check(host.call("StartPreVoyageLocalizationObservation", start) == "started", "existing controlled startup admits real world")
        if case_name == "battle": await battle_flow()
        elif case_name == "story": await story_flow()
        else:
            for i in range(300):
                if state().get("canWaitAtInput", false): break
                await process_frame
            check(state().get("canWaitAtInput", false), "settled connected field")
            await save_flow()
    finish()

func finish() -> void:
    if ended: return
    ended = true
    write_report()
    quit(0 if failures.is_empty() else 1)

func write_report() -> void:
    var file := FileAccess.open(output, FileAccess.WRITE)
    if file != null: file.store_string(JSON.stringify({"passed": failures.is_empty(), "checks": checks, "failures": failures, "case": case_name, "samples": samples}, "\t")); file.close()
    quit(0 if failures.is_empty() else 1)


# #2457 reads the real native controls and walks the current installed mappings.
const READING_NAV = preload("res://probes/settings_navigation.gd")
const READING_LIMIT := 15000

func reading_wait(predicate: Callable, description: String) -> bool:
    var deadline := Time.get_ticks_msec() + READING_LIMIT
    while not predicate.call() and Time.get_ticks_msec() < deadline:
        await process_frame
    var reached: bool = predicate.call()
    check(reached, description)
    if reached: await frames()
    return reached

func reading_input(action: String) -> void:
    await READING_NAV.tap(self, action)

func reading_sample(label: String, owner: Control, expected := 36) -> void:
    check(owner != null and owner.is_visible_in_tree(), label + " owner visible")
    if owner == null: return
    var candidates: Array = [owner] + owner.find_children("*", "Control", true, false)
    var texts: Array = []
    var invalid: Array = []
    for c in candidates:
        if not (c is Label or c is Button or c is LineEdit) or not c.is_visible_in_tree(): continue
        if c.text.is_empty(): continue
        var font: Font = c.get_theme_font("font")
        var size_: int = c.get_theme_font_size("font_size")
        var role_size: int = 29 if c.theme_type_variation == "ReadingHint" else expected
        var fit: bool = c.size.x + 1 >= c.get_combined_minimum_size().x and c.size.y + 1 >= c.get_combined_minimum_size().y
        var missing := []
        for codepoint in c.text.length():
            var ch: int = c.text.unicode_at(codepoint)
            if ch >= 32 and not font.has_char(ch) and not ch in missing: missing.append(ch)
        if (expected == 36 and size_ != role_size) or not fit or not missing.is_empty():
            invalid.append({"name": str(c.name), "size": size_, "expected": role_size,
                "fit": fit, "missing": missing})
        texts.append({"name": str(c.name), "size": size_, "rect": rect(c.get_global_rect()),
            "minimum": [c.get_combined_minimum_size().x, c.get_combined_minimum_size().y],
            "characters": c.text.length(), "lines": c.get_line_count() if c is Label else null,
            "tooltip": c.get_theme_font_size("font_size", "TooltipLabel") if not c.tooltip_text.is_empty() else null})
    check(not texts.is_empty() and invalid.is_empty(), label + " roles, glyphs and minimums " + str(invalid))
    var client := DisplayServer.window_get_size(root.get_window_id())
    samples.append({"label": label, "client": [client.x, client.y],
        "window": window(), "viewport": rect(root.get_visible_rect()), "focus": str(root.gui_get_focus_owner()),
        "nativeFocus": root.has_focus(), "texts": texts})

func reading_click(control: Control) -> void:
    var at := root.get_stretch_transform() * control.get_global_transform_with_canvas() * (control.size / 2)
    for pressed in [true, false]:
        var e := InputEventMouseButton.new()
        e.button_index = MOUSE_BUTTON_LEFT; e.position = at; e.global_position = at; e.pressed = pressed
        Input.parse_input_event(e); await frames()

func reading_entry() -> Dictionary:
    return observation(find("SessionEntryView"), "ReadEntryObservationJson")

func reading_witch(opening_error: bool) -> bool:
    if opening_error:
        if not await reading_wait(func(): return find("OpeningDiagnostic") != null, "Opening failure returns to title"): return false
        reading_sample("opening-error", find("SessionEntryView") as Control)
    else:
        if not await reading_wait(func(): return find("OpeningSkip") != null, "Production opening controls"): return false
        reading_sample("opening", find("OpeningControls") as Control)
        await reading_input("equipment")
        if not await reading_wait(func(): return reading_entry().get("stage") == "title", "Opening Skip reaches title"): return false
    reading_sample("title", find("SessionEntryView") as Control)
    await reading_input("confirm")
    if not await reading_wait(func(): return reading_entry().get("stage") == "dialogue", "Title reaches Witch greeting"): return false
    reading_sample("witch-prose", find("SessionEntryView") as Control)
    await reading_input("equipment")
    if not await reading_wait(func(): return reading_entry().get("stage") == "menu", "Witch menu ready"): return false
    for page in range(10):
        if not reading_entry().get("dialogue", {}).get("moreBelow", false): break
        await reading_input("confirm")
    reading_sample("witch-menu", find("SessionEntryView") as Control)
    return true

func reading_choice(id: String) -> bool:
    for step in range(4):
        if reading_entry().get("selectedAction") == id:
            await reading_input("confirm")
            return true
        await reading_input("down")
    check(false, "Witch choice reachable: " + id); return false

func reading_slot(expected: String) -> bool:
    return await reading_wait(func(): return slots().get("state") == expected, expected)

func reading_storage(directory: String) -> void:
    var slot1 := directory.path_join("sf2-opening/slot1.json")
    var slot2 := directory.path_join("sf2-opening/slot2.json")
    var existing := FileAccess.get_file_as_bytes(slot1) if FileAccess.file_exists(slot1) else PackedByteArray()
    var damaged := FileAccess.get_file_as_bytes(slot2) if FileAccess.file_exists(slot2) else PackedByteArray()
    if not await reading_choice("NewGame") or not await reading_slot("new-game-slots"): return
    reading_sample("new-slots", find("SaveSlotView") as Control)
    await reading_input("confirm")
    if not await reading_wait(func(): return find("NameEntryView") != null, "Naming opens from slot"): return
    var editor := find("NameInput") as LineEdit
    var letter := InputEventKey.new(); letter.keycode = KEY_A; letter.unicode = 65; letter.pressed = true
    Input.parse_input_event(letter); await frames()
    await edge(KEY_A, false)
    check(editor.text == "A" and editor.has_focus(), "Name edit owns the keyboard and displays typed value")
    reading_sample("name", find("NameEntryView") as Control)
    await key(KEY_ESCAPE)
    if not await reading_slot("new-game-slots"): return
    await reading_input("confirm")
    if not await reading_wait(func(): return find("NameEntryView") != null, "Name Back preserves slot route"): return
    await key(KEY_ENTER)
    if not await reading_slot("enemy-targeting"): return
    check(slots().selected == 0 and slots().choices.size() == 4, "Four difficulties with Normal focused")
    reading_sample("enemy-targeting", find("SaveSlotView") as Control)
    await reading_input("confirm")
    if not await reading_slot("confirm-new-game"): return
    reading_sample("new-confirmation", find("SaveSlotView") as Control)
    check(slots().selected == 0, "Confirmation starts on safe Back")
    if existing.is_empty():
        await reading_input("down")
        await reading_input("confirm")
        await reading_wait(func(): return FileAccess.file_exists(slot1) and find("ExplorationSessionView") != null,
            "Ordinary New Game produces a disposable production-readable slot")
        return
    check(("覆" in slots().message or "替换" in slots().message or "replace" in slots().message.to_lower()
        or "overwrite" in slots().message.to_lower()), "Existing slot confirmation describes replacement")
    await reading_input("cancel")
    if not await reading_slot("enemy-targeting"): return
    await reading_input("cancel")
    await key(KEY_ESCAPE)
    if not await reading_slot("new-game-slots"): return
    await reading_input("down"); await reading_input("confirm")
    if not await reading_slot("error"): return
    reading_sample("write-protected-slot", find("SaveSlotView") as Control)
    check("save-malformed" in (find("SlotDetail") as Label).text, "Protection retains explicit damaged-file detail")
    await reading_input("cancel")
    if not await reading_slot("new-game-slots"): return
    await reading_input("cancel")
    if not await reading_choice("Continue"): return
    if not await reading_wait(func(): return reading_entry().get("stage") == "continue-dialogue",
        "Continue's Witch transition"): return
    for page in range(12):
        if slots().get("state") == "continue-slots": break
        if reading_entry().get("stage") == "continue-dialogue": await reading_input("confirm")
        await frames()
    if not await reading_slot("continue-slots"): return
    reading_sample("continue-list", find("SaveSlotView") as Control)
    await reading_input("down"); await reading_input("confirm")
    if not await reading_slot("error"): return
    reading_sample("continue-damaged-slot", find("SaveSlotView") as Control)
    check("save-malformed" in (find("SlotDetail") as Label).text
        and FileAccess.get_file_as_bytes(slot1) == existing and FileAccess.get_file_as_bytes(slot2) == damaged,
        "Damaged Continue keeps both files byte for byte")
    await reading_input("cancel")

func reading_settings(directory: String) -> void:
    if not await reading_wait(func(): return state().get("canWaitAtInput", false), "Settled controlled field"):
        samples.append({"label": "start-refusal", "entryFailure": reading_entry().get("failure"),
            "stage": state().get("stage"), "wait": state().get("wait")})
        return
    var button := find("SystemMenuEntry") as Button
    reading_sample("persistent-menu", button)
    await reading_click(button)
    if not await reading_wait(func(): return selected_menu() == "Settings", "Native Menu click picks Settings"): return
    reading_sample("system", find("SystemMenuView") as Control)
    await reading_input("confirm")
    if not await reading_wait(func(): return settings().get("page") == "Root", "System Settings opens"): return
    var initial: Dictionary = settings()
    var prefs := directory.path_join("sf2-preferences/input.json")
    var original := FileAccess.get_file_as_bytes(prefs)
    for client in [Vector2i(1920, 1080), Vector2i(1600, 900), Vector2i(3800, 2100), Vector2i(2560, 1080)]:
        root.size = client
        await process_frame
        samples.append({"label": "resize-first-frame", "requested": [client.x, client.y],
            "window": window(), "viewport": rect(root.get_visible_rect()),
            "focus": settings().get("focus"), "menuRect": rect((find("SettingsWindow") as Control).get_global_rect())})
        await frames(6)
        geometry("SettingsWindow")
        reading_sample("settings-resize-" + str(client), find("SettingsView") as Control)
        check(root.size == client and DisplayServer.window_get_size(root.get_window_id()) == client
            and settings().get("focus") == initial.focus, "Requested native client and Settings focus " + str(client))
    await reading_click(find("Setting_display") as Control)
    check(settings().get("page") == "Display", "Resize preserves pointer picking under the actual client transform")
    await reading_input("cancel")
    root.size = Vector2i(1920, 1080); await frames(6)
    await select_setting("diagnostics")
    reading_sample("diagnostics", find("SettingsView") as Control)
    await reading_input("cancel")
    await select_setting("help"); await reading_input("confirm")
    if not await reading_wait(func(): return settings().get("help", false), "Controls Help opens"): return
    geometry("HelpWindow")
    reading_sample("help", find("ControlsHelpView") as Control)
    await reading_click(find("HelpNext") as Control)
    check(observation(find("ControlsHelpView"), "ReadControlsHelpObservationJson").get("page") == 1, "Help Next remains clickable")
    await reading_input("cancel")
    check(settings().get("focus") == "help", "Help Back restores focus")
    await select_setting("edit"); await reading_input("confirm")
    var view := find("SettingsView")
    check(await READING_NAV.row(view, "action-accelerate"), "Accelerate row reachable")
    await reading_input("confirm"); await reading_input("confirm")
    check(await READING_NAV.row(view, "add"), "Keyboard binding Add reachable")
    await reading_input("confirm")
    if settings().get("page") != "Capture": check(false, "Binding capture opens"); return
    reading_sample("capture", view as Control)
    await edge(KEY_F7, true)
    check(settings().get("page") == "Review", "Held binding key reaches Review once")
    reading_sample("binding-review", view as Control)
    await edge(KEY_F7, false)
    for page in range(5):
        if settings().get("page") == "Root": break
        await reading_input("cancel")
    check(settings().get("page") == "Root", "Binding Back unwinds to Settings")
    check(await READING_NAV.row(view, "reset-page"), "Reset footer remains reachable")
    reading_sample("reset", view as Control)
    await reading_input("confirm")
    check(settings().get("reset", false), "Reset remains staged until Apply")
    await reading_input("cancel")
    check(settings().is_empty() and FileAccess.get_file_as_bytes(prefs) == original, "Cancel preserves installed preference bytes")
    await reading_input("confirm")
    await select_setting("flash"); await reading_input("confirm")
    var next_flash: bool = not initial.applied.ReducedFlash
    check(settings().draft.ReducedFlash == next_flash and settings().applied.ReducedFlash != next_flash,
        "Reduced flash is staged until Apply")
    await reading_input("cancel")
    await select_setting("apply")
    var apply_key: InputEventKey = InputMap.action_get_events("sf2_confirm").filter(func(e): return e is InputEventKey)[0]
    await edge(apply_key.keycode, true)
    check(settings().is_empty() and selected_menu() == "Settings"
        and (find("SystemSettings") as Button).get_theme_font_size("font_size") == READING_NAV.BODY_SIZE,
        "Held Apply returns once and leaves the System body role fixed")
    await edge(apply_key.keycode, false)
    var saved: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(prefs))
    check(not saved.has("largeText") and saved.reducedFlash == next_flash, "Ordinary preferences omit the retired key")
    await reading_input("confirm")
    check(settings().applied.ReducedFlash == next_flash, "Remounted Settings reads installed preference")
    root.size = Vector2i(1280, 720); await frames(8)
    if not await reading_wait(func(): return find("WindowRecoveryView") != null, "Native undersize enters Recovery"): return
    reading_sample("window-recovery", find("WindowRecoveryView") as Control)
    await reading_input("cancel")
    if not await reading_wait(func(): return find("WindowQuitView") != null, "Recovery Quit opens consequence panel"): return
    reading_sample("window-quit", find("WindowQuitView") as Control)
    await reading_input("cancel")
    root.size = Vector2i(1920, 1080); await frames(8)
    check(find("WindowRecoveryView") == null and settings().applied.ReducedFlash == next_flash
        and settings().get("focus") == initial.focus, "Supported client restores installed Settings focus")
    await reading_input("cancel")
    var save := find("SystemSave") as Button
    var reason := find("SystemMenuNotice") as Label
    check(save.disabled and reason.is_visible_in_tree() and reason.get_theme_font_size("font_size") == 36,
        "The controlled field's Save refusal remains readable body")

func reading_run() -> void:
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    var save_root := OS.get_environment("SF2_SAVE_ROOT")
    if output.is_empty() or not space.begins_with("issue2457-") or not save_root.is_absolute_path() or DisplayServer.get_name() == "headless":
        push_error("Reading observation needs a native client and a disposable #2457 namespace"); quit(2); return
    if case_name in ["reading-system-overflow","reading-relative-preview"]:
        await reading_system_preview()
        return
    var directory := save_root.path_join(space)
    root.size = Vector2i(1920, 1080)
    host = load("res://Main.tscn").instantiate(); root.add_child(host)
    root.grab_focus()
    await frames(8)
    if case_name == "reading-host":
        await reading_settings(directory)
    elif await reading_witch(case_name == "reading-cold"):
        if case_name == "reading-cold":
            if await reading_choice("Settings"):
                check(settings().get("applied", {}).get("MusicVolume") == 57,
                    "Cold launch reads the saved volume from the fixed-reading fixture")
                reading_sample("cold-prefs", find("SettingsView") as Control)
                await reading_input("cancel")
        else:
            await reading_storage(directory)
    var prep := observation(host, "ReadEntryPreparationObservationJson")
    samples.append({"label": "working-set", "bytes": prep.get("peakWorkingSet", 0)})
    check(int(prep.get("peakWorkingSet", 0)) < 3 * 1024 * 1024 * 1024, "Native working set below 3 GiB")
    if not failures.is_empty(): finish(); return
    var session := observation(host, "ReadPersistenceObservationJson")
    if session.get("sessionId") == null:
        write_report()
        host.notification(Node.NOTIFICATION_WM_CLOSE_REQUEST)
        return
    host.notification(Node.NOTIFICATION_WM_CLOSE_REQUEST)
    if not await reading_slot("confirm-quit"): finish(); return
    reading_sample("ordinary-quit", find("SaveSlotView") as Control)
    await reading_input("down")
    write_report()
    await reading_input("confirm")

func system_preview_geometry(phase: String) -> bool:
    var title := find("SystemMenuTitle") as Label
    var action_bar := find("ActionHintBar") as Control
    var panel := find("SystemMenuWindow") as PanelContainer
    var reading := find("SystemMenuReading") as ScrollContainer
    var client := DisplayServer.window_get_size(root.get_window_id())
    var viewport := panel.get_viewport_rect()
    var bar := reading.get_v_scroll_bar()
    var bar_obs: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson")).actionBar
    var fits := viewport.encloses(panel.get_global_rect()) and is_equal_approx(panel.size.x, 960.0) and panel.size.y <= 920
    fits = fits and find("SystemMenuHint") == null \
        and panel.get_global_rect().encloses(title.get_global_rect()) \
        and title.is_visible_in_tree() and action_bar != null and action_bar.is_visible_in_tree() \
        and viewport.encloses(action_bar.get_global_rect()) \
        and not panel.get_global_rect().intersects(action_bar.get_global_rect()) \
        and title.get_theme_font_size("font_size") == READING_NAV.BODY_SIZE \
        and int(bar_obs.hintFontSize) == READING_NAV.HINT_SIZE
    samples.append({"label":phase,"client":[client.x,client.y],"dpi":DisplayServer.screen_get_dpi(root.current_screen),
        "viewport":rect(viewport),"panel":rect(panel.get_global_rect()),"title":rect(title.get_global_rect()),
        "actionBar":rect(action_bar.get_global_rect()) if action_bar != null else [],"reading":rect(reading.get_global_rect()),
        "readingMinimum":reading.get_combined_minimum_size().y,"scrollMode":reading.vertical_scroll_mode,
        "scrollRange":bar.max_value-bar.page,"scrollVisible":bar.visible,"fits":fits})
    return fits and reading.clip_contents and reading.vertical_scroll_mode == ScrollContainer.SCROLL_MODE_AUTO \
        and bar.visible and bar.max_value > bar.page

func system_preview_pointer(picture: Control, game_point: Vector2, button: MouseButton) -> void:
    var viewport_size := host.get_viewport().get_visible_rect().size
    var at := root.get_stretch_transform() * picture.get_global_transform_with_canvas() * (game_point * picture.size / viewport_size)
    for pressed in [true, false]:
        var event := InputEventMouseButton.new()
        event.button_index = button; event.position = at; event.global_position = at; event.pressed = pressed
        Input.parse_input_event(event)
        await frames()

func system_preview_controls(picture: Control, locale: String) -> void:
    var reading := find("SystemMenuReading") as ScrollContainer
    var clip := reading.get_global_rect()
    var bar := reading.get_v_scroll_bar()
    var right_before := reading.scroll_vertical
    await key(KEY_RIGHT)
    check(reading.scroll_vertical > right_before, locale + " Right scrolls the reading viewport")
    for attempt in 20:
        if reading.scroll_vertical == 0: break
        await key(KEY_LEFT)
    check(reading.scroll_vertical == 0, locale + " Left returns to the first refusal")
    var notice := find("SystemMenuNotice") as Label
    var before := reading.scroll_vertical
    for attempt in 30:
        if notice.get_global_rect().end.y <= clip.end.y or reading.scroll_vertical >= bar.max_value - bar.page: break
        await system_preview_pointer(picture, clip.get_center(), MOUSE_BUTTON_WHEEL_DOWN)
    var bounds := notice.get_global_rect()
    check(notice.is_visible_in_tree() and notice.get_line_count() >= 10 and notice.get_line_count() == notice.get_visible_line_count()
        and notice.get_theme_font_size("font_size") == READING_NAV.BODY_SIZE and reading.scroll_vertical > before
        and bounds.end.y <= clip.end.y + 1,
        locale + " wheel scrolls through every line of deduplicated SystemMenuNotice")
    samples.append({"label":locale+"-SystemMenuNotice","lines":notice.get_line_count(),"bounds":rect(bounds),"scroll":reading.scroll_vertical})
    var settings_button := find("SystemSettings") as Button
    var above := Rect2(Vector2(clip.position.x, 0.0), Vector2(clip.size.x, clip.position.y))
    var clipped := settings_button.get_global_rect().intersection(above)
    for attempt in 20:
        if clipped.has_area() or reading.scroll_vertical <= 0: break
        await system_preview_pointer(picture, clip.get_center(), MOUSE_BUTTON_WHEEL_UP)
        clipped = settings_button.get_global_rect().intersection(above)
    check(clipped.has_area(), locale + " finds an off-clip portion of the scrolled Settings button")
    if clipped.has_area():
        await system_preview_pointer(picture, clipped.get_center(), MOUSE_BUTTON_LEFT)
        check(find("SettingsView") == null and selected_menu() == "Settings", locale + " clipped Settings does not pick")
    var quit_button := find("SystemQuit") as Button
    await key(KEY_UP)
    check(selected_menu() == "Quit" and clip.grow(1).encloses(quit_button.get_global_rect()),
        locale + " keyboard selection scrolls Quit into view")
    await key(KEY_DOWN)
    check(selected_menu() == "Settings" and clip.grow(1).encloses(settings_button.get_global_rect()),
        locale + " keyboard selection scrolls Settings into view")
    await system_preview_pointer(picture, settings_button.get_global_rect().intersection(clip).get_center(), MOUSE_BUTTON_LEFT)
    check(settings().get("page") == "Root", locale + " visible Settings row accepts the click")
    await key(KEY_X)
    check(find("SettingsView") == null and selected_menu() == "Settings", locale + " Settings Back restores System")
    check(system_preview_geometry(locale+"-after-settings"), locale + " title and hint stay in bounds after Settings")

func preview_dock(panel: Dictionary, label: String) -> void:
    var viewport := host.get_viewport().get_visible_rect()
    var bar := find("ActionHintBar") as Control
    var entry := find("SystemMenuEntry") as Control
    var box := Rect2(panel.x,panel.y,panel.width,panel.height)
    check(viewport.size == Vector2(1920,1080) and bar != null and bar.get_global_rect().end.y == 1054
        and bar.get_global_rect().grow(1).encloses(entry.get_global_rect())
        and box.position == Vector2(1328,32) and viewport.grow(-32).encloses(box) and not box.intersects(bar.get_global_rect()),
        label+" retains the 1080p bottom Menu and service anchors")
    samples.append({"label":label,"viewport":rect(viewport),"menu":rect(entry.get_global_rect()),"panel":rect(box)})

func relative_preview(demo: Node, picture: Control) -> void:
    await key(KEY_X)
    await key(KEY_F7)
    host = demo.get_node("ProductionViewport/GameRoot")
    if not await reading_wait(func(): return state().get("fieldMenu",{}).get("visible",false), "F7 field root"): return
    preview_dock(state().fieldMenu.menu.rect,"F7 field root")
    await key(KEY_X)
    var entry := find("FieldMenuShortcut") as Control
    var footer := find("ActionHintBar") as Control
    check(entry.is_visible_in_tree() and footer.get_global_rect().encloses(entry.get_global_rect())
        and footer.get_global_rect().end.y == 1054, "F7 Adventure stays in the composite reference footer")
    await system_preview_pointer(picture, entry.get_global_rect().get_center(), MOUSE_BUTTON_LEFT)
    check(state().fieldMenu.visible, "F7 mapped pointer reaches Adventure")
    await key(KEY_X)
    await key(KEY_F3)
    host = demo.get_node("ProductionViewport/GameRoot")
    if not await reading_wait(func(): return state().get("church",{}).get("page") == "services", "F3 Church root"): return
    var church := state()
    preview_dock(church.church.panelRect,"F3 Church root")
    await key(KEY_ENTER)
    if not await reading_wait(func(): return state().get("church",{}).get("page") == "offer", "F3 real Raise quote"): return
    var quote: Dictionary = state().church
    var quote_box := Rect2(quote.panelRect.x, quote.panelRect.y, quote.panelRect.width, quote.panelRect.height)
    var quote_vp := host.get_viewport().get_visible_rect()
    var quote_bar := find("ActionHintBar") as Control
    check(quote.get("centered", false) == true and is_equal_approx(quote_box.get_center().x, quote_vp.get_center().x)
        and quote_vp.grow(-32).encloses(quote_box) and quote_bar != null and not quote_box.intersects(quote_bar.get_global_rect()),
        "F3 Raise quote uses centered single-column workspace above ActionHintBar")
    await key(KEY_X)
    for i in 8:
        if state().church.page == "services": break
        await key(KEY_ENTER if state().church.page == "result" else KEY_X)
    check(state().church.page == "services" and state().church.index == 0 and state().gold == church.gold
        and state().party == church.party, "Declining the quote restores Church focus and resources")
    await key(KEY_X)
    if not await reading_wait(func(): return state().get("canWaitAtInput",false), "Church returns to field"): return
    await key(KEY_F10)
    check(find("SystemMenuView") != null, "F10 covers the returned field")

func reading_system_preview() -> void:
    # Extend the real authored field refusal with the locale's own copy so the deduplicated notice overflows 920px.
    for path in ["res://localization/en.po", "res://localization/zh_CN.po"]:
        var catalog := load(path) as Translation
        var copy := str(catalog.get_message("save.error.busy"))
        catalog.add_message("save.error.busy", (copy + "\n").repeat(16).strip_edges())
    var demo: Node = load("res://probes/previews/DesignPreview.tscn").instantiate()
    var first := {"phase":"open-zh-first-draw","client":Vector2i(1600,900),"checked":false}
    var draw := func() -> void:
        if first.checked or host == null or DisplayServer.window_get_size(root.get_window_id()) != first.client: return
        var panel := find("SystemMenuWindow") as Control
        var bar := find("ActionHintBar") as Control
        if panel == null or not panel.is_visible_in_tree() or bar == null or not bar.is_visible_in_tree(): return
        first.checked = true
        check(system_preview_geometry(first.phase), first.phase + " panel, title, footer and reading fit")
    root.size = first.client
    RenderingServer.frame_pre_draw.connect(draw)
    root.add_child(demo); root.grab_focus()
    host = demo.get_node("ProductionViewport/GameRoot")
    var picture := demo.get_node("ProductionPicture") as Control
    if not await reading_wait(func(): return first.checked, "First native draw of the 1600×900 F10 sample"):
        RenderingServer.frame_pre_draw.disconnect(draw); finish(); return
    check(system_preview_geometry("open-zh-settled"), "1600×900 settled System geometry")
    await system_preview_controls(picture, "zh-CN")
    first.phase = "resize-zh-first-draw"; first.client = Vector2i(2560,1440); first.checked = false
    root.size = first.client
    if not await reading_wait(func(): return first.checked, "First draw after actual 2560×1440 resize"):
        RenderingServer.frame_pre_draw.disconnect(draw); finish(); return
    check(system_preview_geometry("resize-zh-settled"), "2560×1440 settled System geometry")
    await key(KEY_X)
    check(find("SystemMenuView") == null and state().get("canWaitAtInput",false), "Cancel restores the field")
    await key(KEY_L)
    var applied := observation(host,"ReadSettingsHostObservationJson")
    check(applied.get("applied",{}).get("Language") == "en", "Preview switched to English")
    first.phase = "open-en-first-draw"; first.checked = false
    await key(KEY_F10)
    if not await reading_wait(func(): return first.checked, "First native draw of the English System Menu"):
        RenderingServer.frame_pre_draw.disconnect(draw); finish(); return
    check(system_preview_geometry("open-en-settled"), "English settled System geometry")
    await system_preview_controls(picture, "en")
    RenderingServer.frame_pre_draw.disconnect(draw)
    if case_name == "reading-relative-preview": await relative_preview(demo, picture)
    var peak := int(observation(host, "ReadEntryPreparationObservationJson").get("peakWorkingSet",0))
    samples.append({"label":"working-set","bytes":peak})
    check(peak > 0 and peak < 3 * 1024 * 1024 * 1024, "Native working set below 3 GiB")
    await key(KEY_UP); await key(KEY_ENTER)
    if await reading_slot("confirm-quit"):
        await key(KEY_DOWN)
        check(slots().get("selected") == 1, "Ordinary Quit selected")
        await key(KEY_ENTER)
        check(not is_instance_valid(host) or host.get_parent() == null, "Ordinary Quit releases the covered session in the preview")
    demo.queue_free()
    await frames()
    finish()
