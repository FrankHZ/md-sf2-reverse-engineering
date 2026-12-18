extends "res://probes/engine_demo_battle_ui_observation.gd"

# Serial production observation. Synthetic native events prove software routing, not physical hardware.
var hint_case := OS.get_environment("SF2_HINT_CASE")

func hints() -> Dictionary:
    return JSON.parse_string(host.call("ReadSettingsHostObservationJson")).hints

func action_bar() -> Dictionary:
    return JSON.parse_string(host.call("ReadSettingsHostObservationJson")).actionBar

func entry_state() -> Dictionary:
    return JSON.parse_string(host.find_child("SessionEntryView",true,false).call("ReadEntryObservationJson"))

func noise_button(device := 0, pressed := true) -> void:
    var e := InputEventJoypadButton.new(); e.device = device; e.button_index = JOY_BUTTON_MISC1; e.pressed = pressed
    Input.parse_input_event(e); await frames(2)

func pad(device := 0) -> void:
    await noise_button(device,true); await noise_button(device,false)

func keyboard(echo := false) -> void:
    var e := InputEventKey.new(); e.keycode = KEY_F12; e.pressed = true; e.echo = echo
    Input.parse_input_event(e); await frames(2)
    e = InputEventKey.new(); e.keycode = KEY_F12; e.pressed = false
    Input.parse_input_event(e); await frames(2)

func motion(at: Vector2, relative: Vector2, device := 0) -> void:
    var e := InputEventMouseMotion.new(); e.position = at; e.relative = relative; e.device = device
    Input.parse_input_event(e); await frames(2)

func axis(value: float) -> void:
    var e := InputEventJoypadMotion.new(); e.device = 0; e.axis = JOY_AXIS_TRIGGER_LEFT; e.axis_value = value
    Input.parse_input_event(e); await frames(2)

func menu_axis(value: float) -> void:
    var e := InputEventJoypadMotion.new(); e.device = 0; e.axis = JOY_AXIS_RIGHT_X; e.axis_value = value
    Input.parse_input_event(e); await frames(2)

func use_device(kind: String) -> void:
    if kind == "pad": await pad()
    else: await keyboard()

func noise_case() -> bool:
    await pad()
    if not expect(hints().device == "pad" and hints().layout == "position", "Unregistered native pad uses positional labels"): return false
    if OS.get_environment("SF2_HINT_NO_MENU_PAD") == "1":
        if not expect("Keyboard" in hints().compact.Menu or "键盘" in hints().compact.Menu, "Absent implicit Menu pad binding explicitly falls back to real keyboard key"): return false
    if not expect(not "South" in str(hints()) and not "East" in str(hints()) and not "input." in str(hints()), "Player labels contain no internal face enums or missing catalog keys"): return false
    await keyboard(true)
    await motion(Vector2(100,100),Vector2.ZERO)
    await motion(Vector2(101,100),Vector2(1,0))
    await motion(Vector2(120,100),Vector2(20,0),-1)
    var echo := InputEventAction.new(); echo.action = "sf2_confirm"; echo.pressed = true
    Input.parse_input_event(echo); await frames(2); Input.action_release("sf2_confirm")
    if not expect(hints().device == "pad", "Key echo, mouse micro-motion/emulated echo and action echo cannot switch hints"): return false
    await keyboard()
    await axis(0.12); await axis(0.49)
    if not expect(hints().device == "keyboard-mouse", "Axis drift below action dead zone cannot switch hints"): return false
    await axis(0.7)
    if not expect(hints().device == "pad", "Actual deflection crosses dead zone"): return false
    await keyboard(); await axis(0.9); await axis(0.48); await axis(0.52)
    if not expect(hints().device == "keyboard-mouse", "Held axis and threshold chatter do not steal keyboard hints"): return false
    await axis(0); await axis(0.8); await axis(0)
    await noise_button(0,true); await keyboard(); await noise_button(0,true)
    if not expect(hints().device == "keyboard-mouse", "Repeated held pad event cannot steal hints"): return false
    await noise_button(0,false); await pad(1)
    if not expect(hints().pad == 1, "Another controller on the same input family replaces active device identity"): return false
    Input.joy_connection_changed.emit(1,false); await frames(2)
    if not expect(hints().device == "keyboard-mouse", "Active disconnect falls back to keyboard without selecting an idle pad"): return false
    await pad(0)
    root.gui_embed_subwindows = false
    var focus_owner := Window.new(); focus_owner.size = Vector2i(160,100); focus_owner.position = Vector2i(-18000,-18000)
    root.add_child(focus_owner); focus_owner.show(); focus_owner.grab_focus(); await frames(15)
    if not expect(not root.has_focus() and focus_owner.has_focus(), "Another owned native window receives focus: root="+str(root.has_focus())+" other="+str(focus_owner.has_focus())+" embedded="+str(focus_owner.is_embedded())): return false
    await keyboard()
    if not expect(hints().device == "pad", "Unfocused input cannot switch hint ownership"): return false
    focus_owner.hide(); focus_owner.queue_free(); root.grab_focus(); await frames(15)
    if not expect(root.has_focus() and hints().device == "pad", "Native focus restoration retains device without automatic switch"): return false
    await motion(Vector2(300,300),Vector2.ZERO)
    if not expect(hints().device == "pad", "Restored mouse position with no relative motion cannot select a device"): return false
    await motion(Vector2(320,300),Vector2(20,0))
    return expect(hints().device == "keyboard-mouse", "Subsequent obvious movement selects keyboard/mouse")

