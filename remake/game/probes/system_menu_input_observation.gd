extends "res://probes/host_ui_observation.gd"

# One disposable namespace; ordinary input and production readback, never screenshots.
var menu_key := KEY_ESCAPE
var cancel_key := KEY_X
var confirm_key := KEY_ENTER
var preference_path: String
var original_preferences: PackedByteArray

func run() -> void:
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    if case_name in ["native-pointer-map14", "native-pointer-style-battle"]:
        var saves := OS.get_environment("SF2_SAVE_ROOT")
        if not require(not output.is_empty() and space == "debug-dev" and saves.is_absolute_path() and
                saves.get_base_dir().get_base_dir().get_file() == "issue2434", "Disposable issue2434 native run"):
            quit(2); return
        await native_pointer(true)
        finish()
        return
    if case_name in ["native-pointer-field", "native-pointer-battle"]:
        if not require(not output.is_empty() and space.begins_with("issue2440-") and space.get_file() == space and
                OS.get_environment("SF2_SAVE_ROOT").is_absolute_path(), "Disposable native pointer run"):
            quit(2); return
        await native_pointer()
        finish()
        return
    var save_root := OS.get_environment("SF2_SAVE_ROOT")
    if output.is_empty() or not space.begins_with("issue2287-") or space.get_file() != space or not save_root.is_absolute_path():
        push_error("Select a disposable issue2287-* namespace and output"); quit(2); return
    preference_path = save_root.path_join(space).path_join("sf2-preferences/input.json")
    if FileAccess.file_exists(preference_path): original_preferences = FileAccess.get_file_as_bytes(preference_path)
    if case_name in ["custom", "multi"]: menu_key = KEY_F6; cancel_key = KEY_Q
    if case_name in ["legacy", "swapped", "occupied"]: menu_key = KEY_F10
    if case_name == "swapped": cancel_key = KEY_ENTER; confirm_key = KEY_ESCAPE
    if case_name == "occupied": cancel_key = KEY_Q
    root.size = Vector2i(1920, 1080)
    node_added.connect(observe_node)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    await frames(6)
    await key(KEY_E)
    if not require(host.call("StartPreVoyageLocalizationObservation", OS.get_environment("SF2_HOST_UI_START")) == "started", "controlled initial admission"):
        finish(); return
    if case_name == "battle":
        await battle_inputs()
    else:
        for i in range(500):
            if state().get("canWaitAtInput", false): break
            await process_frame
        if not require(state().get("canWaitAtInput", false), "settled field"): finish(); return
        if case_name == "story": await story_inputs()
        elif case_name == "choice": await choice_inputs()
        elif case_name == "service": await service_inputs()
        else: await field_inputs()
    finish()

func require(ok: bool, message: String) -> bool:
    check(ok, message)
    return ok

func input_state() -> Dictionary:
    return observation(host, "ReadSettingsHostObservationJson")

func menu_open() -> bool:
    return find("SystemMenuView") != null

func check_menu_hint(context: String, shortcut: bool, enabled := true) -> void:
    var entry := find("SystemMenuEntry") as Button
    var badge := find("SystemMenuBadge") as Label
    var title := find("SystemMenuEntryTitle") as Label
    check(title.is_visible_in_tree() and not title.text.is_empty() and entry.disabled == (not enabled),
        context + ": Menu retains its pointer admission")
    if shortcut:
        var installed: Dictionary = input_state().hints
        check(badge.is_visible_in_tree() and badge.text == installed.badges.menu and
            entry.tooltip_text.begins_with(installed.compact.Menu), context + ": installed Menu shortcut")
    else:
        check(not (badge.get_parent() as Control).is_visible_in_tree() and badge.text.is_empty() and entry.tooltip_text.is_empty(),
            context + ": no Menu keycap or tooltip")

func field_open() -> bool:
    return state().get("fieldMenu", {}).get("visible", false)

func unchanged_preferences() -> void:
    if original_preferences.is_empty(): check(not FileAccess.file_exists(preference_path), "default read creates no preferences")
    else: check(FileAccess.get_file_as_bytes(preference_path) == original_preferences, "loaded preferences retained byte for byte")

