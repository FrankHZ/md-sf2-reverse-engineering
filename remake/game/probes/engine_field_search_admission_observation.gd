extends "res://probes/host_ui_observation.gd"

# Controlled retry entry, ordinary map movement, menu Search, Save and a cold Continue.
var outcomes: Array = []
var outcome_sequences: Dictionary = {}

func _initialize() -> void:
    create_timer(120).timeout.connect(func(): check(false, "Search observation deadline"); finish())
    call_deferred("run")

func state() -> Dictionary:
    var field := find("ExplorationSessionView")
    return {} if field == null else field.call("ReadCaptureState", false, false)

func entry() -> Dictionary:
    return observation(find("SessionEntryView"), "ReadEntryObservationJson")

func opening() -> Dictionary:
    return observation(host, "ReadOpeningObservationJson")

func settled(s: Dictionary, map: String) -> bool:
    return s.get("map") == map and s.get("settledFieldEntry", false) and s.get("canWaitAtInput", false) and not s.get("battleMounted", true)

func position(s: Dictionary) -> Array:
    for actor in s.get("entities", []):
        if actor.id == "entity-0":
            return [actor.x, actor.y, actor.facing]
    return []

func require(ok: bool, label: String) -> bool:
    check(ok, label)
    return ok

func reached(ready: Callable, label: String, advance_text := false) -> bool:
    var deadline := Time.get_ticks_msec() + 20000
    while Time.get_ticks_msec() < deadline:
        if ready.call(): return require(true, label)
        var s := state()
        if s.get("failure") != null:
            return require(false, label + ": " + str(s.failure) + " / " + str(s.failureField))
        if advance_text and (s.get("canWaitForText", false) or s.get("wait") in ["FieldTextWait", "W1TextWait", "DialogueWait"]):
            await key(KEY_ENTER)
        else:
            await process_frame
    samples.append({"label": label, "entry": entry().get("stage"), "opening": opening().get("result"),
        "map": state().get("map"), "wait": state().get("wait"), "position": position(state()), "outcomes": outcomes})
    return require(false, label)

func observe_outcomes(node: Node) -> void:
    if not node.has_signal("SessionResultObserved"): return
    node.connect("SessionResultObserved", func(raw: String):
        for event in JSON.parse_string(raw).get("observations", []):
            if event.Kind in ["debug-battle-victory", "outcome-program-started", "battle-completed-set", "battle-returned"] and not outcome_sequences.has(event.Sequence):
                outcome_sequences[event.Sequence] = true
                outcomes.append(event.Kind))

func search(map: String, label: String) -> bool:
    var before := state()
    if not require(settled(before, map), label + ": ordinary control"): return false
    await key(KEY_X)
    if not await reached(func(): return state().get("fieldMenu", {}).get("visible", false), label + ": ordinary field menu"): return false
    for _step in range(state().fieldMenu.menu.commands.size()):
        if state().fieldMenu.index == 3: break
        await key(KEY_UP)
    var menu: Dictionary = state().fieldMenu
    var command: Dictionary = menu.menu.commands[3]
    if not require(menu.index == 3 and command.id == "Search" and command.enabled, label + ": Search enabled and selected"): return false
    await key(KEY_ENTER)
    if not await reached(func(): return state().get("wait") == "FieldSearchWait" and state().get("dialoguePanel", {}).get("visible", false),
        label + ": Search displays a result"): return false
    var found := state()
    var result: Dictionary = found.search
    if not require(result.Texts == [423, 412] and result.Receipt == null and result.ItemWord == null and result.Gold == null,
        label + ": 423/412 and no reward"): return false
    if not require(found.displayLocale == "zh-CN" and found.displayFallback == null and not str(found.dialogue).is_empty()
        and not found.canWaitAtInput and not found.fieldMenu.visible, label + ": localized dialogue owns input"): return false
    await key(KEY_LEFT)
    if not require(position(state()) == position(before) and state().get("wait") == "FieldSearchWait", label + ": held by dialogue"): return false
    for _step in range(5):
        if settled(state(), map): break
        await key(KEY_ENTER)
    if not await reached(func(): return settled(state(), map), label + ": Search closes to ordinary control"): return false
    var after := state()
    samples.append({"label": label, "map": map, "position": position(after), "textIds": result.Texts,
        "locale": found.displayLocale, "gold": after.gold, "flags": after.flags})
    return require(after.flags == before.flags and after.gold == before.gold and after.party == before.party
        and after.itemCustody == before.itemCustody and position(after) == position(before), label + ": no resource or flag change")

func slot_file() -> String:
    return OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-opening/slot1.json")

func decoded_record() -> Dictionary:
    var raw := FileAccess.get_file_as_string(slot_file())
    if raw.is_empty(): return {}
    return JSON.parse_string(Marshalls.base64_to_utf8(JSON.parse_string(raw).payload))

