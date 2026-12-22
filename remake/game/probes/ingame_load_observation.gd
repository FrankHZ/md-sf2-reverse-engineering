extends "res://probes/numbered_save_review.gd"

# Disposable production-host inputs only. No session setters, screenshots or player files.
func run() -> void:
    if case_name == "trial-progress":
        await trial_progress()
        if is_instance_valid(host):
            host.queue_free()
            await frames(8)
        finish()
        return
    if case_name in ["inspect", "inspect-witch", "inspect-witch-retry", "inspect-witch-success"]:
        await inspect_load()
        finish()
        return
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    storage = OS.get_environment("SF2_SAVE_ROOT").path_join(space).path_join("sf2-opening")
    if output.is_empty() or not space.begins_with("issue2286-") or space.get_file() != space \
            or not storage.is_absolute_path() or not DirAccess.dir_exists_absolute(storage):
        push_error("Select a fresh issue2286-* disposable namespace and output")
        quit(2)
        return
    root.size = Vector2i(1920, 1080)
    node_added.connect(observe_node)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    await frames(6)
    await key(KEY_E)
    if not require(host.call("StartPreVoyageLocalizationObservation", OS.get_environment("SF2_HOST_UI_START")) == "started", "controlled initial field admission"):
        finish(); return
    if case_name == "battle":
        await battle_load()
        finish(); return
    if not await settled(): finish(); return
    if case_name == "story":
        await key(KEY_LEFT)
        await frames(30)
        await key(KEY_ENTER)
        for i in range(600):
            if state().get("canWaitForText", false): break
            await process_frame
        if require(state().get("canWaitForText", false), "ordinary NPC Talk reaches text"):
            await key(KEY_F10)
            check((find("SystemLoad") as Button).disabled, "story text refuses Load")
            check(not (find("SystemMenuNotice") as Label).text.is_empty(), "busy Load explains refusal")
            var paused := gameplay()
            sample("story-load-refused")
            await edge(KEY_ESCAPE, true)
            await frames(20)
            check(gameplay() == paused, "held return does not acknowledge story")
            await edge(KEY_ESCAPE, false)
        finish(); return
    if not await open_save(): finish(); return
    if not await choose("2"): finish(); return
    if not await publish(): finish(); return
    var original := slot_bytes(2)
    var initial := state()
    await key(KEY_RIGHT)
    await key(KEY_F10)
    for i in range(300):
        if find("SystemMenuView") != null: break
        await process_frame
    await frames(3)
    var before := gameplay()
    check(before.sessionId == initial.sessionId, "ordinary movement retains session")
    await choose_system_action("Load")
    if not await wait_slots("confirm-load"): finish(); return
    check(slots().selected == 0, "unsaved progress confirmation defaults Cancel")
    await key(KEY_ENTER)
    check(selected_menu() == "Load" and gameplay() == before, "warning Cancel preserves exact old session and Load focus")
    if not await load_history(): finish(); return
    await key(KEY_ESCAPE)
    check(selected_menu() == "Load" and gameplay() == before, "history Cancel preserves exact old session and Load focus")
    for kind in ["future", "incompatible"]:
        var envelope: Dictionary = JSON.parse_string(original.get_string_from_utf8())
        # Preserve integer wire spelling; Godot JSON parse/stringify makes 6 into 6.0.
        var raw := Marshalls.base64_to_utf8(envelope.payload)
        var pattern := RegEx.new()
        if kind == "future":
            pattern.compile('"formatVersion"\\s*:\\s*[0-9]+')
            raw = pattern.sub(raw, '"formatVersion":99')
        else:
            pattern.compile('"rules"\\s*:\\s*"[^"]+"')
            raw = pattern.sub(raw, '"rules":"incompatible-load-control"')
        envelope.payload = Marshalls.utf8_to_base64(raw)
        envelope.sha256 = raw.sha256_text().to_upper()
        write_bytes("slot2.json", JSON.stringify(envelope).to_utf8_buffer())
        if not await load_history(): finish(); return
        await choose("2")
        if not await wait_slots("error"): finish(); return
        check(gameplay() == before, kind + " record preserves old session")
        if kind == "incompatible":
            check(slots().message in ["This save needs the matching content/rules. The file has been kept.", "此存档需要匹配的内容／规则，文件已保留。"], "incompatible rules reach compatibility refusal")
        sample(kind + "-record")
        await key(KEY_ESCAPE)
    write_bytes("slot2.json", original)
    # A file changed after listing must be reread, not restored from the row cache.
    if not await load_history(): finish(); return
    write_bytes("slot2.json", "{".to_utf8_buffer())
    await choose("2")
    if not await wait_slots("error"): finish(); return
    check(gameplay() == before, "changed record does not replace or mutate old session")
    sample("changed-record")
    await key(KEY_ESCAPE)
    if not await load_history(): finish(); return
    await choose("2")
    if not await wait_slots("error"): finish(); return
    check(gameplay() == before, "damaged record leaves old session usable")
    sample("damaged-record")
    await key(KEY_ESCAPE)
    write_bytes("slot2.bak", original)
    if not await load_history(): finish(); return
    await choose("2")
    if not await wait_slots("recover-backup"): finish(); return
    check(slots().selected == 0, "backup recovery defaults Cancel")
    await key(KEY_ENTER)
    check(slot_bytes(2) == "{".to_utf8_buffer() and gameplay() == before, "recovery Cancel preserves storage and old session")
    if not await wait_slots("continue-slots"): finish(); return
    check(slots().selected == 1, "recovery Cancel returns to slot 2")
    await key(KEY_ENTER)
    if not await wait_slots("recover-backup"): finish(); return
    await key(KEY_DOWN)
    var old_field := find("ExplorationSessionView")
    var old_battle := find("BattleSessionView")
    restored = {}
    await edge(KEY_ENTER, true)
    if not await replacement(before.sessionId): finish(); return
    check(not is_instance_valid(old_field) and not is_instance_valid(old_battle), "old field and battle projections released")
    check(slot_bytes(2) == original, "explicit backup recovery publishes original bytes")
    check(find("SessionEntryView") == null and find("SystemMenuView") == null and find("SaveSlotView") == null, "loaded gameplay bypasses title and Witch")
    var held := gameplay()
    await frames(15)
    check(gameplay().progress == held.progress and state().get("wait") == null, "held confirmation cannot move or interact in new gameplay")
    await edge(KEY_ENTER, false)
    check(state().map == initial.map and state().gold == initial.gold, "restored original field map and gold")
    samples.append({"label": "restored", "state": state(), "persistence": observation(host, "ReadPersistenceObservationJson"), "audio": observation(host, "ReadAudioObservationJson")})
    # A valid primary takes the same path, with no recovery or write.
    await key(KEY_F10)
    var clean := state()
    await choose_system_action("Load")
    if slots().get("state") == "confirm-load":
        await key(KEY_DOWN)
        await key(KEY_ENTER)
    if not await wait_slots("continue-slots"): finish(); return
    await choose("2")
    if not await replacement(clean.sessionId): finish(); return
    check(slot_bytes(2) == original, "valid primary read never rewrites save")
    await key(KEY_RIGHT)
    check(state().sessionId != before.sessionId, "new session accepts ordinary input after release")
    finish()

