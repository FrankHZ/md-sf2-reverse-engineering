extends "res://probes/engine_objective_guidance_observation.gd"

# Bounded production-input witnesses against the selected Battle29 campaign.
const Navigation = preload("res://probes/settings_navigation.gd")

func _initialize() -> void:
    create_timer(145).timeout.connect(func():
        check(false, "Northern guidance observation deadline")
        finish())
    call_deferred("run")

func field() -> Control:
    return find("ExplorationSessionView") as Control

func state() -> Dictionary:
    return {} if field() == null else field().call("ReadCaptureState", false, false)

func selected_menu() -> String:
    var menu := find("SystemMenuView")
    if menu == null: return ""
    for id in ["Save", "Load", "Settings", "NewGame", "Quit"]:
        var button := menu.find_child("System" + id, true, false) as Button
        if button != null and button.is_visible_in_tree() and button.theme_type_variation == "EntrySelectedButton":
            return id
    return ""

func settled() -> bool:
    return ready_field() and state().get("canWaitAtInput", false) and not player(state()).get("moving", true)

func projected(goal: String, detail: Variant, locale: String, label: String) -> bool:
    if not await post_until(func(): return settled() and expected_aid(goal, detail), label): return false
    var aid := guidance()
    # The "Destination" label has namesakes in other host views.
    var panel := field().find_child("FieldGuidance", true, false).get_node_or_null("ObjectivePanel") as Panel
    var reading := panel.get_node_or_null("Destination") as Label if panel != null else null
    var local: Dictionary = input_host().localization
    var rows: Dictionary = local.rows
    var expected_locale: bool = local.language == locale
    var keys := [aid.objectiveKey]
    if aid.get("routeKey") != null:
        keys.append(aid.routeKey)
    for id in keys:
        var row: Dictionary = rows.get(id, {})
        expected_locale = expected_locale and row.get("EffectiveLocale") == locale and row.get("Reason") == null
    post_sample(label)
    samples[-1].locale = local.language
    samples[-1].readback = reading.text if reading != null else null
    return post_ok(healthy_field() and expected_locale and reading != null and reading.is_visible_in_tree()
        and reading.text == aid.text and panel.get_instance_id() == int(aid.panelId),
        label + ": mounted objective panel uses the applied language without fallback")

func step_to(action: String, map: String, position: Vector2i) -> bool:
    await tap(action)
    return await post_until(func(): return settled() and state().get("map") == map and tile() == position,
        "%s -> %s %s" % [action, map, position])

func tristan() -> bool:
    if not await projected("go-tristan", null, "en", "bridge east bank"): return false
    if not await step_to("up", "map-15", Vector2i(31, 30)): return false
    if not await projected("explore-tristan", null, "en", "Tristan from the real entrance"): return false
    if not await post_menu("Settings"): return false
    if not await post_until(func(): return find("SettingsView") != null, "field settings owns input"): return false
    var view := find("SettingsView") as Control
    if not post_ok(view.is_visible_in_tree() and not guidance().get("visible", true), "Settings covers the field aid"): return false
    if not post_ok(await Navigation.setting(view, "language"), "language row reachable"): return false
    await tap("right")
    if not post_ok(await Navigation.setting(view, "apply"), "Apply row reachable"): return false
    await tap("confirm")
    if not await post_until(func(): return applied().Language == "zh-CN", "Chinese applied"): return false
    if find("SettingsView") != null: await tap("cancel")
    if find("SystemMenuView") != null: await tap("cancel")
    return await projected("explore-tristan", null, "zh-CN", "Tristan after applying Chinese")

func caves() -> bool:
    if not await projected("explore-tristan", null, "zh-CN", "west cave compartment"): return false
    for i in range(3):
        if not await step_to("up", "map-35", Vector2i(4, 13 - i)): return false
    if not await step_to("left", "map-35", Vector2i(3, 11)): return false
    if not await step_to("left", "map-35", Vector2i(2, 24)): return false
    return await projected("explore-tristan", null, "zh-CN", "same-map stairs reach the main passage")

