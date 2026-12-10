extends "res://probes/host_ui_observation.gd"

# Numbered files admitted by the production reader before this native observation.
var storage: String
var chinese: bool
var local_time: String
var before: Dictionary

func _initialize() -> void:
    create_timer(130).timeout.connect(func(): check(false, "Save summary deadline"); finish())
    call_deferred("run")

func run() -> void:
    node_added.connect(observe_node)
    var prefix := "issue2804" if case_name == "tristan" else "issue2477"
    for suffix in ["en", "zh"]:
        var space: String = prefix + "-" + suffix
        OS.set_environment("SF2_SAVE_NAMESPACE", space)
        chinese = suffix == "zh"
        restored.clear()
        await run_language()
        if is_instance_valid(host):
            root.remove_child(host)
            host.free()
            host = null
            await frames(12)
    finish()

func run_language() -> void:
    var failures_before := failures.size()
    var save_root := OS.get_environment("SF2_SAVE_ROOT")
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    local_time = OS.get_environment("SF2_2477_LOCAL_TIME")
    var tristan := case_name == "tristan"
    var last_slot := 5 if tristan else 8
    storage = save_root.path_join(space).path_join("sf2-opening")
    if not require(not output.is_empty() and (tristan or not local_time.is_empty()) and save_root.is_absolute_path()
            and space.get_file() == space
            and FileAccess.file_exists(path(last_slot)) and not FileAccess.file_exists(path(last_slot + 1))
            and DisplayServer.get_name() != "headless", "Dedicated native fixture namespace"):
        return
    before = files()
    root.size = Vector2i(1920, 1080)
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    # This is the task-owned window on the unshown Windows desktop.
    root.grab_focus()
    await frames(8)
    if await open_history():
        if tristan: await review_tristan()
        else: await review_history()
    if tristan:
        check(files() == before, "Tristan review preserves primary and backup bytes")
    elif failures.size() == failures_before:
        if chinese: await battle_continue()
        else: await field_save()
    var preparation := observation(host, "ReadEntryPreparationObservationJson")
    check(preparation.get("peakWorkingSet", 0) < 3 * 1024 * 1024 * 1024, "Native working set below 3 GiB")
    samples.append({"label": "working-set", "language": "zh-CN" if chinese else "en", "bytes": preparation.get("peakWorkingSet")})

func require(ok: bool, message: String) -> bool:
    check(ok, message)
    return ok

func path(slot: int, ext := "json") -> String:
    return storage.path_join("slot%d.%s" % [slot, ext])

func files() -> Dictionary:
    var result := {}
    for slot in range(1, 10):
        for ext in ["json", "bak"]:
            var file := path(slot, ext)
            result[file.get_file()] = FileAccess.get_file_as_bytes(file) if FileAccess.file_exists(file) else PackedByteArray()
    return result

func entry() -> Dictionary:
    return observation(find("SessionEntryView"), "ReadEntryObservationJson")

func open_history() -> bool:
    var till := Time.get_ticks_msec() + 25000
    while entry().is_empty() and Time.get_ticks_msec() < till:
        var opening := observation(host, "ReadOpeningObservationJson")
        if opening.get("active", false) and find("OpeningSkip") != null:
            await key(KEY_E)
        await process_frame
    var finished := observation(host, "ReadOpeningObservationJson")
    samples.append({"label": "opening-handoff", "opening": finished, "entryStage": entry().get("stage")})
    if not require(entry().get("stage") == "title" and not finished.get("active", true)
            and finished.get("result") == "skipped" and finished.get("journey") == null,
            "Opening Skip reaches an independent title with no campaign session"): return false
    await key(KEY_ENTER)
    await key(KEY_E)
    till = Time.get_ticks_msec() + 25000
    while entry().get("stage") != "menu" and Time.get_ticks_msec() < till: await process_frame
    if not require(entry().get("stage") == "menu" and entry().get("failure") == null, "Witch menu ready"): return false
    var button := find("Continue") as Button
    for i in range(4):
        if entry().get("selectedAction") == "Continue": break
        await key(KEY_DOWN)
    if not require(button != null and not button.disabled and entry().get("selectedAction") == "Continue",
            "Witch Continue selected"): return false
    await key(KEY_ENTER)
    till = Time.get_ticks_msec() + 20000
    while slots().get("state") != "continue-slots" and Time.get_ticks_msec() < till:
        if entry().get("stage") == "continue-dialogue": await key(KEY_ENTER)
        await process_frame
    return await wait_slots("continue-slots")

func row(slot: int, location: String, battle := false) -> String:
    return "%s %d · WWWWWWW\n%s 1 · %s\n%s · %s" % [
        "槽位" if chinese else "Slot", slot, "等级" if chinese else "Lv.", local_time,
        ("战斗中" if battle else "探索中") if chinese else ("In battle" if battle else "Exploring"), location]