func load_history() -> bool:
    await choose_system_action("Load")
    if not await wait_slots("confirm-load"): return false
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    return await wait_slots("continue-slots")

func replacement(old_id: String) -> bool:
    for i in range(2400):
        if state().get("sessionId", old_id) != old_id and find("SaveSlotView") == null: return true
        await process_frame
        OS.delay_msec(1)
    sample("replacement-timeout")
    return require(false, "replacement completed")

func write_bytes(name_: String, bytes: PackedByteArray) -> void:
    var file := FileAccess.open(storage.path_join(name_), FileAccess.WRITE)
    file.store_buffer(bytes)
    file.close()

func gameplay() -> Dictionary:
    var persistence := observation(host, "ReadPersistenceObservationJson")
    return {"sessionId": persistence.sessionId, "revision": persistence.revision, "progress": persistence.progress}

# Windows blocks replacement while the disposable preview primary is open for reading.
func blocked_replace(slot: int) -> bool:
    var lock := FileAccess.open(storage.path_join("slot%d.json" % slot), FileAccess.READ)
    if not require(lock != null, "opened mock primary"): return false
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    var uncertain := await wait_slots("save-uncertain")
    lock.close()
    return uncertain

func uncertain_save(slot: int) -> bool:
    await choose_system_action("Save")
    if not await wait_slots("save-slots"): return false
    if slot == 8 and not await second_page("save-slots"): return false
    if not await choose(numbered(slot)) or not await wait_slots("confirm-save"): return false
    return await blocked_replace(slot)