func entry_case() -> bool:
    if not await noise_case(): return false
    await act("confirm"); await act("equipment")
    for i in range(50):
        if not entry_state().dialogue.moreBelow: break
        await act("confirm")
    if not expect(entry_state().stage == "menu", "Ordinary Witch reaches real journey menu"): return false
    var before := entry_state()
    await pad()
    var after := entry_state()
    samples.append({"label":"witch-pad","entry":after,"hints":hints()})
    if not expect(after.page == before.page and after.titleSelection == before.titleSelection and after.dialogue.scroll == before.dialogue.scroll, "Device refresh preserves Witch page, reading and selection"): return false
    var down := InputEventJoypadButton.new(); down.button_index = JOY_BUTTON_DPAD_DOWN; down.pressed = true
    Input.parse_input_event(down); await frames(2)
    Input.parse_input_event(down.duplicate()); await frames(2)
    if not expect(entry_state().titleSelection == 1, "One held pad edge moves focus exactly once"): return false
    down = down.duplicate(); down.pressed = false; Input.parse_input_event(down); await frames(2)
    route = "pad"; events.clear(); bind_events(); await act("up"); await act("confirm")
    var deadline := Time.get_ticks_msec()+15000
    while host.find_child("SaveSlotView",true,false) == null and Time.get_ticks_msec()<deadline: await process_frame
    var slots := host.find_child("SaveSlotView",true,false)
    if not expect(slots != null, "Real New Game admission opens disposable slots"): return false
    while "loading" in str(JSON.parse_string(slots.call("ReadSaveObservationJson"))).to_lower() and Time.get_ticks_msec()<deadline: await process_frame
    var slot_before: Dictionary = JSON.parse_string(slots.call("ReadSaveObservationJson"))
    await keyboard()
    if not expect(JSON.parse_string(slots.call("ReadSaveObservationJson")).selected == slot_before.selected, "Slots update without changing selected destination"): return false
    if not expect(slots.find_child("SlotHint",true,false) == null and action_bar().visible, "Slots retired SlotHint and use ActionHintBar"): return false
    samples.append({"label":"slots-keyboard","hint":action_bar().summary,"hints":hints()})
    route = "keyboard"; events.clear(); bind_events(); await act("confirm")
    var name := host.find_child("NameEntryView",true,false)
    if not expect(name != null, "Ordinary slot choice reaches physical-keyboard naming"): return false
    var original: Dictionary = JSON.parse_string(name.call("ReadNameObservationJson"))
    await pad()
    var current: Dictionary = JSON.parse_string(name.call("ReadNameObservationJson"))
    if not expect(current.inputMode == "keyboard" and current.keyboard and current.draft == original.draft, "Pad hint change cannot edit name or steal editor focus"): return false
    samples.append({"label":"physical-keyboard-name","name":current})
    await tap(KEY_ESCAPE)
    return expect(host.find_child("NameEntryView",true,false) == null, "Physical Escape returns freely without publishing a save")