func field_inputs() -> void:
    if case_name == "default":
        var before_x: float = state().entities.filter(func(e): return e.id == "entity-0")[0].x
        await key(KEY_RIGHT)
        await frames(45)
        check(state().entities.filter(func(e): return e.id == "entity-0")[0].x > before_x and not menu_open(), "ordinary directional movement remains active")
        await key(KEY_LEFT)
        await frames(45)
    var applied := input_state()
    samples.append({"label": "installed", "input": applied})
    check(applied.hints.compact.Menu == OS.get_keycode_string(menu_key), "installed Menu hint follows selected mapping")
    check_menu_hint("field", true)
    var entry_events := InputMap.action_get_events("sf2_cancel").filter(func(e: InputEvent): return e is InputEventKey and not InputMap.event_is_action(e, "sf2_menu", true))
    check(applied.hints.gameplayCancel == OS.get_keycode_string(entry_events[0].keycode), "installed gameplay Cancel hint excludes shared Menu input")
    var expected_entry: String = applied.hints.badges.gameplayCancel
    check((find("FieldMenuEntry") as Label).text.begins_with(expected_entry), "Adventure hint follows active paradigm and excludes the shared Menu input")
    await key(cancel_key)
    check(field_open() and not menu_open(), "Cancel-only binding opens field action menu")
    check_menu_hint("Adventure", false, false)
    await edge(menu_key, true)
    await frames(15)
    check(not field_open() and not menu_open(), "held Menu backs out of field child without opening system Menu")
    await edge(menu_key, false)
    await key(menu_key)
    if not require(menu_open(), "fresh Menu opens system Menu at base"): return
    await key(confirm_key)
    if not require(find("SettingsView") != null, "system Settings opens"): return
    await activate("input")
    check(settings().page == "Controls", "Settings category entered")
    await edge(menu_key, true)
    await frames(12)
    check(settings().page == "Root", "held Menu returns exactly one Settings layer")
    await edge(menu_key, false)
    await key(menu_key)
    check(find("SettingsView") == null and menu_open(), "Settings Back returns system Menu")
    await edge(menu_key, true)
    await frames(12)
    check(not menu_open() and not field_open(), "held host close cannot enter gameplay menu")
    await edge(menu_key, false)
    unchanged_preferences()
    if case_name in ["default", "old-default", "custom", "multi"]:
        await pad(JOY_BUTTON_START)
        check(menu_open(), "Start opens Menu with pad hints")
        check(input_state().hints.device == "pad", "pad input refreshes installed hints")
        check((find("SystemMenuEntry") as Button).tooltip_text == input_state().hints.compact.Menu, "pad Menu prompt follows actual Start mapping")
        await pad(JOY_BUTTON_START)
        check(not menu_open(), "Start closes Menu")
        check_menu_hint("field after Start", true)
    if case_name == "multi":
        await key(KEY_ESCAPE)
        check(menu_open(), "Secondary shared Escape opens Menu at base")
        await key(KEY_ESCAPE)
        await key(KEY_Q)
        check_menu_hint("multi-binding Adventure", false, false)
        await pad(JOY_BUTTON_START)
        check(not field_open() and not menu_open(), "Shared Start returns from Adventure")
        check_menu_hint("multi-binding field", true)
    if case_name == "custom":
        await key(KEY_ESCAPE)
        check(not menu_open() and not field_open(), "retired Escape has no raw shortcut")
    if case_name == "default":
        await edge(menu_key, true)
        check(menu_open() and input_state().releaseBarrier, "held Menu arms the release barrier")
        root.emit_signal("focus_exited")
        await frames()
        root.emit_signal("focus_entered")
        await frames()
        # HostFocusLost releases mapped holds. Only a fresh press may close Menu after focus returns.
        var recovered := input_state()
        check(menu_open() and not recovered.held and not recovered.releaseBarrier, "focus restores neutral input")
        var repeat := InputEventKey.new()
        repeat.keycode = menu_key; repeat.pressed = true; repeat.echo = true
        Input.parse_input_event(repeat); await frames()
        check(menu_open(), "opener echo cannot close Menu after focus recovery")
        await edge(menu_key, false)
        check(menu_open(), "opener release cannot close Menu after focus recovery")
        await key(menu_key)
        check(not menu_open() and not field_open(), "fresh Menu closes after focus recovery")
        await remap_menu()