func inspect_load() -> void:
    if not require(OS.get_name() == "Windows" and output.is_absolute_path(), "Windows preview and disposable report required"): return
    root.size = Vector2i(1600, 900)
    var demo := load("res://probes/previews/DesignPreview.tscn").instantiate() as Control
    root.add_child(demo)
    root.grab_focus()
    for i in range(1800):
        if observation(demo, "ReadPreviewObservationJson").campaignPreloadReady: break
        await process_frame
    var parent := ProjectSettings.globalize_path("user://design-preview")
    var mocks := DirAccess.get_directories_at(parent)
    if not require(parent.simplify_path().begins_with(output.get_base_dir().simplify_path() + "/")
            and mocks.size() == 1 and mocks[0].begins_with("mock-"), "one isolated mock profile"): return
    storage = parent.path_join(mocks[0]).path_join("sf2-opening")
    var expected := history()
    if case_name.begins_with("inspect-witch"):
        await inspect_witch(demo, expected)
    else:
        await inspect_field(demo, expected)
    check(history() == expected, "all mock primaries and backups match expected bytes")
    demo.queue_free()
    await frames(8)

func inspect_field(demo: Control, original: Dictionary) -> void:
    demo.call("SelectSceneById", "system")
    for i in range(600):
        await process_frame
        host = demo.get_node_or_null("ProductionViewport/GameRoot")
        if host != null and selected_menu() != "": break
    if not require(host != null and selected_menu() != "", "System menu ready"): return
    var before := gameplay()
    if not require(before.progress != null and state().map == "map-3", "settled field"): return
    await choose_system_action("Load")
    if not await wait_slots("confirm-load"): return
    var warning := slots()
    check(warning.selected == 0 and warning.choices[0] in ["Cancel", "取消"], "ordinary Load defaults to Cancel")
    await key(KEY_ENTER)
    check(gameplay() == before and selected_menu() == "Load", "ordinary Cancel preserves progress")

    if not await uncertain_save(8): return
    await key(KEY_ESCAPE)
    if not await uncertain_save(1): return
    await key(KEY_ENTER)
    if not await wait_slots("continue-slots") or not await second_page("continue-slots"): return
    if not await choose(numbered(8)) or not await wait_slots("save-uncertain"): return
    await key(KEY_ENTER)
    if not await wait_slots("continue-slots"): return
    check(numbered(8) in slots().choices[int(slots().selected)], "explicit inspection targets pending slot on page two")
    if not await choose(numbered(7)): return
    if not require(slots() == warning, "recoverable backup also requires discard consent"): return
    await key(KEY_ENTER)
    check(gameplay() == before and history() == original, "Cancel preserves live progress and both files")
    for cancel in [true, false]:
        if not await uncertain_save(1): return
        await key(KEY_ENTER)
        if not await wait_slots("continue-slots") or not await choose(numbered(2)): return
        sample("inspect-load")
        if not require(slots() == warning and gameplay() == before, "Inspect cannot silently replace Map3"): return
        if cancel:
            await key(KEY_ENTER)
            check(selected_menu() == "Save" and gameplay() == before and history() == original,
                "default Cancel returns to Save without discarding progress")
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    if not await replacement(before.sessionId): return
    check(state().map == "map-19" and history() == original, "explicit Load mounts slot 2 without writes")
    await inspect_busy()