func field_case() -> bool:
    var initial := state()
    await act("menu")
    await menu_axis(0.7) # Same mapped Menu action closes it.
    await menu_axis(0.49); await menu_axis(0.52)
    if not expect(host.find_child("SystemMenuView",true,false) == null, "One deflection with dead-zone chatter cannot execute Menu twice"): return false
    await menu_axis(0); await menu_axis(0.7); await menu_axis(0)
    var menu := host.find_child("SystemMenuView",true,false)
    if not expect(menu != null, "Clear neutral rearms mapped Menu exactly once"): return false
    if not expect(menu.find_child("SystemMenuHint",true,false) == null, "System menu retired SystemMenuHint"): return false
    await pad()
    var pad_hint: String = action_bar().summary + " | " + action_bar().secondaryText
    await keyboard()
    var key_hint: String = action_bar().summary + " | " + action_bar().secondaryText
    if not expect(action_bar().visible and pad_hint != key_hint and not key_hint.is_empty(), "Mounted system ActionHintBar immediately uses active installed binding"): return false
    # Real Settings and Help, then real swap Apply. No binding capture or product API is added.
    await act("down"); await act("down"); await act("confirm")
    var settings := host.find_child("SettingsView",true,false)
    if not expect(settings != null, "Legal field Settings opens"): return false
    if not expect(await preload("res://probes/settings_navigation.gd").setting(settings,"help"), "Controls → Help reachable"): return false
    await act("confirm")
    var help := host.find_child("ControlsHelpView",true,false)
    if not expect(help != null, "Existing complete on-demand Help remains accessible"): return false
    await act("down")
    var help_before: Dictionary = JSON.parse_string(help.call("ReadControlsHelpObservationJson"))
    var bar_before: String = action_bar().summary + " | " + action_bar().secondaryText
    await pad()
    var help_after: Dictionary = JSON.parse_string(help.call("ReadControlsHelpObservationJson"))
    var bar_after: String = action_bar().summary + " | " + action_bar().secondaryText
    if not expect(help.find_child("HelpHint",true,false) == null and help_after.page == help_before.page and help_after.scroll == help_before.scroll and bar_after != bar_before, "Help changes ActionHintBar cue without resetting reading page or scroll"): return false
    if not expect(" / " in help_after.body, "Full Help retains alternative bindings for both devices"): return false
    samples.append({"label":"help-active-pad","help":help_after})
    await act("cancel")
    if not expect(await preload("res://probes/settings_navigation.gd").setting(settings,"convention"), "Confirm convention reachable"): return false
    await act("confirm") # Confirm/Cancel swap draft
    if not expect(await preload("res://probes/settings_navigation.gd").setting(settings,"apply"), "Apply reachable"): return false
    var old_confirm: InputEvent = events.confirm.duplicate()
    old_confirm.pressed = true; Input.parse_input_event(old_confirm); await frames(2)
    if not expect(JSON.parse_string(host.call("ReadSettingsHostObservationJson")).applied.ConfirmCancel == "swapped", "Ordinary Settings Apply publishes actual swapped mappings"): return false
    old_confirm.pressed = false; Input.parse_input_event(old_confirm); await frames(4)
    events.clear(); bind_events()
    if not expect(host.find_child("SettingsView",true,false) == null and menu.is_visible_in_tree(), "Apply's old confirmation cannot also activate the returned menu"): return false
    await pad(); await keyboard()
    if not expect(hints().compact.Confirm == OS.get_keycode_string(events.confirm.keycode), "Hint follows actual remapped/swapped InputMap after Apply"): return false
    samples.append({"label":"system-applied","hint":action_bar().summary,"hints":hints()})
    await act("cancel")
    if not expect(state().map == initial.map and state().party == initial.party and state().gold == initial.gold and state().flags == initial.flags and state().entities[0].x == initial.entities[0].x and state().entities[0].y == initial.entities[0].y, "Modal/Help/remapping round trip leaves gameplay unchanged"): return false
    if hint_case == "menu": return true
    for action in ["down","right"]:
        if not await wait_for(func(s):return s.canWaitAtInput,"legal source approach"): return false
        await act(action)
    var deadline := Time.get_ticks_msec()+45000
    while Time.get_ticks_msec()<deadline:
        var s := state()
        if s.wait == "ChoiceWait" and s.canWaitForChoice and not s.choiceRequiresRelease: break
        if s.visibleCharacters >= 0 and s.visibleCharacters < s.totalCharacters or s.dialoguePanel.moreBelow or s.canWaitForText or s.get("w1") != null and s.w1.AtInput:
            var before := s
            await pad()
            if not expect(state().token == before.token and state().dialoguePanel.scroll == before.dialoguePanel.scroll, "Story device switch cannot acknowledge or reset reading"): return false
            samples.append({"label":"story-pad","panel":state().dialoguePanel,"hints":hints()})
            await act("confirm")
        else: await process_frame
    var question := state()
    samples.append({"label":"source-question-boundary","state":question})
    if not expect(question.wait == "ChoiceWait" and question.canWaitForChoice, "Real source question reaches legal choice"): return false
    await pad(); await keyboard()
    if not expect(state().choice == question.choice and state().dialoguePanel.scroll == question.dialoguePanel.scroll, "Choice and reading position survive pure device switch"): return false
    var choice_bar := action_bar()
    if not expect(choice_bar.visible and ("No" in choice_bar.summary or "否" in choice_bar.summary), "Choice ActionHintBar explicitly names effective Cancel=No"): return false
    samples.append({"label":"choice","panel":state().dialoguePanel,"hints":hints()})
    await act("cancel")
    return expect(not state().flags.has(question.choice.ResultFlag), "Mapped Cancel still answers No without a second confirmation")

