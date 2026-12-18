extends "res://probes/host_ui_observation.gd"

const SettingsNav = preload("res://probes/settings_navigation.gd")

# Ordinary Continue from an occupied first test slot. No capture or save publication.
func hints() -> Dictionary:
    return observation(host, "ReadSettingsHostObservationJson").hints

func field_chrome(label: String) -> void:
    var bar := find("ActionHintBar") as Control
    var capsule := bar.find_child("HintCapsule", true, false) as PanelContainer
    var entry := find("FieldMenuShortcut") as Control
    var binding := find("FieldMenuEntry") as Label
    var title := find("FieldMenuTitle") as Label
    var items_row := bar.find_child("HintItems", true, false) as Control
    var outer := bar.get_global_rect()
    var style := capsule.get_theme_stylebox("panel")
    var inner := Rect2(capsule.get_global_rect().position + style.get_offset(), capsule.get_global_rect().size - style.get_minimum_size())
    var glyphs := shaped_bounds(binding).merge(shaped_bounds(title))
    var item_glyphs := Rect2()
    if items_row != null:
        for child in items_row.find_children("*", "Label", true, false):
            if child is Label and child.is_visible_in_tree():
                var bounds := shaped_bounds(child)
                if bounds.has_area():
                    item_glyphs = item_glyphs.merge(bounds) if item_glyphs.has_area() else bounds
    var bar_obs: Dictionary = observation(host, "ReadSettingsHostObservationJson").actionBar
    check(items_row != null and items_row.is_visible_in_tree() and item_glyphs.has_area() and inner.grow(1).encloses(item_glyphs)
        and hints().compact.Accelerate in str(bar_obs.summary),
        label + " mapped acceleration text and shaped capsule glyphs fit beside the action")
    samples.append({"label":label, "entry":[binding.text,title.text], "frame":rect(outer), "inner":rect(inner),
        "entryRect":rect(entry.get_global_rect()), "glyphs":rect(glyphs), "summary":bar_obs.summary,
        "accelerate":hints().compact.Accelerate})
    check(bar.is_visible_in_tree() and capsule.is_visible_in_tree() and entry.is_visible_in_tree(), label + " visible capsule and action")
    check(bar.is_ancestor_of(entry) and outer.grow(1).encloses(entry.get_global_rect()) and glyphs.has_area() and outer.grow(1).encloses(glyphs),
        label + " full action and shaped characters inside dock bounds")
    check(entry.get_global_rect().encloses(glyphs) and hints().badges.gameplayCancel in binding.text,
        label + " action contains active binding and glyphs")
    check(not capsule.get_global_rect().intersects(entry.get_global_rect()), label + " separate left capsule and right action")
    check(binding.get_theme_font_size("font_size") == SettingsNav.HINT_SIZE
        and title.get_theme_font_size("font_size") == SettingsNav.BODY_SIZE,
        label + " separate body and hint roles")

func shaped_bounds(entry: Label) -> Rect2:
    var glyphs := Rect2()
    for index in entry.text.length():
        var character := entry.get_character_bounds(index)
        if character.has_area():
            character = entry.get_global_transform() * character
            glyphs = glyphs.merge(character) if glyphs.has_area() else character
    return glyphs

func corner_check() -> void:
    var button := find("SystemMenuEntry") as Button
    check(button.is_visible_in_tree() and not button.disabled, "available system entry")
    check(button.get_theme_font("font").resource_path == "res://fonts/localization/NotoSansCJKsc-Regular.otf"
        and button.get_theme_font_size("font_size") == SettingsNav.BODY_SIZE, "system entry inherits bundled body type")
    for state in ["normal", "hover", "pressed", "disabled"]:
        var frame := button.get_theme_stylebox(state) as StyleBoxFlat
        check(frame != null and frame.border_width_left == 1, "single-outline system entry " + state)
    check(button.get_theme_stylebox("focus") is StyleBoxFlat, "system entry has a separate focus outline")
    samples.append({"label":"system-entry", "text":button.text, "rect":rect(button.get_global_rect())})