func inspect_busy() -> void:
    for i in range(600):
        if state().get("canWaitAtInput", false) and gameplay().progress != null: break
        await process_frame
    await key(KEY_ESCAPE)
    sample("map19-save")
    if not require(selected_menu() != "" and not (find("SystemSave") as Button).disabled, "Map19 Save available"): return
    if not await uncertain_save(1): return
    await key(KEY_ESCAPE)
    await key(KEY_ESCAPE)
    await key(KEY_ENTER)
    for i in range(180):
        if state().get("canWaitForText", false): break
        await process_frame
    var menu := find("SystemMenuEntry") as Button
    sample("map19-talk")
    if not require(state().get("canWaitForText", false) and menu.is_visible_in_tree() and not menu.disabled, "busy Menu"): return
    menu.pressed.emit()
    await frames()
    if not require((find("SystemLoad") as Button).disabled, "ordinary Load unavailable"): return
    var before := gameplay()
    await choose_system_action("Quit")
    if not await wait_slots("save-uncertain"): return
    await key(KEY_ENTER)
    if not await wait_slots("continue-slots") or not await choose(numbered(2)): return
    sample("busy-inspect")
    if not require(slots().get("state") == "error" and gameplay() == before, "busy inspection refuses Load"): return
    await key(KEY_ESCAPE)
    await choose_system_action("Quit")
    check(slots().get("state") == "confirm-quit" and gameplay() == before and state().canWaitForText,
        "review releases Quit without advancing dialogue")
    await key(KEY_ESCAPE)
    await key(KEY_ESCAPE)

func inspect_witch(demo: Control, expected: Dictionary) -> void:
    demo.call("SelectSceneById", "witch")
    await frames(8)
    host = demo.get_node("ProductionViewport/GameRoot")
    if not await open_continue() or not await second_page("continue-slots"): return
    var blocked := 0 if case_name == "inspect-witch-success" else (2 if case_name == "inspect-witch-retry" else 1)
    for attempt in range(blocked):
        await key(KEY_ENTER)
        if not await wait_slots("recover-backup"): return
        var before := Performance.get_monitor(Performance.OBJECT_ORPHAN_NODE_COUNT)
        if not await blocked_replace(7): return
        var after := Performance.get_monitor(Performance.OBJECT_ORPHAN_NODE_COUNT)
        samples.append({"label": "blocked", "attempt": attempt + 1, "orphansBefore": before, "orphansAfter": after})
        check(after <= before, "blocked recovery leaves no additional orphan nodes")
        if not require(gameplay().sessionId == null and history() == expected, "failure preserves Witch and all files"): return
        await key(KEY_ENTER)
        if not await wait_slots("continue-slots"): return
        if not require(gameplay().sessionId == null and numbered(7) in slots().choices[int(slots().selected)],
                "Witch inspection returns to slot 7 without a live session"): return
    if case_name == "inspect-witch":
        await key(KEY_LEFT)
        if not await wait_slots("continue-slots") or not await choose(numbered(2)): return
    else:
        await key(KEY_ENTER)
        if not await wait_slots("recover-backup"): return
        if not require(slots().selected == 0, "recovery defaults to Cancel"): return
        await key(KEY_DOWN)
        await key(KEY_ENTER)
        expected["slot7.json"] = expected["slot7.bak"]
    for i in range(600):
        if find("ExplorationSessionView") != null or slots().get("state") == "confirm-load": break
        if observation(find("SessionEntryView"), "ReadEntryObservationJson").get("stage") == "continue-dialogue":
            await key(KEY_ENTER)
        await process_frame
    var target := "map-19" if case_name == "inspect-witch" else "map-26"
    check(state().get("map") == target and gameplay().sessionId != null, "Witch loads " + target + " without a discard prompt")

# Windows, isolated numbered records at player Movement. No elapsed-time assumption.
func progress_prompts(dirty: bool) -> bool:
    var before := gameplay()
    await choose_system_action("Quit")
    var quit_panel := slots()
    var message := "Quit? There may be unsaved changes. No automatic save is made." if dirty else "Quit to desktop? Your last save is safe."
    if not require(quit_panel.get("state") == "confirm-quit" and quit_panel.selected == 0 and quit_panel.message == message,
            "Quit reflects saved progress and defaults to Cancel"): return false
    await key(KEY_ENTER)
    await choose_system_action("Load")
    if not await wait_slots("confirm-load" if dirty else "continue-slots"): return false
    samples.append({"label": "progress", "revision": before.revision, "steps": before.progress.Story.FairyWoodsSteps,
        "quit": quit_panel.message, "load": slots().state})
    if dirty and not require(slots().selected == 0, "Load defaults to Cancel"): return false
    await key(KEY_ENTER if dirty else KEY_ESCAPE)
    return require(selected_menu() == "Load" and gameplay() == before, "paused prompts and Cancel preserve the full turn")

