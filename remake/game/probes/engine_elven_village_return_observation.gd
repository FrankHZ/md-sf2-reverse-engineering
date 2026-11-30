extends "res://probes/engine_pre_voyage_guidance_observation.gd"

# An empty host admits the controlled predecessor. Everything after that uses ordinary input.
var observed_texts: Array = []
var attached_record: Dictionary = {}

func _initialize() -> void:
    create_timer(180).timeout.connect(func(): check(false, "village observation deadline"); finish())
    call_deferred("run")

func focus_native() -> void:
    pass

func settled(s: Dictionary) -> bool:
    return s.get("canWaitAtInput", false) and not player(s).get("moving", true)

func settle(label: String) -> Dictionary:
    var end := Time.get_ticks_msec() + 15000
    while Time.get_ticks_msec() < end:
        var s := state()
        if s.get("failure") != null:
            issue = label
            check(false, label + ": " + str(s.failure) + " / " + str(s.failureField))
            return s
        if settled(s) or s.get("canWaitForChoice", false):
            return s
        var text: Variant = s.get("textId")
        if text != null and not int(text) in observed_texts:
            observed_texts.append(int(text))
            samples.append({"label":label, "text":text, "locale":s.displayLocale, "fallback":s.displayFallback})
            if int(text) in [1701, 1702, 1703, 1704, 60000, 60001, 60002]:
                check(s.displayLocale == "zh-CN" and s.displayFallback == null, "translated text %s" % text)
        if s.get("canWaitForText", false) or s.get("wait") in ["FieldTextWait", "W1TextWait", "DialogueWait", "FieldSearchWait"]:
            await key(KEY_ENTER)
        else:
            await frames(2)
    issue = label
    check(false, label + " did not settle")
    snap(label)
    return state()

func at(map: String, x: int, y: int) -> bool:
    var s := state()
    var p := player(s)
    return s.get("map") == map and p.get("x") == x * 384 and p.get("y") == y * 384

func residents(later: bool) -> void:
    var actual: Array = []
    for actor in state().get("entities", []):
        if actor.Visible and int(str(actor.id).trim_prefix("entity-")) in range(128, 134):
            actual.append(int(actor.sprite))
    actual.sort()
    check(actual == ([192, 194, 198, 202] if later else [192, 194, 198, 202, 224, 226]),
        "village resident sprites: " + str(actual))
    if later:
        check(state().entities.any(func(e): return e.Visible and e.sprite == 219 and e.follower != null),
            "F69 Fairy is a follower")

func observed(ready: Callable, label: String) -> bool:
    var end := Time.get_ticks_msec() + 20000
    while Time.get_ticks_msec() < end:
        if ready.call(): return true
        await frames()
    check(false, label)
    return false

func entry_state() -> Dictionary:
    return observation(find("SessionEntryView"), "ReadEntryObservationJson")

func decoded(record: String) -> Dictionary:
    return JSON.parse_string(Marshalls.base64_to_utf8(JSON.parse_string(record).payload))

func church_offer() -> bool:
    await key(KEY_ENTER)
    for _step in range(1000):
        var s := state()
        if s.get("church", {}).get("visible", false): break
        if s.get("canWaitForText", false) or s.get("wait") in ["FieldTextWait", "W1TextWait", "DialogueWait"]:
            await key(KEY_ENTER)
        else:
            await frames(2)
    if not state().get("church", {}).get("visible", false):
        check(false, "priest services")
        return false
    for i in range(4):
        if state().church.index == 3: break
        await key(KEY_DOWN)
    if state().church.index != 3:
        check(false, "church Save is selected")
        return false
    await key(KEY_ENTER)
    return await wait_slots("save-slots")

func record_visit() -> void:
    var refuge: Variant = state().egressMap
    if not await church_offer(): return
    await key(KEY_ENTER)
    if not await wait_slots("confirm-save"): return
    await key(KEY_ENTER)
    if not await wait_slots("save-slots"): return
    await key(KEY_ESCAPE); await settle("church cancel")
    check(state().egressMap == refuge and not 399 in state().flags and not FileAccess.file_exists(slot_path),
        "Cancel preserves refuge and leaves the slot empty")
    if not await church_offer(): return
    await key(KEY_ENTER)
    if not await wait_slots("confirm-save"): return
    await key(KEY_DOWN); await key(KEY_ENTER)
    if not await wait_slots("saved"): return
    var saved := decoded(FileAccess.get_file_as_string(slot_path))
    check(saved.formatVersion == 6 and saved.data.registers.egressMap == "map-23" and
        399.0 in saved.data.registers.flags, "church publishes a v6 record and updates the refuge")
    samples.append({"label":"church recorded", "format":saved.formatVersion, "body":saved.data.visit.body,
        "population":saved.data.visit.population, "actors":saved.data.visit.actors.size(), "gold":saved.data.party.gold})
    await key(KEY_ENTER); await settle("church Save return")
    check(state().egressMap == "map-23" and 399 in state().flags and at("map-23", 61, 4),
        "confirmed church record returns to the same priest")

func watch_attach(node: Node) -> void:
    if not node.has_signal("SessionResultObserved"): return
    node.connect("SessionResultObserved", func(json: String):
        var result: Dictionary = JSON.parse_string(json)
        if result.boundary != "attach": return
        var reader = load("res://probes/OpeningStartupControl.cs").new()
        root.add_child(reader)
        attached_record = decoded(reader.call("CaptureSettledField", host))
        reader.queue_free())