func review_tristan() -> void:
    review_tristan_rows("continue")
    check(observation(host, "ReadPersistenceObservationJson").get("sessionId") == null,
        "Continue preview has no attached session")
    var selected := 1 if chinese else 0
    if selected == 1: await key(KEY_DOWN)
    if not require(slots().get("selected") == selected, "Selected Tristan field record"): return
    await key(KEY_ENTER)
    if not await wait_attach(false): return
    var landing: Dictionary = restored.get("progress", {}).get("Landing", {})
    var position: Dictionary = landing.get("Position", {})
    check(landing.get("Map", {}).get("Value") == "map-15"
        and position.get("X") == (12 if chinese else 31)
        and position.get("Y") == (16 if chinese else 30), "Continue attaches the original Tristan landing")
    if await open_save():
        review_tristan_rows("save")


func review_tristan_rows(label: String) -> void:
    var place := "特里斯坦" if chinese else "Tristan"
    var expected := [place, place, "密图拉神殿外" if chinese else "Mitula Shrine exterior",
        "密图拉神殿" if chinese else "Mitula Shrine", "地点未知" if chinese else "Location unknown"]
    var choices: Array = slots().get("choices", [])
    var offset := 1 if label == "save" else 0
    check(choices.size() == expected.size() + offset, label + " shows the five stored records")
    var buttons := find("SaveSlotView").find_children("*", "Button", true, false)
    var rows := []
    for i in range(expected.size()):
        var prefix := "%s %d · " % ["槽位" if chinese else "Slot", i + 1]
        var text_: String = choices[i + offset] if i + offset < choices.size() else ""
        var visible := buttons.any(func(button): return button.is_visible_in_tree() and button.text == text_)
        check(visible and text_.begins_with(prefix) and text_.ends_with(" · " + expected[i]),
            "%s %s slot %d reads %s" % [label, "zh-CN" if chinese else "en", i + 1, expected[i]])
        rows.append(text_)
    samples.append({"label": label, "language": "zh-CN" if chinese else "en", "rows": rows})


func review_history() -> void:
    var page_one := [
        row(1, "格兰希尔" if chinese else "Granseal"),
        row(2, "格兰希尔" if chinese else "Granseal"),
        row(3, "格兰希尔城外" if chinese else "Outside Granseal"),
        row(4, "哈维尔的家 · 耶尔村外" if chinese else "Hawel’s house · outside Yeel"),
        row(5, "新格兰希尔城外" if chinese else "Outside New Granseal"),
        row(6, "新格兰希尔城东" if chinese else "East of New Granseal"),
        "下一页存档" if chinese else "More saves"]
    check(slots().get("choices") == page_one, "Continue lists ordered current records and next page")
    check(window().client.width == 1920 and window().client.height == 1080, "Ordinary client geometry")
    inspect_rows("continue-normal")
    await key(KEY_UP)
    var reading := find("SlotReading") as ScrollContainer
    check(slots().get("selected") == 6 and reading.scroll_vertical > 0, "Wrapped selection scrolls to More")
    await key(KEY_ENTER)
    if not await wait_slots("continue-slots"): return
    var page_two := [
        row(7, "古代之塔" if chinese else "Ancient Tower", true),
        row(8, "新格兰希尔" if chinese else "New Granseal"),
        "上一页存档" if chinese else "Previous saves"]
    check(slots().get("choices") == page_two and slots().get("selected") == 0,
        "Second Continue page begins with battle and town, without Create")
    root.size = Vector2i(3800, 2100)
    await frames(8)
    check(window().client.width >= 3700 and window().client.height >= 2000 and window().allowed,
        "Near-4K client geometry")
    inspect_rows("continue-large")
    check(observation(host, "ReadPersistenceObservationJson").sessionId == null and files() == before,
        "History preview mounts no game and changes no files")

func inspect_rows(label: String) -> void:
    geometry("SlotWindow")
    var reading := find("SlotReading") as ScrollContainer
    var rows := find("SaveSlotView").find_children("*", "Button", true, false)
    for item in rows:
        var button := item as Button
        check(button.size.y + 1 >= button.get_combined_minimum_size().y
            and button.size.x <= reading.size.x + 1
            and button.get_theme_font_size("font_size") == 36, "Readable slot button " + button.text.get_slice("\n", 0))
    sample(label)