func reading_case() -> bool:
    for action in ["down","right"]:
        if not await wait_for(func(s):return s.canWaitAtInput,"source reading approach"): return false
        await act(action)
    var deadline := Time.get_ticks_msec()+20000
    while Time.get_ticks_msec()<deadline:
        var s := state()
        if s.dialoguePanel.visible and s.totalCharacters > 10 and s.visibleCharacters >= 0 and s.visibleCharacters < s.totalCharacters:
            samples.append({"label":"partial-reader","panel":s.dialoguePanel,"characters":s.visibleCharacters,"total":s.totalCharacters})
            var bar_before := action_bar()
            if not expect(bar_before.visible and ("Reveal" in bar_before.summary or "显示全文" in bar_before.summary), "Actual partial text advertises its Reveal step in ActionHintBar"): return false
            var scroll: float = s.dialoguePanel.scroll
            await pad()
            var bar_pad := action_bar()
            if not expect(state().dialoguePanel.scroll == scroll and hints().compact.Confirm in bar_pad.summary, "Partial reader gets active pad Reveal cue without resetting reading"): return false
            await act("confirm")
            var after := state()
            samples.append({"label":"real-reveal","before":s.dialoguePanel,"after":after.dialoguePanel,"hints":hints()})
            return expect(after.token != s.token and (after.visibleCharacters < 0 or after.visibleCharacters >= after.totalCharacters), "Ordinary source reading preserves the accepted one-fresh-Confirm reveal/continue boundary")
        await process_frame
    return expect(false,"Source approach reaches a real partially revealed message")