func battle_menu() -> bool:
    var button := find("SystemMenuEntry") as Button
    if not require(button != null and button.is_visible_in_tree() and not button.disabled, "battle Menu available"): return false
    button.pressed.emit()
    await frames()
    return require(selected_menu() != "" and not (find("SystemLoad") as Button).disabled, "settled turn admits replacement")

func check_trial_tick(baseline: Dictionary) -> bool:
    await frames(8)
    if not await battle_menu(): return false
    var now := gameplay()
    var expected: Dictionary = baseline.progress.duplicate(true)
    if not require(now.progress != null and now.progress.Story.FairyWoodsSteps != null, "timed save offer"): return false
    var steps: Variant = now.progress.Story.FairyWoodsSteps
    if not require(now.sessionId == baseline.sessionId and now.revision == baseline.revision and steps > expected.Story.FairyWoodsSteps,
            "same session and revision, clock advanced"): return false
    if expected.Story.FairyWoodsSteps == 0 and not require(steps < 60, "still within the first displayed second"): return false
    expected.Story.FairyWoodsSteps = steps
    if not require(now.progress == expected, "steps alone changed"): return false
    return await progress_prompts(true)

func inspect_trial() -> bool:
    var now := gameplay()
    var initial := history()
    if not await uncertain_save(1): return false
    await key(KEY_ENTER)
    if not await wait_slots("continue-slots") or not await choose(numbered(2)): return false
    if not require(slots().get("state") == "confirm-load" and slots().selected == 0 and gameplay() == now,
            "Inspect guards a different slot after an uncertain write"): return false
    await key(KEY_ENTER)
    return require(gameplay() == now and history() == initial, "Inspect Cancel leaves session and records intact")

func publish_trial() -> bool:
    var now := gameplay()
    await choose_system_action("Save")
    if not await wait_slots("save-slots") or not await choose(numbered(1)): return false
    if not await wait_slots("confirm-save"): return false
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    if not await wait_slots("saved"): return false
    if not require(gameplay() == now, "publication preserves turn and steps"): return false
    # Reopen the menu in the same frame, before another pacing step.
    (find("SlotChoice0") as Button).pressed.emit()
    if not await battle_menu() or not require(gameplay() == now, "reopened before any step"): return false
    return await progress_prompts(false)