func save_ready() -> bool:
    var persistence := observation(host, "ReadPersistenceObservationJson")
    return settled() and persistence.get("availability", {}).get("Allowed", false)

func door() -> bool:
    if not await projected("reach-shrine-gate", null, "zh-CN", "shrine before door disclosure"): return false
    for i in range(5):
        if not await step_to("up", "map-0", Vector2i(14, 29 - i)): return false
    if not await step_to("left", "map-0", Vector2i(13, 25)): return false
    for i in range(13):
        if not await step_to("up", "map-0", Vector2i(13, 24 - i)): return false
    await tap("right")
    var texts: Array[int] = []
    for _beat in range(64):
        if not await post_until(func(): return settled() or state().get("canWaitForText", false),
                "door scene reaches next reading or walking boundary"): return false
        if settled(): break
        var id: int = int(state().get("textId", -1))
        if id not in texts:
            texts.append(id)
            if id == 2731: post_sample("real door dialogue hides guidance")
        if not post_ok(not guidance().get("visible", true), "door dialogue owns input"): return false
        await tap("confirm")
    if not post_ok(texts.has(2731) and texts.has(2759) and 801 in numbers(state().flags)
        and 840 in numbers(state().flags), "door disclosure and passable copy committed"): return false
    return await projected("reached-shrine-gate", "shrine-boundary-revisit", "zh-CN", "shrine after door disclosure")

func save_from_shrine() -> bool:
    if not await projected("reached-shrine-gate", "shrine-boundary-revisit", "zh-CN", "shrine after the door on a return visit"): return false
    if not await step_to("down", "map-35", Vector2i(15, 23)): return false
    if not await projected("reached-shrine-gate", "shrine-boundary-revisit", "zh-CN", "real south exit returns to the caves"): return false
    if not await post_until(save_ready, "current field is eligible for production Save"): return false
    if not post_ok(post_slot_files().is_empty(), "start with a fresh numbered save directory"): return false
    if not await post_menu("Save"):
        var menu := find("SystemMenuView")
        var reason := menu.find_child("SystemMenuNotice", true, false) as Label if menu != null else null
        samples.append({"label":"save unavailable", "reason":reason.text if reason != null else null,
            "availability":observation(host, "ReadPersistenceObservationJson").get("availability")})
        return false
    if not await slot_stage("save-slots"): return false
    if not post_ok(int(slots().selected) == 0 and slots().choices.size() > 0, "Create selected"): return false
    await tap("confirm")
    if not await slot_stage("confirm-save"): return false
    await tap("down")
    if not post_ok(int(slots().selected) == 1, "Save and return selected"): return false
    await tap("confirm")
    if not await slot_stage("saved"): return false
    var record := post_payload()
    if not post_ok(int(record.get("formatVersion", -1)) == 6 and int(record.get("sequence", -1)) == 1,
        "production Save published a current numbered record"): return false
    await tap("confirm")
    return await projected("reached-shrine-gate", "shrine-boundary-revisit", "zh-CN", "field restored after Save")