func hover_system_entry() -> void:
    var button := find("SystemMenuEntry") as Button
    var motion := InputEventMouseMotion.new()
    motion.position = button.get_global_rect().get_center()
    motion.global_position = motion.position; motion.relative = Vector2(5,3)
    Input.parse_input_event(motion)
    var deadline := Time.get_ticks_msec() + 2000
    while Time.get_ticks_msec() < deadline:
        await process_frame
        for label in root.find_children("*", "Label", true, false):
            var popup := label.get_parent() as PopupPanel
            if popup == null or not popup.visible or label.text != button.tooltip_text: continue
            var box := popup.get_theme_stylebox("panel") as StyleBoxTexture
            check(box != null and box.texture != null, "mounted binding tooltip uses shared frame")
            if box == null: return
            var inner := Rect2(box.get_offset(), Vector2(popup.size) - box.get_minimum_size())
            check(label.get_theme_font_size("font_size") == (SettingsNav.BODY_SIZE if "\n" in label.text else SettingsNav.HINT_SIZE)
                and inner.encloses(shaped_bounds(label)), "mounted tooltip encloses the resolved glyphs")
            return
    check(false, "hover opens the actual binding tooltip")

func switch_language(cancel_key: int) -> void:
    for i in range(5):
        if selected_menu() == "Settings": break
        await key(KEY_DOWN)
    await key(KEY_ENTER)
    if settings().is_empty():
        check(false, "settled field Settings opens"); return
    var previous: String = settings().locale
    await select_setting("help")
    await key(KEY_ENTER)
    var help := find("ControlsHelpView")
    if help == null:
        check(false, "full controls Help opens"); return
    await key(KEY_LEFT)
    var page := observation(help, "ReadControlsHelpObservationJson")
    check(page.page == page.count - 1 and
        ("键盘" in page.body if previous == "zh-CN" else "keyboard" in page.body.to_lower()) and
        not ("七" in page.body or "7" in page.body), "name Help gives a short keyboard instruction")
    await key(cancel_key)
    for id in ["language", "apply"]:
        await select_setting(id); await key(KEY_ENTER)
    check(find("SettingsView") == null and selected_menu() == "Settings", "Apply restores host selection")
    await key(cancel_key)
    var changed: String = observation(host, "ReadSettingsHostObservationJson").applied.Language
    check(changed != previous, "Settings applied the other locale")
    field_chrome("after Apply " + changed)
    var caption := find("FieldMenuTitle") as Label
    check(("探索菜单" in caption.text) == (changed == "zh-CN"), "mounted caption uses applied language")