func activate(id: String) -> void:
    for i in range(24):
        if settings().get("focus") == id:
            await key(confirm_key); return
        await key(KEY_DOWN)
    check(false, "Settings row reachable: " + id)

func remap_menu() -> void:
    await key(KEY_ESCAPE)
    await key(KEY_ENTER)
    await activate("input")
    await activate("edit")
    await activate("action-menu")
    await activate("keyboard")
    await activate("slot-0")
    await activate("replace")
    if not require(settings().page == "Capture", "Menu keyboard capture reached"): return
    await key(KEY_ENTER)
    check(settings().page == "Capture" and not settings().message.is_empty(), "Menu rejects a conflicting Confirm binding")
    await key(KEY_F6)
    if not require(settings().page == "Review", "fresh replacement captured"): return
    await key(KEY_ENTER)
    for i in range(8):
        if settings().page == "Root": break
        await key(KEY_ESCAPE)
    await activate("apply")
    check(input_state().hints.compact.Menu == "F6", "Apply refreshes Menu hint")
    await key(KEY_F6)
    check(not menu_open(), "remapped Menu closes host")
    check_menu_hint("applied remap", true)
    await key(KEY_ESCAPE)
    check(field_open() and not menu_open(), "Escape resumes Cancel-only role after remap")
    await key(KEY_ESCAPE)
    await key(KEY_F6)
    check(menu_open(), "F6 opens host after remap")
    samples.append({"label": "remapped", "input": input_state()})
    var saved: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(preference_path))
    check(saved.bindings.menu.keys == ["F6"], "only explicit remap persisted")

func story_inputs() -> void:
    await key(KEY_LEFT)
    await frames(30)
    await key(KEY_ENTER)
    for i in range(600):
        if state().get("canWaitForText", false): break
        await process_frame
    if not require(state().get("canWaitForText", false), "ordinary NPC Talk reaches text"): return
    check_menu_hint("NPC text", false)
    var before: Variant = state().get("revision")
    await pad(JOY_BUTTON_START)
    check(not menu_open() and state().get("revision") == before, "Menu-only Start neither covers nor acknowledges text")
    check_menu_hint("NPC text after Start", false)
    await key(KEY_ESCAPE)
    check(not menu_open(), "Escape retains text Cancel semantics without opening host")
    sample("text-cancel")
    unchanged_preferences()

func choice_inputs() -> void:
    await key(KEY_ENTER)
    for i in range(600):
        var current := state()
        if current.canWaitForChoice and not current.choiceRequiresRelease: break
        if current.canWaitForText: await key(KEY_ENTER)
        await process_frame
    var question := state()
    if not require(question.canWaitForChoice and question.choice.Work.Yes, "Astral choice starts on Yes"): return
    check_menu_hint("Yes/No", false)
    await pad(JOY_BUTTON_START)
    check(not menu_open() and state().token == question.token, "Start leaves the question open")
    check_menu_hint("Yes/No after Start", false)
    var entry := find("SystemMenuEntry") as Button
    await mouse(entry, true); await mouse(entry, false)
    if not require(menu_open(), "Clicking Menu covers the question"): return
    await key(KEY_ESCAPE)
    if not require(not menu_open() and state().token == question.token and state().choice.Work.Yes,
            "Resume restores the unanswered question"): return
    check_menu_hint("resumed Yes/No", false)
    await edge(KEY_ESCAPE, true)
    check(not menu_open() and state().choice != null and not state().choice.Work.Yes, "Escape answers No")
    await edge(KEY_ESCAPE, false)
    unchanged_preferences()

func service_inputs() -> void:
    await key(KEY_ENTER)
    for i in range(500):
        if state().get("shop", {}).get("visible", false): break
        if state().get("canWaitForText", false): await key(KEY_ENTER)
        await process_frame
    if not require(state().shop.visible, "ordinary Talk opens Galam shop"): return
    await key(KEY_ENTER)
    samples.append({"label": "shop-child", "shop": state().shop})
    check_menu_hint("shop child", false)
    await edge(KEY_ESCAPE, true)
    await frames(12)
    check(not menu_open() and state().shop.visible, "held Escape returns shop child without opening host")
    await edge(KEY_ESCAPE, false)
    await pad(JOY_BUTTON_START)
    check(not menu_open(), "Start follows service Cancel without opening host")
    sample("service-back")
    unchanged_preferences()