func save_field() -> bool:
    await key(KEY_ESCAPE)
    await choose_system_action("Save")
    if not await wait_slots("save-slots"): return false
    await key(KEY_ENTER)
    if not await wait_slots("confirm-save"): return false
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    if not await wait_slots("saved"): return false
    var record := decoded_record()
    if not require(record.get("formatVersion") == 8, "ordinary Save writes current v8"): return false
    await key(KEY_ENTER)
    return await reached(func(): return find("SaveSlotView") == null and settled(state(), "map-27"), "ordinary Save returns to Map27")

func continue_field() -> bool:
    await key(KEY_ENTER)
    await key(KEY_E)
    if not await reached(func(): return entry().get("selectedAction") == "Continue", "Witch Continue selected"): return false
    for id in [225, 226, 224]:
        await key(KEY_ENTER)
        if id == 226:
            if not await wait_slots("continue-slots"): return false
            await key(KEY_ENTER)
        if not await reached(func(): return entry().get("continueText") == id, "Witch Continue text %s" % id): return false
    await key(KEY_ENTER)
    return await reached(func(): return settled(state(), "map-27"), "cold Continue restores settled Map27")

func flags_after_win() -> bool:
    var s := state()
    return settled(s, "map-27") and 473 in s.flags and 523 in s.flags and 781 in s.flags and not 423 in s.flags

func fresh() -> bool:
    var start_path := OS.get_environment("SF2_HOST_UI_START")
    if not require(FileAccess.file_exists(start_path), "preflight start is available"): return false
    var started: Variant = host.call("StartPreVoyageLocalizationObservation", start_path)
    if not require(started == "started", "production host admits the controlled retry: " + str(started)): return false
    if not await reached(func(): return settled(state(), "map-26"), "settled Floor World retry", true): return false
    # Face away from the warp, on a square with ordinary empty feedback.
    await key(KEY_DOWN)
    if not await reached(func(): return settled(state(), "map-26") and position(state()) == [59 * 384, 5 * 384, 3],
        "Floor World ordinary control south of the cave"): return false
    if not await search("map-26", "existing Floor World Search"): return false
    await key(KEY_UP)
    if not await reached(func(): return settled(state(), "map-26") and position(state()) == [59 * 384, 4 * 384, 1],
        "ordinary approach to the cave"): return false
    await key(KEY_UP)
    if not await reached(flags_after_win, "GameSession victory return selects F523", true): return false
    if not require(outcomes.count("debug-battle-victory") == 1 and "battle-completed-set" in outcomes and "battle-returned" in outcomes,
        "one supplied victory through the ordinary return consumer"): return false
    samples.append({"label": "return", "outcomes": outcomes, "position": position(state())})
    if not await search("map-27", "post-Battle23 menu Search"): return false
    if not await search("map-27", "post-Battle23 repeat"): return false
    return await save_field()

func cold() -> bool:
    var before := FileAccess.get_file_as_string(slot_file())
    var record := decoded_record()
    if not require(record.get("formatVersion") == 8, "cold process reads the disposable v8 record"): return false
    if not await continue_field(): return false
    var restored := state()
    # JSON numbers are floats in Godot. Compare the saved flag IDs as integers.
    var saved_flags: Array = record.data.registers.flags.map(func(value): return int(value))
    if not require(flags_after_win(), "Continue restores the victory setup"): return false
    if not require(restored.flags == saved_flags, "Continue preserves every flag"): return false
    if not require(restored.gold == record.data.party.gold, "Continue preserves gold"): return false
    if not await search("map-27", "cold Continue Search"): return false
    return require(FileAccess.get_file_as_string(slot_file()) == before, "Search leaves the v8 slot bytes intact")

func run() -> void:
    if output.is_empty() or not OS.get_environment("SF2_SAVE_NAMESPACE").begins_with("issue2511-") or case_name not in ["fresh", "cold"]:
        push_error("Select issue2511 disposable state, explicit output and fresh or cold mode"); quit(2); return
    root.size = Vector2i(1920, 1080)
    node_added.connect(observe_outcomes)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    if not await reached(func(): return opening().get("active", false) or entry().get("stage") == "title", "opening or title displayed"): finish(); return
    if opening().get("active", false):
        await frames(6)
        await key(KEY_E)
    if not await reached(func(): return entry().get("stage") == "title" and not opening().get("active", true),
        "ordinary title after opening release"): finish(); return
    if not require(opening().get("error") == null, "opening has no failure"): finish(); return
    var passed := await fresh() if case_name == "fresh" else await cold()
    if not passed:
        check(false, "required observation incomplete")
        finish()
        return
    await key(KEY_ESCAPE)
    await choose_system_action("Quit")
    if not await wait_slots("confirm-quit"): finish(); return
    await key(KEY_DOWN)
    var report := FileAccess.open(output, FileAccess.WRITE)
    report.store_string(JSON.stringify({"passed": failures.is_empty(), "checks": checks, "case": case_name, "samples": samples}, "\t"))
    report.close()
    await key(KEY_ENTER)