func recovery_case() -> bool:
    var before := state()
    if OS.get_environment("SF2_HINT_NO_MENU_PAD") == "1":
        await pad(); await keyboard()
        var entry := host.find_child("SystemMenuEntry",true,false)
        if not expect("\n" in entry.tooltip_text and hints().compact.Menu in entry.tooltip_text, "Host entry retains pad-unavailable explanation after active-device refresh"): return false
    root.size = Vector2i(1280,720); await frames(8)
    var recovery := host.find_child("WindowRecoveryView",true,false)
    if not expect(recovery != null, "Actual undersized client mounts existing recovery"): return false
    if not expect(recovery.find_child("RecoveryHint",true,false) == null, "Recovery retired RecoveryHint"): return false
    await pad()
    var pad_text: String = action_bar().summary + " | " + action_bar().secondaryText
    await keyboard()
    if not expect(action_bar().visible and (action_bar().summary + " | " + action_bar().secondaryText) != pad_text, "Mounted recovery ActionHintBar refreshes without selecting recovery actions"): return false
    await act("cancel")
    var quit_panel := host.find_child("WindowQuitView",true,false)
    if not expect(quit_panel != null, "Recovery Quit opens its actual confirmation"): return false
    var original: Dictionary = JSON.parse_string(quit_panel.call("ReadSaveObservationJson"))
    await pad()
    pad_text = action_bar().summary + " | " + action_bar().secondaryText
    await keyboard()
    var current: Dictionary = JSON.parse_string(quit_panel.call("ReadSaveObservationJson"))
    if not expect(quit_panel.find_child("SlotHint",true,false) == null and current.selected == 0 and current.message == original.message and (action_bar().summary + " | " + action_bar().secondaryText) != pad_text,
            "Recovery Quit ActionHintBar refreshes while retaining safe Cancel and unsaved warning"): return false
    samples.append({"label":"recovery-quit","confirmation":current,"hints":hints()})
    await act("cancel")
    root.size = Vector2i(1920,1080); await frames(8)
    return expect(host.find_child("WindowRecoveryView",true,false) == null and state().map == before.map and state().party == before.party,
        "Recovery Cancel and usable-size return preserve the field caller")

func battle_case() -> bool:
    if not await enter_battle(): return false
    await wait_for(func(_s):return board().settled,"initial board")
    await act("confirm")
    var before := state()
    var baseline := resources(before)
    await pad()
    var menu: Dictionary = state().menu
    if not expect(menu.page == before.menu.page and menu.command == before.menu.command and resources(state()) == baseline, "Pad switch preserves live command, resources and turn"): return false
    var pad_bar := action_bar()
    if not expect(pad_bar.visible and hints().compact.Confirm in pad_bar.summary and not "South" in pad_bar.summary, "Production battle ActionHintBar uses active pad labels"): return false
    for row in menu.layout.descriptionLabels:
        if not expect(inside(row.rect), "Actual pad main footer remains inside viewport"): return false
    route = "pad"; events.clear(); bind_events(); await act("attack")
    if not expect(state().menu.page == "Target", "Real pad chooses Attack once"): return false
    await wait_for(func(_s):return board().settled,"target board")
    var chosen: String = state().candidate
    var actor: Dictionary = state().actors.filter(func(a):return a.id == chosen)[0]
    var point := cell_point(actor.x,actor.y)
    await motion(point,Vector2(8,0))
    if not expect(hints().device == "keyboard-mouse" and state().scene.phase == null and resources(state()) == baseline, "Obvious mouse aim changes prompt and only previews target"): return false
    var mouse_bar := action_bar()
    if not expect(mouse_bar.visible and ("L-Click" in mouse_bar.summary or "左键" in mouse_bar.summary or hints().compact.Confirm in mouse_bar.summary), "Battle target ActionHintBar refreshes on mouse aim"): return false
    samples.append({"label":"target-mouse","menu":state().menu,"hints":hints()})
    for row in state().menu.layout.descriptionLabels:
        if not expect(inside(row.rect),"Active target description/hint fits viewport"): return false
    await mouse(point,true)
    if not expect(state().scene.phase == null, "Pointer press alone cannot execute"): return false
    await mouse(point,false)
    return expect(state().scene.phase != null and not state().menu.visible, "One complete legal target click executes exactly once through original path")

const TYPE_NAV = preload("res://probes/settings_navigation.gd")