func battle_inputs() -> void:
    for i in range(2400):
        if state().get("stage") == "Movement" and state().get("movement") == null: break
        if state().get("wait") in ["DialogueWait", "FieldTextWait", "W1TextWait"]: await key(KEY_ENTER)
        await process_frame
        OS.delay_msec(1)
    if not require(state().get("stage") == "Movement", "connected battle reaches Movement"): return
    check_menu_hint("Movement", true)
    await key(KEY_ESCAPE)
    check(menu_open(), "Escape opens host from Movement")
    await key(KEY_ESCAPE)
    await pad(JOY_BUTTON_START)
    check(menu_open(), "Start opens host from Movement")
    await pad(JOY_BUTTON_START)
    await key(KEY_ENTER)
    check(state().stage == "ActionChoice", "Confirm still opens battle actions")
    check_menu_hint("battle actions", false)
    samples.append({"label": "battle-actions", "actor": state().actor, "choices": state().battleChoices})
    await key(KEY_I)
    await key(KEY_DOWN)
    await key(KEY_ENTER)
    samples.append({"label": "target", "stage": state().stage, "menu": state().menu})
    if not require(state().stage in ["TargetChoice", "CommitReady"], "offered Medical Herb reaches target selection"): return
    check_menu_hint("target", false)
    await edge(KEY_ESCAPE, true)
    await frames(12)
    check(state().stage == "ActionChoice" and not menu_open(), "held target cancel returns actions without host")
    await edge(KEY_ESCAPE, false)
    check_menu_hint("items", false)
    await pad(JOY_BUTTON_START)
    check(state().stage == "ActionChoice" and state().menu.page == "Main" and not menu_open(), "Start returns Item list to action root")
    check_menu_hint("battle actions after Start", false)
    await key(KEY_ESCAPE)
    check(state().stage == "Movement" and not menu_open(), "Escape returns ActionChoice to Movement")
    check_menu_hint("returned Movement", true)
    await key(KEY_X)
    if not require(state().inspection.active, "X retains battle inspection entry"): return
    check_menu_hint("inspection", false)
    await key(KEY_ENTER)
    samples.append({"label": "inspection-child", "inspection": state().inspection})
    await edge(KEY_ESCAPE, true)
    await frames(12)
    check(not menu_open(), "inspection child cancellation cannot open host")
    await edge(KEY_ESCAPE, false)
    for i in range(4):
        if not state().inspection.active: break
        await key(KEY_ESCAPE)
        check(not menu_open(), "each inspection Back stays in gameplay")
    check(not state().inspection.active and state().stage == "Movement", "inspection returns Movement")
    await key(KEY_ESCAPE)
    check(menu_open(), "fresh Escape opens Menu after inspection release")
    sample("battle-input")
    unchanged_preferences()