func cold_continue() -> bool:
    var record := post_payload()
    if not post_ok(int(record.get("formatVersion", -1)) == 6 and int(record.get("sequence", -1)) == 1,
        "cold process receives the previous product publication"): return false
    var saved := FileAccess.get_file_as_string(slot_path)
    await tap("confirm")
    if not await post_until(func(): return post_entry().get("stage") == "dialogue", "Witch greeting mounted"): return false
    await tap("equipment")
    if not await post_until(func(): return post_entry().get("selectedAction") == "Continue", "Witch Continue selected"): return false
    await tap("confirm")
    if not await witch_text(225): return false
    await tap("confirm")
    if not await slot_stage("continue-slots"): return false
    var prefix := ("槽位 %d · " if applied().Language == "zh-CN" else "Slot %d · ") % int(record.slot)
    var choices: Array = slots().choices
    var target := choices.find_custom(func(value): return str(value).begins_with(prefix))
    if not post_ok(target >= 0, "Continue page contains the published numbered slot"): return false
    for _index in range(int(slots().selected), target): await tap("down")
    for _index in range(target, int(slots().selected)): await tap("up")
    if not post_ok(int(slots().selected) == target, "published row selected past any empty slots"): return false
    post_sample("continue selected the published slot")
    await tap("confirm")
    if not await witch_text(226): return false
    await tap("confirm")
    if not await witch_text(224): return false
    await tap("confirm")
    if not await projected("reached-shrine-gate", "shrine-boundary-revisit", "zh-CN", "cold Continue recomputes guidance"): return false
    var s := state()
    var registers: Dictionary = record.data.registers
    var visit: Dictionary = record.data.visit
    var lead: int = int(visit.aliases[visit.player])
    var actors: Array = visit.actors.filter(func(actor): return int(actor.slot) == lead)
    if not post_ok(actors.size() == 1 and s.map == "map-35" and s.egressMap == registers.egressMap
        and numbers(s.flags) == numbers(registers.flags), "restored field has the saved map, flags and refuge"): return false
    var motion: Dictionary = actors[0].motion
    var start := Vector2i(int(motion.x) / 384, int(motion.y) / 384)
    if not post_ok(tile() == start and int(player(s).facing) == int(motion.facing), "restored leader pose matches the saved visit"): return false
    if not await step_to("down", "map-35", start + Vector2i.DOWN): return false
    if not post_ok(FileAccess.get_file_as_string(slot_path) == saved, "cold movement leaves slot bytes intact"): return false
    return await projected("reached-shrine-gate", "shrine-boundary-revisit", "zh-CN", "ordinary south step after Continue")

func title_ready() -> bool:
    return (post_entry().get("stage") == "title" and not post_opening().get("active", true)
        and not input_host().get("releaseBarrier", true))

func run() -> void:
    var save_root := OS.get_environment("SF2_SAVE_ROOT")
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    if output.is_empty() or not save_root.is_absolute_path() or not space.begins_with("issue2558-") \
        or space.get_file() != space or DisplayServer.get_name() == "headless" \
        or case_name not in ["tristan", "caves", "door", "save", "continue"]:
        push_error("Use a disposable issue2558 native namespace, known case and explicit output")
        quit(2)
        return
    slot_path = save_root.path_join(space).path_join("sf2-opening/slot1.json")
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    root.grab_focus()
    if not await post_until(func(): return find("OpeningSkip") != null or post_entry().get("stage") == "title",
        "ordinary entry initialized"): finish(); return
    for action in ["confirm", "cancel", "menu", "up", "down", "left", "right", "equipment"]:
        if not post_ok(InputMap.action_get_events("sf2_" + action).any(func(e): return e is InputEventKey and e.keycode != 0),
            "current keyboard binding: " + action): finish(); return
    if post_opening().get("active", false): await tap("equipment")
    if not await post_until(title_ready, "Title receives ordinary input"): finish(); return
    if not post_ok(root.has_focus() and window().allowed, "supported client on the owned native desktop"): finish(); return
    if case_name != "continue":
        var admitted: String = host.call("StartPreVoyageLocalizationObservation", OS.get_environment("SF2_HOST_UI_START"))
        if not post_ok(admitted == "started", "controlled start admitted: " + admitted): finish(); return
    var passed := false
    match case_name:
        "tristan": passed = await tristan()
        "caves": passed = await caves()
        "door": passed = await door()
        "save": passed = await save_from_shrine()
        "continue": passed = await cold_continue()
    if not passed or not await post_menu("Quit") or not await slot_stage("confirm-quit"): finish(); return
    await tap("down")
    if not post_ok(int(slots().selected) == 1, "ordinary Quit selected"): finish(); return
    write_post_report()
    await tap("confirm")
    await create_timer(4).timeout
    check(false, "ordinary Quit did not exit")
    finish()

func finish() -> void:
    if ended: return
    ended = true
    write_post_report()
    quit(1)