func type_label(mark: String, owner: Control, label: Label, expected: int) -> bool:
    var frame := owner.get_global_rect()
    var body := label.get_global_rect()
    var size_ := label.get_theme_font_size("font_size")
    var font := label.get_theme_font("font")
    var glyphs := Rect2()
    var complete := true
    for i in label.text.length():
        if label.text[i].strip_edges().is_empty(): continue
        var character := label.get_global_transform() * label.get_character_bounds(i)
        complete = complete and character.has_area() and font.has_char(label.text.unicode_at(i))
        if character.has_area(): glyphs = glyphs.merge(character) if glyphs.has_area() else character
    samples.append({"label":mark,"text":label.text,"size":size_, "glyphs":str(glyphs),"completeGlyphs":complete,
        "lines":label.get_line_count(),"frame":str(frame),"textRect":str(body)})
    return expect(owner.is_visible_in_tree() and label.is_visible_in_tree() and not label.text.is_empty()
        and size_ == expected and root.get_visible_rect().encloses(frame) and frame.grow(1).encloses(body)
        and body.size.y + 1 >= label.get_combined_minimum_size().y
        and complete and glyphs.has_area() and body.grow(1).encloses(glyphs), mark + ": mounted type and glyph bounds")

func appearance_type_case() -> bool:
    if not await settled(): return false
    var origin: int = int(state().previewX)
    var refused := false
    for step in range(10):
        var before := state()
        await act("left")
        var after := state()
        if after.failure != null:
            samples.append({"label":"legal-range-refusal","failure":after.failure,
                "feedbackVisible":after.feedbackVisible,"menu":after.menu.visible})
            if not expect(after.failureKind == "IllegalCommand" and before.revision == after.revision
                and before.previewX == after.previewX and before.previewY == after.previewY,
                "Real range refusal keeps the accepted preview"): return false
            if not expect(after.menu.visible and not after.menu.layout.detail.is_empty() and not after.feedbackVisible,
                "The visible movement menu owns its refusal"): return false
            refused = true
            break
        if not await settled(): return false
    if not expect(refused,"Ordinary board input reaches the range refusal"): return false
    # Undo the accepted left previews with legal Right input, before the fixture's Up/Stay.
    for x in range(int(state().previewX), origin):
        await act("right")
        if not await settled(): return false
        if not expect(int(state().previewX) == x + 1, "Legal Right clears the refusal and restores the preview"): return false
    await act("up")
    if not await settled(): return false
    if not await type_stay(): return false
    var appeared := {}
    var deadline := Time.get_ticks_msec()+12000
    while Time.get_ticks_msec() < deadline and not ended:
        var s := state()
        if not expect(s.failure == null,"Healthy appearance delivery"): return false
        if s.appearance.noticeVisible and not appeared.has(s.appearance.actor):
            var notice := view.find_child("AppearanceNotice",true,false) as Control
            if not type_label("appearance-"+str(s.appearance.actor),notice,notice.get_node("Help") as Label,36): return false
            if not expect(s.stage == null and not s.menu.visible,"Appearance owns presentation until the receipt"): return false
            appeared[s.appearance.actor] = true
        if s.stage == "Movement" and int(s.round) == 2 and not s.appearance.active:
            if not expect(appeared.keys() == ["returner","hidden"],"Both notices precede round two control"): return false
            await act("confirm")
            if not expect(state().stage == "ActionChoice","Fresh Confirm enters the real battle actions"): return false
            await act("cancel")
            return await settled()
        if s.scene.get("requiresAcknowledgement",false) or s.scene.phase in ["ActionMessage","ResultMessage","DeathMessage","RewardMessage","GrowthMessage","GoldMessage"]:
            await act("confirm")
        else: await process_frame
    return expect(false,"Finite appearance delivery reaches usable control")