# The operator supplies actual desktop mouse input for each POINTER_TARGET.
func native_pointer(expanded: bool = false) -> void:
    root.size = Vector2i(1600,900)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    var battle := case_name in ["native-pointer-battle", "native-pointer-style-battle"]
    var preflight := case_name == "native-pointer-map14-preflight"
    var ready := func(current: Dictionary) -> bool:
        return current.get("stage") == "Movement" if battle else current.get("canWaitAtInput", false)
    var deadline := Time.get_ticks_msec() + 12000
    while not ready.call(state()) and Time.get_ticks_msec() < deadline:
        await process_frame
    if expanded and not battle and not observe_map14_admission(state()): return
    if preflight: return
    if expanded and not await await_native_activation(): return
    if not require(root.has_focus() and ready.call(state()), "Focused disposable gameplay caller"): return
    var entry := find("SystemMenuEntry") as Button
    if not require(entry != null, "Production Menu button mounted"): return
    var tap := NativeEventTap.new()
    root.add_child(tap)
    var raw_events: Array = []
    var picked_events: Array = []
    root.window_input.connect(func(event: InputEvent):
        var mouse := event as InputEventMouseButton
        if mouse != null and mouse.button_index == MOUSE_BUTTON_LEFT:
            var hovered := root.gui_get_hovered_control()
            raw_events.append({"pressed":mouse.pressed,"client":point(mouse.position),
                "hovered":str(hovered.name) if hovered != null else ""}))
    entry.gui_input.connect(func(event: InputEvent):
        var mouse := event as InputEventMouseButton
        if mouse != null and mouse.button_index == MOUSE_BUTTON_LEFT:
            picked_events.append({"pressed":mouse.pressed,"control":point(mouse.position)}))
    var phases := ["maximized"] if expanded and battle else ["windowed", "maximized", "restored"]
    if expanded and not battle: phases.append("after-paused-maximize")
    for phase: String in phases:
        if phase == "maximized": root.mode = Window.MODE_MAXIMIZED
        if phase == "restored":
            root.mode = Window.MODE_WINDOWED
            root.size = Vector2i(1600,900)
        if phase == "after-paused-maximize":
            if not await native_key("sf2_menu") or not require(menu_open(), "Map14 paused before resize"): return
            if not await native_paused_resize(entry): return
            if not await native_key("sf2_menu"): return
        await frames(12)
        var maximized := phase == "maximized" or phase == "after-paused-maximize"
        if not require(root.mode == (Window.MODE_MAXIMIZED if maximized else Window.MODE_WINDOWED),
                "Expected native window mode for " + phase): return
        var control_to_client := root.get_final_transform() * entry.get_global_transform_with_canvas()
        var client := control_to_client * Rect2(Vector2.ZERO, entry.size)
        var draw_client := client
        var style_rects: Dictionary = {}
        if expanded:
            await RenderingServer.frame_post_draw
            draw_client = native_draw_client(entry, "normal")
            if not require(draw_client.has_area(), "Visible flat Menu style for " + phase): return
            for style in ["normal", "hover", "pressed", "hover_pressed"]:
                var style_client := native_draw_client(entry, style)
                style_rects[style] = rect(style_client)
                check(style_client.is_equal_approx(draw_client), "Stable " + style + " footprint for " + phase)
        var probes := native_points(draw_client, expanded)
        if expanded and battle:
            probes = probes.filter(func(probe): return probe[0] in ["above-half", "top-in", "center", "lower-half", "bottom-out"])
        if phase == "after-paused-maximize":
            probes = probes.filter(func(probe): return probe[0] in ["above-half", "center", "lower-half"])
        for probe: Array in probes:
            if not require(root.has_focus() and entry.is_visible_in_tree() and not entry.disabled, "Pointer caller ready"): return
            var before := state()
            raw_events.clear()
            picked_events.clear()
            tap.clicks.clear()
            var label := phase + "-" + str(probe[0])
            var target: Vector2 = probe[1].round()
            var row := {"label":label, "target":point(target), "client":point(Vector2(root.size)),
                "position":point(Vector2(root.position)), "mode":root.mode,
                "dpi":DisplayServer.screen_get_dpi(root.current_screen),
                "viewport":rect(root.get_visible_rect()), "controlRect":rect(entry.get_global_rect()),
                "clientRect":rect(client), "screenRect":rect(entry.get_screen_transform() * Rect2(Vector2.ZERO,entry.size)),
                "controlToClient":native_transform(control_to_client),
                "viewportToClient":native_transform(root.get_final_transform()),
                "controlWithCanvas":native_transform(entry.get_global_transform_with_canvas()),
                "drawClientRect":rect(draw_client), "styleClientRects":style_rects, "minimum":point(entry.get_combined_minimum_size()),
                "labelText":entry.text, "fontSize":entry.get_theme_font_size("font_size")}
            native_target(label, target, expanded and label == "maximized-center")
            deadline = Time.get_ticks_msec() + 3500
            while raw_events.size() < 2 and Time.get_ticks_msec() < deadline: await process_frame
            await frames(2)
            row.windowInput = raw_events.duplicate()
            row.viewportInput = tap.clicks.map(func(mouse):
                return {"pressed":mouse.pressed,"position":point(mouse.position),"global":point(mouse.global_position)})
            row.guiInput = picked_events.duplicate()
            row.opened = menu_open()
            row.expectedHit = probe[2]
            samples.append(row)
            if not require(raw_events.size() == 2 and raw_events[0].pressed and not raw_events[1].pressed,
                    "Native press/release for " + label): return
            var expected: bool = row.expectedHit
            for event: Dictionary in raw_events:
                var actual := Vector2(event.client[0],event.client[1])
                if not require(actual.distance_to(target) <= 1, "Physical target reached for " + label): return
                event.viewport = point(root.get_final_transform().affine_inverse() * actual)
            check((raw_events[0].hovered == "SystemMenuEntry") == expected, "Native hover agrees with drawn button for " + label)
            check(picked_events.size() == (2 if expected else 0), "Native GUI press/release agrees with drawn button for " + label)
            check(menu_open() == expected, "Menu entry agrees with drawn button for " + label)
            if expanded:
                check(tap.clicks.size() == 2, "Both viewport events reached _input for " + label)
                for mouse: InputEventMouseButton in tap.clicks:
                    check((root.get_final_transform() * mouse.position).distance_to(target) <= 1,
                        "Viewport event maps to physical target for " + label)
                    check(entry.get_global_rect().has_point(mouse.position) == expected,
                        "Host routing region agrees with drawn style for " + label)
            if menu_open():
                if probe[0] == "center" and (not expanded or (not battle and phase == "maximized")):
                    if not await native_key("sf2_confirm"): return
                    var settings_opened := find("SettingsView") != null
                    check(settings_opened, "Center click reaches Settings through Menu for " + phase)
                    if not await native_key("sf2_menu"): return
                    var settings_returned := find("SettingsView") == null and menu_open()
                    check(settings_returned, "Settings returns to Menu for " + phase)
                    samples.append({"label":"settings-return", "opened":settings_opened,
                        "returned":settings_returned, "selected":selected_menu()})
                if not await native_key("sf2_menu"): return
            var after := state()
            if not require(not menu_open() and before.sessionId == after.sessionId and after.failure == null and
                    (after.get("stage") == "Movement" if battle else after.get("canWaitAtInput", false)),
                    "Caller remains ready after " + label): return
            if expanded:
                check(native_retained_state(before, battle) == native_retained_state(after, battle),
                    "Menu edge did not act on gameplay for " + label)
    if expanded and not await native_gameplay(battle): return
    if expanded: await native_quit()