func trial_progress() -> void:
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    storage = OS.get_environment("SF2_SAVE_ROOT").replace("\\", "/").path_join(space).path_join("sf2-opening")
    output = output.replace("\\", "/")
    if not require(OS.get_name() == "Windows" and output.is_absolute_path() and space.begins_with("issue3135-")
            and space.get_file() == space and storage.is_absolute_path() and not storage.contains("..")
            and storage.simplify_path().begins_with(output.get_base_dir().simplify_path() + "/"),
            "isolated trial profile under the report directory"): return
    root.size = Vector2i(1600, 900)
    node_added.connect(observe_node)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    root.grab_focus()
    await frames(6)
    await key(KEY_E)
    if not await open_continue() or not await choose(numbered(1)): return
    for i in range(1200):
        if restored.get("sessionId") != null: break
        if observation(find("SessionEntryView"), "ReadEntryObservationJson").get("stage") == "continue-dialogue":
            await key(KEY_ENTER)
        await process_frame
    if not require(restored.get("progress") != null and restored.progress.Battle.Encounter == "battle-44"
            and restored.progress.Story.FairyWoodsSteps == 0, "timed zero restored"): return
    if not await check_trial_tick(restored) or not await inspect_trial(): return
    if not await publish_trial(): return
    var first := gameplay()
    await key(KEY_ESCAPE)
    if not await check_trial_tick(first) or not await publish_trial(): return
    var second := gameplay()
    await choose_system_action("Load")
    if not await wait_slots("continue-slots") or not await choose(numbered(1)): return
    if not await replacement(second.sessionId): return
    if not require(restored.progress == second.progress, "Load restores re-saved progress exactly"): return
    if not await battle_menu() or not await progress_prompts(false): return
    await key(KEY_ESCAPE)
    if not await check_trial_tick(restored): return
    for slot in [2, 3]:
        var old := gameplay()
        if slot == 2:
            if not await load_history(): return
        else:
            await choose_system_action("Load")
            if not await wait_slots("continue-slots"): return
        if not await choose(numbered(slot)) or not await replacement(old.sessionId): return
        await frames(8)
        if not await battle_menu(): return
        var untimed := gameplay()
        if not require(untimed.progress.Story.FairyWoodsSteps == null and (untimed.progress.Battle.Encounter == "battle-44") == (slot == 2),
                "legacy and ordinary battles remain untimed"): return
        if not await progress_prompts(false): return
    await key(KEY_ESCAPE)
    var before := gameplay()
    await key(KEY_ENTER)
    if not require(state().get("stage") == "ActionChoice", "ordinary battle action selection"): return
    (find("SystemMenuEntry") as Button).pressed.emit()
    await frames()
    if not require((find("SystemLoad") as Button).disabled, "action selection still refuses Load"): return
    await key(KEY_ESCAPE)
    await key(KEY_ESCAPE)
    if not await battle_menu(): return
    if not require(gameplay().revision > before.revision, "ordinary action advances the decision revision"): return
    await progress_prompts(true)

func battle_load() -> void:
    var story_checked := false
    for i in range(2400):
        if state().get("stage") == "Movement" and state().get("movement") == null: break
        if state().get("wait") in ["DialogueWait", "FieldTextWait", "W1TextWait"]:
            if not story_checked:
                await key(KEY_F10)
                check((find("SystemLoad") as Button).disabled, "story dialogue refuses Load")
                check(not (find("SystemMenuNotice") as Label).text.is_empty(), "busy Load explains refusal")
                sample("story-load-refused")
                await key(KEY_ESCAPE)
                story_checked = true
            await key(KEY_ENTER)
        await process_frame
        OS.delay_msec(1)
    if not require(state().get("stage") == "Movement", "ordinary connected battle reaches player control"): return
    await key(KEY_ENTER)
    await key(KEY_F10)
    check(state().stage == "ActionChoice" and (find("SystemLoad") as Button).disabled, "battle action selection refuses Load")
    sample("battle-busy")
    await key(KEY_ESCAPE)
    await key(KEY_ESCAPE)
    if not require(state().get("stage") == "Movement", "cancel selection returns to player Movement"): return
    await key(KEY_F10)
    check(not (find("SystemLoad") as Button).disabled, "settled battle offers Load")
    await choose_system_action("Save")
    if not await wait_slots("save-slots"): return
    await choose("2")
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    if not await wait_slots("saved"): return
    await key(KEY_ENTER)
    var saved := gameplay()
    var old_view := find("BattleSessionView")
    var bytes := slot_bytes(2)
    await key(KEY_F10)
    await choose_system_action("Load")
    if not await wait_slots("continue-slots"): return
    await key(KEY_ESCAPE)
    check(selected_menu() == "Load" and gameplay() == saved, "battle history Cancel preserves player turn")
    await choose_system_action("Load")
    if not await wait_slots("continue-slots"): return
    await key(KEY_DOWN)
    await edge(KEY_ENTER, true)
    if not await replacement(saved.sessionId): return
    check(not is_instance_valid(old_view), "old battle view released after prepared replacement")
    check(gameplay().progress == saved.progress, "exact battle save payload restored before input")
    var held := gameplay()
    await frames(20)
    check(gameplay() == held and state().stage == "Movement", "held Confirm does not choose new battle action")
    check(find("SessionEntryView") == null and slot_bytes(2) == bytes, "battle load bypasses Witch without writing")
    sample("battle-loaded")
    await edge(KEY_ENTER, false)
    await key(KEY_ENTER)
    check(state().stage == "ActionChoice", "fresh Confirm works after held-key release")