func return_type_case() -> bool:
    if not await wait_for(func(s): return s.get("canWaitAtInput",false),"Ordinary quay control"): return false
    var quay := state()
    await act("confirm")
    var caller := state()
    if not expect(caller.get("map") != quay.map or caller.get("wait") != null or caller.has("stage"),
            "Real Talk enters the authored arena continuation"): return false
    var attacked := false
    var received_victory := false
    var sampled_status := false
    var deadline := Time.get_ticks_msec()+35000
    while Time.get_ticks_msec() < deadline and not ended:
        var s := state()
        if not expect(s.get("failure") == null and s.get("scene",{}).get("error") == null,
                "Healthy authored return"): return false
        if attacked and s.get("mode") == "Exploration" and s.get("wait") == "DialogueWait":
            received_victory = true
            if not sampled_status:
                var panel := view.find_child("DialoguePanel",true,false) as Control
                var status := panel.find_child("DialogueStatus",true,false) as Label
                if status.is_visible_in_tree():
                    if not type_label("return-dialogue-status",panel,status,36): return false
                    sampled_status = true
        if attacked and s.get("canWaitAtInput",false) and not s.get("battleMounted",true):
            await frames(2) # Let the mounted HBox and copy column sort at the restored caller.
            s = state()
            if not expect(received_victory and s.get("failure") == null and s.get("sessionId") == quay.sessionId
                    and s.get("map") == "arena" and s.get("canWaitAtInput",false)
                    and s.flags.any(func(flag): return int(flag) == 501) and int(s.gold) == 84,
                    "Same-session victory program has returned the arena to field input"): return false
            var footer := host.find_child("ActionHintBar",true,false) as Control
            var capsule := footer.find_child("HintCapsule",true,false) as PanelContainer
            var notice := capsule.find_child("ActionStatusNotice",true,false) as Label
            var items_row := capsule.find_child("HintItems",true,false) as Control
            var shortcut := footer.find_child("FieldMenuShortcut",true,false) as Control
            var binding := shortcut.find_child("FieldMenuEntry",true,false) as Label
            var title := shortcut.find_child("FieldMenuTitle",true,false) as Label
            samples.append({"label":"return-ready","map":s.map,"wait":s.wait,"gold":s.gold,
                "notice":s.returnNotice,"client":str(DisplayServer.window_get_size(root.get_window_id())),
                "viewport":str(root.get_visible_rect()),"dialogueStatusSeen":sampled_status})
            if not expect(s.returnNotice is String and not s.returnNotice.is_empty() and s.returnNotice == notice.text
                    and not s.dialoguePanel.visible and s.fieldMenu.entryVisible,
                    "Victory text gives way to the mounted ready notice and shortcut"): return false
            if not type_label("return-body",capsule,notice,29): return false
            if not type_label("return-shortcut-binding",shortcut,binding,29): return false
            if not type_label("return-shortcut-title",shortcut,title,36): return false
            var frame := capsule.get_global_rect()
            var style := capsule.get_theme_stylebox("panel")
            var inner := Rect2(frame.position + style.get_offset(), frame.size - style.get_minimum_size())
            var rows := [notice.get_global_rect(),items_row.get_global_rect()]
            if not expect(rows.all(func(row): return inner.grow(1).encloses(row))
                    and rows[0].end.y <= rows[1].position.y + 1 and not rows[0].intersects(rows[1])
                    and not frame.intersects(shortcut.get_global_rect())
                    and not binding.get_global_rect().intersects(title.get_global_rect()),
                    "Notice and hint items stack inside the capsule without covering the shortcut"): return false
            var traveler: Dictionary = s.entities.filter(func(e): return e.id == "traveler")[0]
            await act("left")
            var moved := func(current: Dictionary) -> bool:
                if not current.get("canWaitAtInput",false): return false
                for entity in current.entities:
                    if entity.id == "traveler":
                        return int(entity.x) == int(traveler.x) - 384 and int(entity.y) == int(traveler.y) and not entity.moving
                return false
            if not await wait_for(moved, "Fresh input moves the returned field"): return false
            samples.append({"label":"fresh-left","sessionId":state().sessionId,"notice":state().returnNotice})
            return expect(state().returnNotice.is_empty(), "Fresh Left releases the ephemeral notice")
        if s.get("stage") == "Movement" and s.get("movement") == null and not attacked:
            await act("confirm")
            if not expect(state().stage == "ActionChoice", "Real Confirm opens the gate attack"): return false
            await act("attack")
            for attempt in range(4):
                var target := state()
                if not expect(target.get("failure") == null and target.get("stage") in ["TargetChoice","CommitReady"],
                        "Legal Attack opens the gate target owner"): return false
                if target.get("target") == "enemy": break
                await act("target")
            var gate := state()
            samples.append({"label":"gate-target","stage":gate.get("stage"),"target":gate.get("target"),"failure":gate.get("failure")})
            if not expect(gate.get("failure") == null and gate.get("target") == "enemy",
                    "Ordinary target selection reaches the gate"): return false
            await act("confirm")
            if not expect(state().get("scene",{}).get("phase") != null, "Gate attack enters ordinary playback"): return false
            attacked = true
        elif s.get("canWaitForText",false) or s.get("wait") in ["DialogueWait","FieldTextWait","W1TextWait"] \
            or s.get("scene",{}).get("requiresAcknowledgement",false) \
            or s.get("scene",{}).get("phase") in ["ActionMessage","ResultMessage","DeathMessage","RewardMessage","GrowthMessage","GoldMessage"]:
            await act("confirm")
        else: await process_frame
    var terminal := state()
    samples.append({"label":"return-deadline", "map":terminal.get("map"),"wait":terminal.get("wait"),
        "stage":terminal.get("stage"),"actor":terminal.get("actor"),"failure":terminal.get("failure"),
        "scenePhase":terminal.get("scene",{}).get("phase"),"returnNotice":terminal.get("returnNotice")})
    return expect(false,"Bounded authored outcome reaches the field")