func run() -> void:
    if output.is_empty() or not OS.get_environment("SF2_SAVE_NAMESPACE").begins_with("issue1764-"):
        push_error("Select SF2_HOST_UI_OUTPUT and a fresh issue1764-* test slot copy")
        quit(2); return
    root.size = Vector2i(1920,1080)
    host = load("res://Main.tscn").instantiate(); root.add_child(host); await frames(12)
    await key(KEY_ENTER); await key(KEY_E); await key(KEY_DOWN)
    var choice := find("Continue") as Button
    check(choice.is_visible_in_tree() and choice.get_node("FocusMarker").is_visible_in_tree(),
        "Witch focus marker follows Continue")
    check(choice.get_theme_stylebox("normal") is StyleBoxFlat and choice.get_theme_stylebox("normal").border_width_left == 2, "selected Continue has focus outline")
    var reading := find("EntryActions") as ScrollContainer
    var hint := find("EntryHint") as Label
    check(reading.get_global_rect().end.y + 24 <= hint.get_global_rect().position.y,
        "Witch action list leaves room for the measured footer")
    await key(KEY_ENTER)
    if not await wait_slots("continue-slots"): finish(); return
    geometry("SlotWindow")
    await key(KEY_ENTER)
    var deadline := Time.get_ticks_msec() + 18000
    while not state().get("canWaitAtInput", false) and Time.get_ticks_msec() < deadline:
        await frames(3)
    if not state().get("canWaitAtInput", false):
        check(false, "Continue reaches usable field"); finish(); return
    await frames(8)
    field_chrome("keyboard at 1080p")
    corner_check()
    var speed_key := InputMap.action_get_events("sf2_accelerate").filter(func(e): return e is InputEventKey)[0] as InputEventKey
    await edge(speed_key.keycode, true)
    check(state().acceleration.rate == 1.5, "advertised keyboard hold accelerates field")
    await edge(speed_key.keycode, false)
    check(state().acceleration.rate == 1, "release returns normal field speed")
    var keyboard_caption: String = (find("FieldMenuEntry") as Label).text
    await pad(JOY_BUTTON_MISC1)
    check(hints().device == "pad" and (find("FieldMenuEntry") as Label).text != keyboard_caption,
        "native pad event changes the mounted action cue")
    field_chrome("pad")
    for binding in InputMap.action_get_events("sf2_accelerate"):
        if binding is InputEventJoypadMotion:
            var axis := binding.duplicate() as InputEventJoypadMotion
            axis.device = 0; Input.parse_input_event(axis); await frames()
            check(state().acceleration.rate == 1.5, "mapped pad axis accelerates")
            axis = axis.duplicate(); axis.axis_value = 0; Input.parse_input_event(axis); await frames()
            check(state().acceleration.rate == 1, "pad neutral restores speed")
    root.size = Vector2i(2560,1440); await frames(8)
    field_chrome("pad after resize")
    root.size = Vector2i(1920,1080); await frames(8)
    await key(KEY_F12); field_chrome("keyboard restored")
    var entry := find("FieldMenuShortcut") as Control
    await mouse(entry, true)
    root.size = Vector2i(2560,1440); await frames(4)
    root.size = Vector2i(1920,1080); await frames(4)
    await mouse(entry, false)
    check(not state().fieldMenu.visible, "relayout cancels pressed field entry even after return to original size")
    await mouse(entry, true)
    check(not state().fieldMenu.visible, "press waits for release")
    await mouse(entry, false)
    check(state().fieldMenu.visible, "complete field entry click opens commands")
    var cancel := InputMap.action_get_events("sf2_cancel").filter(func(e): return e is InputEventKey)[0] as InputEventKey
    await key(KEY_ENTER)
    var party_hint := find("PartyHint") as Label
    check(party_hint.get_theme_font_size("font_size") == SettingsNav.HINT_SIZE and
        root.get_visible_rect().encloses(party_hint.get_global_rect()), "member footer fits at fixed role size")
    check(not (find("ActionHintBar") as Control).is_visible_in_tree(), "member page retires field cues")
    check(party_hint.is_visible_in_tree() and (find("SystemMenuEntry") as Button).disabled,
        "member sheet owns input and disables system action")
    samples.append({"label":"member footer", "font":party_hint.get_theme_font_size("font_size"),
        "rect":rect(party_hint.get_global_rect()), "lines":party_hint.get_line_count()})
    await key(cancel.keycode)
    check(state().fieldMenu.visible, "Back from Member restores commands")
    await key(KEY_DOWN); await key(KEY_DOWN); await key(KEY_ENTER)
    await key(KEY_ENTER)
    var items: Dictionary = state().partyStatus.preparation
    check(items.get("stage") == "item-actions", "Item opens four labeled operations from the selected member")
    await key(cancel.keycode); await key(cancel.keycode)
    check(state().fieldMenu.visible and state().fieldMenu.index == 2, "Back restores the Item row")
    await key(cancel.keycode); await frames()
    check(not state().fieldMenu.visible and entry.is_visible_in_tree(), "mapped Back restores field entry")
    var system_entry := find("SystemMenuEntry") as Button
    await mouse(system_entry, true); await mouse(system_entry, false)
    check(selected_menu() == "Resume", "system menu opened at Resume")
    geometry("SystemMenuWindow")
    var bar_obs: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson")).actionBar
    check(bar_obs.visible and not bar_obs.menuVisible and bar_obs.secondaryVisible
        and not ("Adventure" in bar_obs.secondaryText) and not ("冒险" in bar_obs.secondaryText),
        "host cover takes over ActionHintBar and replaces field cues")
    await switch_language(cancel.keycode)
    check(find("SystemMenuView") == null and state().get("failure") == null, "system Back restores healthy field")
    await hover_system_entry()
    finish()