func native_window_identity() -> Dictionary:
    return {"size":point(Vector2(root.size)), "origin":point(Vector2(root.position)),
        "pid":OS.get_process_id(), "dpi":DisplayServer.screen_get_dpi(root.current_screen),
        "hwnd":str(DisplayServer.window_get_native_handle(DisplayServer.WINDOW_HANDLE))}

func await_native_activation() -> bool:
    var reply := OS.get_environment("SF2_HOST_UI_FOREGROUND")
    if not require(reply.is_absolute_path() and not FileAccess.file_exists(reply),
            "Fresh external foreground receipt"): return false
    print("NATIVE_WINDOW " + JSON.stringify(native_window_identity()))
    var deadline := Time.get_ticks_msec() + 3000
    while not FileAccess.file_exists(reply) and Time.get_ticks_msec() < deadline:
        await process_frame
    if not require(FileAccess.file_exists(reply), "Driver returned a foreground attestation"): return false
    var decision: Variant = JSON.parse_string(FileAccess.get_file_as_string(reply))
    if not require(decision is Dictionary and decision.get("accepted") == true,
            "Win32 confirmed foreground on the test window"): return false
    while not root.has_focus() and Time.get_ticks_msec() < deadline:
        await process_frame
    return require(root.has_focus(), "Godot observed active window focus")

func native_target(label: String, target: Vector2, dwell: bool = false) -> void:
    var request := native_window_identity()
    request.merge({"label":label, "client":point(target), "dwell":dwell})
    print("POINTER_TARGET " + JSON.stringify(request))

func native_transform(transform: Transform2D) -> Array:
    return [point(transform.x), point(transform.y), point(transform.origin)]