func type_stay() -> bool:
    await act("confirm")
    if not expect(state().stage == "ActionChoice", "Real Confirm opens the action stage"): return false
    await TYPE_NAV.tap(self,"stay")
    return expect(state().get("stage") != "ActionChoice" and state().get("failure") == null,
        "Installed Stay commits once from the authorized stage")

func type_quit() -> void:
    await act("menu")
    var quit_button := host.find_child("SystemQuit",true,false) as Control
    if not expect(quit_button != null and quit_button.is_visible_in_tree(),"Ordinary Quit is reachable"): return
    var point := root.get_stretch_transform() * quit_button.get_global_rect().get_center()
    await mouse(point,true); await mouse(point,false)
    var quit_panel := host.find_child("SaveSlotView",true,false)
    if not expect(quit_panel != null, "Ordinary Quit confirmation mounted"): return
    var quit_state: Dictionary = JSON.parse_string(quit_panel.call("ReadSaveObservationJson"))
    if not expect(quit_state.state == "confirm-quit" and int(quit_state.selected) == 0,
            "Ordinary Quit starts at Cancel"): return
    await act("down")
    quit_state = JSON.parse_string(quit_panel.call("ReadSaveObservationJson"))
    if not expect(int(quit_state.selected) == 1, "Down focuses the actual Quit choice"): return
    var file := FileAccess.open(OS.get_environment("SF2_VIEWPORT_OUTPUT"),FileAccess.WRITE)
    if not expect(file != null,"Explicit receipt destination"): return
    samples.append({"label":"ordinary-quit","checks":checks})
    file.store_string(JSON.stringify({"passed":true,"failures":failures,"samples":samples,
        "elapsedMs":Time.get_ticks_msec()-began}))
    file.close()
    await act("confirm")
    expect(false,"Ordinary Quit did not exit")


func run() -> void:
    root.size = Vector2i(1920,1080); root.position = Vector2i(-20000,-20000)
    host = load("res://Main.tscn").instantiate(); root.add_child(host); root.grab_focus(); await frames(8)
    if not expect(root.has_focus(),"Owned native window has actual focus"): return
    route = "keyboard"; bind_events()
    if hint_case in ["reading-appearance","reading-return"]:
        if not expect(OS.get_environment("SF2_SAVE_NAMESPACE").begins_with("issue2457-")
            and not OS.get_environment("SF2_VIEWPORT_OUTPUT").is_empty(),"Disposable typography run"): return
        var completed := await appearance_type_case() if hint_case == "reading-appearance" else await return_type_case()
        if completed: await type_quit()
        if not ended: finish(false)
        return
    events.equipment = InputMap.action_get_events("sf2_equipment").filter(func(e):return e is InputEventKey)[0]
    samples.append({"label":"native-device-boundary","connected":Input.get_connected_joypads(),"hints":hints()})
    if hint_case == "entry": finish(await entry_case()); return
    if not expect(host.call("StartPreVoyageLocalizationObservation",OS.get_environment("SF2_COMPACT_START")) == "started","Registered full-world prelaunch input admits"): return
    if hint_case == "reading": finish(await reading_case()); return
    if hint_case == "recovery": finish(await recovery_case()); return
    finish(await field_case() if hint_case in ["field","menu"] else await battle_case())