func field_save() -> void:
    await key(KEY_UP)
    await key(KEY_ENTER)
    if not await wait_slots("continue-slots"): return
    check(slots().get("selected") == 0, "Previous page starts at first Continue slot")
    await pad(JOY_BUTTON_DPAD_DOWN)
    if not require(slots().get("selected") == 1, "Gamepad selects field slot 2"): return
    await key(KEY_ENTER)
    if not await wait_attach(false): return
    var landing: Dictionary = restored.get("progress", {}).get("Landing", {})
    check(landing.get("Map", {}).get("Value") == "map-3" and landing.get("Position", {}).get("X") == 32
        and landing.get("Position", {}).get("Y") == 13 and files() == before,
        "Ordinary Continue attaches the chosen field and preserves history")

    root.size = Vector2i(1920, 1080)
    await frames(8)
    if not await open_save(): return
    check(slots().get("choices", [])[0] == "Create a new save (Slot 9)", "Save lists Create first")
    check(slots().get("choices", []).slice(1, 7).map(func(s): return s.get_slice(" · ", 0))
        == ["Slot 1", "Slot 2", "Slot 3", "Slot 4", "Slot 5", "Slot 6"], "Existing slot order stable")
    var persistence := observation(host, "ReadPersistenceObservationJson")
    inspect_rows("save-normal")
    await key(KEY_UP)
    await key(KEY_ENTER)
    if not await wait_slots("save-slots"): return
    check(slots().get("choices", []).size() == 4 and slots().get("choices", [])[0] == "Create a new save (Slot 9)"
        and slots().get("choices", [])[1].begins_with("Slot 7") and slots().get("choices", [])[2].begins_with("Slot 8"),
        "Second Save page keeps pinned Create and ordered slots")
    await key(KEY_UP)
    await key(KEY_ENTER)
    if not await wait_slots("save-slots"): return
    await key(KEY_DOWN)
    await pad(JOY_BUTTON_DPAD_DOWN)
    if not require(slots().get("selected") == 2, "Keyboard and gamepad reach slot 2 with Create first"): return
    await click_selected()
    if not await wait_slots("confirm-save"): return
    check(slots().get("selected") == 0 and "Slot 2" in slots().get("message", ""),
        "Pointer opens the selected overwrite with Cancel first")
    await key(KEY_ENTER)
    if not await wait_slots("save-slots"): return
    var after := observation(host, "ReadPersistenceObservationJson")
    check(slots().get("selected") == 2 and files() == before and after.sessionId == persistence.sessionId
        and after.revision == persistence.revision, "Cancel restores slot 2 without publishing or advancing")
    await key(KEY_ESCAPE)
    check(selected_menu() == "Save" and find("SaveSlotView") == null, "Back restores the system Save row")
    await key(KEY_ENTER)
    if not await wait_slots("save-slots"): return
    await key(KEY_ENTER)
    if not await publish_slot(): return
    var created := files()
    check(not created["slot9.json"].is_empty() and created["slot9.bak"].is_empty(), "Create publishes slot 9")
    created["slot9.json"] = PackedByteArray()
    check(created == before, "Create preserves all prior slot bytes")
    if not await open_save(): return
    check(slots().get("choices", [])[0] == "Create a new save (Slot 10)", "Create follows the next free number")
    await key(KEY_DOWN)
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    if not await publish_slot(): return
    var overwritten := files()
    check(overwritten["slot2.json"] != before["slot2.json"] and overwritten["slot2.bak"] == before["slot2.json"],
        "Overwrite publishes slot 2 and retains its displaced primary")
    overwritten["slot2.json"] = before["slot2.json"]
    overwritten["slot2.bak"] = before["slot2.bak"]
    overwritten["slot9.json"] = PackedByteArray()
    check(overwritten == before, "Overwrite preserves unrelated slot files")

func battle_continue() -> void:
    await key(KEY_ENTER)
    if not await wait_attach(true): return
    check(observation(host, "ReadPersistenceObservationJson").sessionId != null and files() == before,
        "Ordinary Continue mounts the saved battle without writing history")
    sample("battle-continued")

func wait_attach(battle: bool) -> bool:
    var till := Time.get_ticks_msec() + 20000
    while Time.get_ticks_msec() < till:
        if entry().get("stage") == "continue-dialogue": await key(KEY_ENTER)
        if battle and state().get("stage") == "Movement" and state().get("stopReason") == "PlayerInput": return true
        if not battle and not restored.is_empty() and state().get("canWaitAtInput", false): return true
        await process_frame
    return require(false, "Ordinary Continue reaches player input")

func open_save() -> bool:
    root.grab_focus()
    await edge(KEY_ESCAPE, false)
    if not require(root.has_focus(), "Native client has input focus before the Save menu"): return false
    await key(KEY_ESCAPE)
    for i in range(300):
        if find("SystemMenuView") != null: break
        await process_frame
    if find("SystemMenuView") == null:
        sample("system-menu-unavailable")
        return require(false, "System Menu opens")
    await choose_system_action("Save")
    return await wait_slots("save-slots")

func click_selected() -> void:
    var buttons := find("SaveSlotView").find_children("*", "Button", true, false)
    var button: Button = buttons[int(slots().selected)]
    var point := root.get_stretch_transform() * (button.get_global_transform_with_canvas() * (button.size / 2))
    for pressed in [true, false]:
        var event := InputEventMouseButton.new()
        event.button_index = MOUSE_BUTTON_LEFT
        event.position = point
        event.global_position = point
        event.pressed = pressed
        Input.parse_input_event(event)
        await frames()

func publish_slot() -> bool:
    if not await wait_slots("confirm-save"): return false
    if not require(slots().get("selected") == 0, "Save confirmation begins on Cancel"): return false
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    if not await wait_slots("saved"): return false
    await key(KEY_ENTER)
    return require(find("SaveSlotView") == null and state().get("canWaitAtInput", false), "Save and return reaches field input")