func cold_visit() -> void:
    var before := FileAccess.get_file_as_string(slot_path)
    if before.is_empty(): check(false, "published village slot"); return
    var saved := decoded(before)
    await key(KEY_ENTER); await key(KEY_E)
    if not await observed(func(): return entry_state().get("selectedAction") == "Continue", "Witch Continue"): return
    for id in [225, 226, 224]:
        await key(KEY_ENTER)
        if id == 226:
            if not await wait_slots("continue-slots"): return
            await key(KEY_ENTER)
        if not await observed(func(): return entry_state().get("continueText") == id, "Witch text %s" % id): return
    await key(KEY_ENTER)
    if not await observed(func(): return settled(state()), "Continue mounts the saved village"): return
    check(at("map-23", 61, 4) and int(player(state()).facing) == 1, "Continue restores priest landing")
    residents(true)
    check(not attached_record.is_empty(), "capture at Continue attachment")
    if not attached_record.is_empty():
        var actual: Dictionary = attached_record.data
        for field in ["body", "population", "actors", "layout"]:
            check(actual.visit[field] == saved.data.visit[field], "Continue preserves visit " + field)
        for field in ["allies", "activeAllies", "gold", "onceFlags", "deals", "depot"]:
            check(actual.party[field] == saved.data.party[field], "Continue preserves party " + field)
        check(actual.registers.flags == saved.data.registers.flags and actual.registers.egressMap == "map-23",
            "Continue preserves flags and refuge")
    await walk(Vector2i(57, 3), "stair down", "map-23")
    check(at("map-23", 21, 8), "downstairs retains the later village")
    residents(true)
    # The source entrance has two adjacent marked tiles. Only x31 has a warp row.
    await walk(Vector2i(30, 24), "Fairy Woods approach")
    if not at("map-23", 30, 24): check(false, "Fairy Woods approach"); return
    await key(KEY_RIGHT); await settle("Fairy Woods invitation")
    check(state().get("map") == "map-24" and state().get("canWaitForChoice", false), "Map24 presents the invitation")
    if state().get("map") != "map-24": return
    await key(KEY_RIGHT); await key(KEY_ENTER); await settle("decline invitation")
    check(at("map-23", 30, 24) and not 444 in state().flags and not 544 in state().flags,
        "decline returns to the village with no battle flags")
    residents(true)
    await leave_village()
    check(FileAccess.get_file_as_string(slot_path) == before, "Continue route leaves the slot intact")

func leave_village() -> void:
    await walk(Vector2i(22, 29), "south exit approach")
    if not at("map-23", 22, 29): check(false, "south exit approach"); return
    await key(KEY_DOWN); await settle("south exit")
    check(at("map-68", 48, 31), "south exit lands on Map68")
    await key(KEY_DOWN); await settle("overworld next step")
    check(at("map-68", 48, 32), "next ordinary overworld step")

func fresh_visit(later: bool) -> void:
    var started: String = host.call("StartPreVoyageLocalizationObservation", OS.get_environment("SF2_HOST_UI_START"))
    check(started == "started", "controlled predecessor admitted: " + started)
    if started != "started": return
    await settle("Map68 predecessor")
    check(at("map-68", 49, 30) and (762 in state().flags) == later, "expected controlled Map68 predecessor")
    await key(KEY_LEFT); await settle("ordinary village entry")
    check(at("map-23", 22, 29), "ordinary left step enters Map23")
    if not at("map-23", 22, 29): return
    residents(later)
    if not later: await leave_village(); return
    await walk(Vector2i(18, 12), "old man approach")
    if not issue.is_empty(): return
    await key(KEY_UP); await settle("face old man")
    if not at("map-23", 18, 12):
        check(false, "old man talk square"); return
    await key(KEY_ENTER); await settle("old man dialogue")
    check(1703 in observed_texts and 1704 in observed_texts, "later old man reads both lines")
    if not issue.is_empty(): return
    await walk(Vector2i(21, 8), "stair up", "map-23")
    check(at("map-23", 57, 3), "upstairs landing")
    if not at("map-23", 57, 3): return
    await walk(Vector2i(61, 5), "priest approach")
    await key(KEY_UP); await settle("face priest")
    if at("map-23", 61, 4): await record_visit()
    else: check(false, "priest save square")

func run() -> void:
    if output.is_empty() or not OS.get_environment("SF2_SAVE_NAMESPACE").begins_with("issue2514-"):
        push_error("Select an issue2514 disposable save namespace and explicit output"); quit(2); return
    slot_path = OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-opening/slot1.json")
    if case_name == "cold": node_added.connect(watch_attach)
    root.size = Vector2i(1920, 1080)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host); await frames(10)
    if observation(host, "ReadOpeningObservationJson").get("active", false): await key(KEY_E)
    if not await observed(func(): return entry_state().get("stage") == "title", "ordinary title"): finish(); return
    if case_name == "cold": await cold_visit()
    elif case_name in ["later", "default"]: await fresh_visit(case_name == "later")
    else: check(false, "expected later, default or cold")
    if not issue.is_empty(): check(false, issue)
    if not failures.is_empty(): finish(); return
    await key(KEY_F10); await choose_system_action("Quit")
    if not await wait_slots("confirm-quit"): finish(); return
    await key(KEY_DOWN)
    var file := FileAccess.open(output, FileAccess.WRITE)
    file.store_string(JSON.stringify({"passed":true, "checks":checks, "case":case_name, "samples":samples}, "\t"))
    file.close()
    await key(KEY_ENTER)