func native_gameplay(battle: bool) -> bool:
    if battle:
        if not await native_key("sf2_confirm"): return false
        if not require(state().get("stage") == "ActionChoice" and not menu_open(), "Fresh battle Confirm opens actions"): return false
        if not await native_key("sf2_menu"): return false
        return require(state().get("stage") == "Movement" and not menu_open(), "Battle actions return to Movement")
    var adventure := find("FieldMenuEntry") as Control
    if not require(adventure != null and adventure.is_visible_in_tree(), "Adventure input available after misses"): return false
    var target := ((root.get_final_transform() * adventure.get_global_transform_with_canvas()) *
        (adventure.size / 2)).round()
    native_target("field-adventure", target)
    var deadline := Time.get_ticks_msec() + 3500
    while not field_open() and Time.get_ticks_msec() < deadline: await process_frame
    if not require(field_open() and not menu_open(), "Native outside click opens the ordinary Adventure input"): return false
    if not await native_key("sf2_menu"): return false
    return require(not field_open() and not menu_open() and map14_caller(state()),
        "Adventure Back restores Map14 free exploration")

func point(value: Vector2) -> Array:
    return [value.x, value.y]

# Read the renderer-facing style geometry separately from GameRoot's routing rect.
# Godot Button draws the active style at Rect2(Vector2.ZERO, size) on its canvas item.
func native_style_rect(entry: Button, style: String) -> Rect2:
    var box := entry.get_theme_stylebox(style) as StyleBoxFlat
    if box == null or entry.flat or not box.draw_center:
        return Rect2()
    return Rect2(Vector2.ZERO, entry.size).grow_individual(
        box.expand_margin_left, box.expand_margin_top, box.expand_margin_right, box.expand_margin_bottom)

func native_draw_client(entry: Button, style: String) -> Rect2:
    var layer := entry.get_canvas_layer_node() as CanvasLayer
    var canvas_to_client := root.get_stretch_transform() * root.get_global_canvas_transform() * layer.get_final_transform()
    return canvas_to_client * entry.get_global_transform() * native_style_rect(entry, style)

func native_key(action: StringName) -> bool:
    var bindings := InputMap.action_get_events(action).filter(func(event): return event is InputEventKey)
    if not require(root.has_focus() and not bindings.is_empty(),
            "Focused mapped input: " + String(action)): return false
    for pressed in [true, false]:
        var event := bindings[0].duplicate() as InputEventKey
        event.pressed = pressed
        Input.parse_input_event(event)
        await frames()
    return true

func map14_caller(current: Dictionary) -> bool:
    var players: Array = current.get("entities", []).filter(func(e): return e.id == "entity-0")
    return current.get("map") == "map-14" and current.get("canWaitAtInput", false) and \
        current.get("failure") == null and current.get("wait") == null and current.get("cursor") == null and \
        players.size() == 1 and players[0].Visible

func observe_map14_admission(current: Dictionary) -> bool:
    var flags: Array = current.get("flags", []).map(func(flag): return int(flag))
    var players: Array = current.get("entities", []).filter(func(e): return e.id == "entity-0")
    samples.append({"label":"map14-admission", "map":current.get("map"), "ready":current.get("canWaitAtInput"),
        "player":players, "flags":flags, "wait":current.get("wait"), "cursor":current.get("cursor"),
        "failure":current.get("failure"), "presentation":current.get("presentation"),
        "locale":input_state().get("applied", {}).get("Language"), "egress":current.get("egressMap")})
    return require(map14_caller(current) and players[0].x == 45 * 384 and players[0].y == 7 * 384 and
        int(players[0].facing) == 3 and current.get("egressMap") == "map-14" and
        current.get("presentation", {}).get("error") == null and
        [458, 408, 507, 700, 703].all(func(flag): return flag in flags) and
        [74, 508, 640].all(func(flag): return not flag in flags),
        "Production campaign reader and session reach the declared Map14 retreat visit")

func native_points(client: Rect2, expanded: bool) -> Array:
    var center := client.get_center()
    var left := Vector2(client.position.x, center.y)
    var right := Vector2(client.end.x, center.y)
    var top := Vector2(center.x, client.position.y)
    var bottom := Vector2(center.x, client.end.y)
    var probes := [["center",center,true], ["left-in",left+Vector2(2,0),true], ["left-out",left-Vector2(2,0),false],
        ["right-in",right-Vector2(2,0),true], ["right-out",right+Vector2(2,0),false],
        ["top-in",top+Vector2(0,2),true], ["top-out",top-Vector2(0,2),false],
        ["bottom-in",bottom-Vector2(0,2),true], ["bottom-out",bottom+Vector2(0,2),false]]
    if expanded:
        probes = [["above-half",top-Vector2(0,client.size.y/2),false], probes[6], probes[5], probes[0],
            ["lower-half",bottom-Vector2(0,client.size.y/4),true], probes[7], probes[8],
            probes[2], probes[1], probes[3], probes[4]]
    return probes

# Capture the transformed event as delivered to Node._input as well as Window.window_input.
class NativeEventTap extends Node:
    var clicks: Array = []
    func _input(event: InputEvent) -> void:
        var mouse := event as InputEventMouseButton
        if mouse != null and mouse.button_index == MOUSE_BUTTON_LEFT:
            clicks.append(mouse)

func native_retained_state(current: Dictionary, battle: bool) -> Dictionary:
    var names := ["sessionId", "stage", "actor", "movement", "failure"] if battle else \
        ["sessionId", "map", "flags", "cursor", "wait", "party", "gold"]
    var retained := {}
    for name_: String in names: retained[name_] = current.get(name_)
    if not battle:
        retained.player = current.get("entities", []).filter(func(e): return e.id == "entity-0").map(
            func(e): return [e.x, e.y, e.facing])
    return retained

func native_paused_resize(entry: Button) -> bool:
    var before := state()
    var old_projection: Dictionary = before.get("cameraProjection") if before.get("cameraProjection") != null else {}
    root.mode = Window.MODE_MAXIMIZED
    var deadline := Time.get_ticks_msec() + 3000
    while Time.get_ticks_msec() < deadline:
        await RenderingServer.frame_post_draw
        var current := state()
        var projection: Dictionary = current.get("cameraProjection") if current.get("cameraProjection") != null else {}
        if root.mode != Window.MODE_MAXIMIZED or current.viewport == before.viewport or \
                projection.get("processFrame", 0) <= old_projection.get("processFrame", 0): continue
        samples.append({"label":"paused-first-resized-draw", "viewport":current.viewport,
            "cached":current.worldGeometry.cachedViewport, "processFrame":projection.processFrame,
            "drawSize":[projection.width, projection.height],
            "background":projection.background.draws if projection.background != null else 0,
            "tickBefore":before.simulationTick, "tickAfter":current.simulationTick,
            "entryVisible":entry.is_visible_in_tree(), "menuVisible":menu_open()})
        return require(menu_open() and not entry.is_visible_in_tree() and
            current.worldGeometry.cachedViewport == current.viewport and
            projection.width == current.viewport.width and projection.height == current.viewport.height and
            projection.background != null and projection.background.draws > 0 and projection.foreground != null and
            projection.legalScreen == current.worldGeometry.legalScreen and
            current.simulationTick == before.simulationTick and current.revision == before.revision and
            native_retained_state(current, false) == native_retained_state(before, false),
            "First resized Map14 draw uses current viewport and retains paused state")
    return require(false, "First resized Map14 draw observed")

func native_quit() -> void:
    if not menu_open() and not await native_key("sf2_menu"): return
    for _step in range(5):
        if selected_menu() == "Quit": break
        if not await native_key("sf2_down"): return
    if not require(selected_menu() == "Quit", "Ordinary Quit selected"): return
    if not await native_key("sf2_confirm"): return
    if not require(slots().get("state") == "confirm-quit" and slots().get("selected") == 0,
            "Ordinary Quit starts on Cancel"): return
    if not await native_key("sf2_down"): return
    if not require(slots().get("selected") == 1, "Explicit Quit confirmation selected"): return
    # Confirmation invokes GetTree().Quit, so publish the receipt before the final mapped action.
    samples.append({"label":"ordinary-quit", "confirmation":slots().get("state"), "selected":slots().get("selected")})
    var file := FileAccess.open(output, FileAccess.WRITE)
    if not require(file != null, "Writable native receipt"): return
    file.store_string(JSON.stringify({"passed":failures.is_empty(), "checks":checks,
        "failures":failures, "case":case_name, "samples":samples}, "\t"))
    file.close()
    await native_key("sf2_confirm")
    check(false, "Normal Quit did not exit")
