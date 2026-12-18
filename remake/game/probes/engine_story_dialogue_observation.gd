extends "res://probes/engine_world_viewport_observation.gd"

const SettingsNav = preload("res://probes/settings_navigation.gd")

# Semantic checkpoints only. Ordinary mapped events; no session setters/completions.
var receipts: Array = []
var last_sequence := -1
var placement := ""
var text_window := false

func observe_node(node: Node) -> void:
    if node.has_signal("SessionResultObserved"):
        node.connect("SessionResultObserved", on_result)
    if case_name == "private-portraits" and node.has_signal("ResourceDrawObserved"):
        node.connect("ResourceDrawObserved", func(): pass)

func on_result(json: String) -> void:
    var result: Dictionary = JSON.parse_string(json)
    for event in result.get("observations", []):
        if int(event.Sequence) <= last_sequence: continue
        if event.Kind in ["text-w2-accepted", "text-revealed", "dialogue-acknowledged", "choice-selected", "choice-returned", "presentation-completed", "region-program-started"] or event.Kind.begins_with("choice-"):
            if receipts.size() < 100: receipts.append(event)
        last_sequence = int(event.Sequence)

func sample(label: String) -> Dictionary:
    var s := state()
    var compact := {}
    for name in ["sessionId","revision","mode","stage","actor","map","wait","token","stop","failure","failureVisible","canWaitAtInput","canWaitForText","canWaitForChoice","choiceRequiresRelease","gameplayHeld","visibleCharacters","totalCharacters","textId","dialogue","help","dialoguePanel","portraitId","portraitFlags","portraitWork","portraitProjection","portraitResourceProjection","textWindow","portraitWindow","choice","choiceProjection","flags","viewport","mapViewport","worldGeometry","story","cameraFocus","entrySkip","skipRequiresRelease","simulationTick"]:
        if s.has(name): compact[name] = s[name]
    if s.get("failure") != null:
        compact["failureLabels"] = []
        for label_node in host.find_children("*","Label",true,false):
            if label_node.is_visible_in_tree(): compact.failureLabels.append(label_node.text)
    samples.append({"label":label,"state":compact})
    return s

func action_bar() -> Dictionary:
    return JSON.parse_string(host.call("ReadSettingsHostObservationJson")).actionBar

func rect(d: Dictionary) -> Rect2:
    return Rect2(d.x,d.y,d.width,d.height)

func layout(s: Dictionary) -> bool:
    var p: Dictionary = s.dialoguePanel if s.has("dialoguePanel") else s.story.panel
    if not check(p.fontSize == SettingsNav.BODY_SIZE and p.visible, "Visible dialogue at the installed reading size"): return false
    if not check(Rect2(32,32,1856,1016).encloses(rect(p.panel)), "Panel inside safe area"): return false
    if not check(rect(p.panel).encloses(rect(p.body)), "Body inside panel"): return false
    var bar := action_bar()
    if bar.visible:
        if not check(not rect(p.panel).intersects(rect(bar.rect)), "Dialogue panel clears ActionHintBar"): return false
    if p.choicesVisible:
        if not check(rect(p.panel).encloses(rect(p.choice)) and not rect(p.choice).intersects(rect(p.body)), "Attached choices clear of text"): return false
    if p.portraitVisible:
        if not check(p.portraitAboveFrame and p.portraitTexture != null and rect(p.panel).encloses(rect(p.portrait)), "Actual portrait child above frame and inside panel"): return false
        if not check(not rect(p.portrait).intersects(rect(p.body)), "Portrait clear of body"): return false
    if s.has("worldGeometry"):
        if not check(s.viewport.width == 1920 and s.viewport.height == 1080 and s.worldGeometry.cellSize == 96 and s.mapViewport == s.viewport, "World stays at accepted geometry"): return false
    return true

func ready_text() -> bool:
    return await wait_for(func(s): return s.visibleCharacters < 0 or s.visibleCharacters >= s.totalCharacters, "actual reveal", 8.0)

func continue_text() -> bool:
    var s := state()
    if s.visibleCharacters >= 0 and s.visibleCharacters < s.totalCharacters:
        if not await tap(KEY_ENTER): return false
    return await tap(KEY_ENTER)

func run() -> void:
    root.size = Vector2i(1920,1080)
    if case_name == "private-portraits":
        var inputs := {}
        for suffix in ["BATTLE01_DATA","BATTLE01_SCENE","BATTLE01_TERRAIN"]:
            var path := OS.get_environment("SF2_PRIVATE_"+suffix)
            inputs[suffix] = {"length":path.length(),"exists":FileAccess.file_exists(path)}
        samples.append({"label":"private-input-availability","inputs":inputs})
    node_added.connect(observe_node)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    root.grab_focus()
    await frames(6)
    state()
    await frames(4)
    if not await focus(): return
    if case_name in ["reader-source-yes", "reader-source-no", "reader-battle-failure"]:
        await remaining_reader()
    elif case_name in ["reader-choice", "reader-failure"]:
        await field_reader()
    elif case_name == "private-portraits":
        await portrait_pixels()
    elif case_name.begins_with("private"):
        await private_scene()
    elif case_name == "skip":
        await skip_entry()
    elif case_name == "battle":
        await battle_story()
    else:
        await authored()

# Read-only texture comparison against private expected pixels derived from the accepted
# ROM window layouts and decoded tiles. The pre-start diagnostic caller opens six windows;
# all animation, reveal, close and input transitions still use the ordinary session.
func portrait_pixels() -> void:
    var expected_path := OS.get_environment("SF2_PORTRAIT_EXPECTED")
    var expected: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(expected_path))
    var seen := {}
    var windows := {}
    var previous_texture := ""
    if not await wait_for(func(s): return s.get("canWaitAtInput",false), "portrait approach"): return
    await tap(KEY_DOWN)
    if not await wait_for(func(s): return s.canWaitAtInput, "portrait approach settled"): return
    await tap(KEY_RIGHT)
    sample("portrait-zone-entered")
    var last_boundary := ""
    var started := Time.get_ticks_msec()
    var deadline := Time.get_ticks_msec()+60000
    while Time.get_ticks_msec() < deadline:
        if not await focus(): return
        var s := state()
        var boundary := str(s.wait)+":"+str(s.textId)+":"+str(s.portraitId)
        if boundary != last_boundary:
            sample("portrait-boundary-"+boundary)
            last_boundary = boundary
        if seen.is_empty() and Time.get_ticks_msec()-started > 8000:
            sample("portrait-not-mounted")
            fail("No mounted portrait after eight seconds"); return
        if not check(s.failure == null, "Healthy portrait caller"): return
        var resource = s.get("portraitResourceProjection")
        var panel: Dictionary = s.dialoguePanel
        if panel.portraitVisible and resource != null:
            var selector: Dictionary = resource.selector
            var key := "%d:%d:%d:%d" % [selector.portrait,int(selector.mirror),int(selector.eyes),int(selector.mouth)]
            var portrait := view.find_child("Portrait",true,false) as TextureRect
            if not check(portrait != null and portrait.texture != null, "Actual mounted portrait texture"): return
            # C# exposes the unsigned object ID as text; GDScript's signed ID can wrap.
            if panel.portraitTexture != resource.resourceIdentity:
                await process_frame
                continue
            if not seen.has(key):
                var actual := portrait.texture.get_image()
                sample("portrait-pixels-"+key)
                if not check(actual.get_size() == Vector2i(48,64), "Complete 48x64 source window texture: "+key): return
                if not check(expected.has(key) and actual.get_data() == Marshalls.base64_to_raw(expected[key]), "All mounted RGBA pixels match source layout including bottom row: "+key): return
                if not layout(s): return
                if not check(rect(panel.portrait).size == Vector2(192,256), "Uniform 4x portrait scale"): return
                if not check(resource.width == 48 and resource.height == 64 and s.portraitProjection.mirrored == selector.mirror, "Draw/resource geometry and mirror agree"): return
                seen[key] = true
            previous_texture = str(resource.resourceIdentity)
            windows["%d:%d" % [selector.portrait,int(selector.mirror)]] = true
        if s.canWaitAtInput and windows.size() == 6:
            for id in [1,2,40]:
                for mirror in [0,1]:
                    var mouth := {}
                    var eyes := {}
                    for key in seen:
                        var parts := str(key).split(":")
                        if int(parts[0]) == id and int(parts[1]) == mirror:
                            eyes[parts[2]] = true; mouth[parts[3]] = true
                    if not check(mouth.size() == 2 and (id == 40 or eyes.size() == 2), "Natural eye/mouth coverage on both sides: %d:%d" % [id,mirror]): return
            sample("portrait-closed-fresh-control")
            if not check(not panel.visible and not panel.portraitVisible and not previous_texture.is_empty(), "Portrait windows close after real acknowledgements"): return
            await tap(KEY_DOWN)
            if not await wait_for(func(x): return x.canWaitAtInput, "fresh portrait field command"): return
            sample("portrait-fresh-movement")
            finish(true); return
        if s.canWaitForText:
            await tap(KEY_ENTER)
        else: await process_frame
    sample("portrait-deadline")
    fail("Portrait pixel observation deadline")

# Direct mounted reader observations. The authored package still owns all waits and outcomes.
func field_reader() -> void:
    var client := native_reading_sample(self, "reader-native")
    samples.append(client)
    if not check(client.valid and client.focused and client.client == [1920,1080], "Focused native 1920x1080 client"): return
    var keys := {"confirm":KEY_ENTER,"cancel":KEY_ESCAPE,"right":KEY_RIGHT,"left":KEY_LEFT,"up":KEY_UP,"down":KEY_DOWN}
    for action in keys:
        var event := InputEventKey.new()
        event.keycode = keys[action]
        if not check(InputMap.event_is_action(event, "sf2_" + action), "Installed " + action + " binding"): return
    samples.append({"label":"reader-bindings","keys":keys})
    if not await wait_for(func(s): return s.get("canWaitAtInput",false), "authored quay ready"): return
    var initial := sample("reader-field")
    if not await open_invitation(): return
    if case_name == "reader-failure":
        await stopped_reader()
    else:
        await choice_reader(initial)

func open_invitation() -> bool:
    if not await tap(KEY_ENTER): return false
    if not await wait_for(func(s): return s.wait == "DialogueWait" and s.dialoguePanel.visible, "ferryman question"): return false
    if not await ready_text(): return false
    return await tap(KEY_ENTER)

func choice_reader(initial: Dictionary) -> void:
    if not await wait_for(func(s): return s.wait == "ChoiceWait" and s.dialoguePanel.choicesVisible, "authored Yes/No"): return
    var choice := sample("reader-choice-1080")
    if not check(choice.choice.Work == null and choice.dialogue == "The ferry is ready. Shall I lead you to the watch post?",
            "Authored question stays mounted with its own choice token"): return
    if not choice_layout("choice-1080"): return
    root.size = Vector2i(3800,2100)
    await process_frame
    var resized := native_reading_sample(self, "choice-resize-first-frame")
    samples.append(resized)
    if not check(resized.valid and resized.focused and resized.client == [3800,2100], "Real near-4K resize while choice is open"): return
    var after := state()
    if not check(after.sessionId == choice.sessionId and after.wait == choice.wait and int(after.token) == int(choice.token)
            and after.flags == choice.flags and after.dialogue == choice.dialogue, "Resize preserves question and pending answer"): return
    if not choice_layout("choice-resize-first-frame"): return
    if not await tap(KEY_RIGHT): return
    var no := (view.find_child("Choice", true, false) as Control).get_node("No") as Label
    if not check(no.text.begins_with("› ") and state().token == choice.token, "Right focuses No without answering"): return
    if not await tap(KEY_ESCAPE): return
    if not await wait_for(func(s): return s.canWaitAtInput, "Cancel returns field input"): return
    var declined := sample("reader-declined")
    if not check(not declined.dialoguePanel.visible and declined.flags == initial.flags
            and declined.sessionId == initial.sessionId, "Cancel=No closes choice without setting F10"): return
    var positions: Array = declined.entities.map(func(e): return [e.id,e.x,e.y])
    if not await tap(KEY_DOWN): return
    if not await wait_for(func(s): return s.canWaitAtInput and s.entities.map(func(e): return [e.id,e.x,e.y]) != positions,
            "fresh direction after Cancel"): return
    if not await tap(KEY_UP): return
    if not await wait_for(func(s): return s.canWaitAtInput and s.entities.map(func(e): return [e.id,e.x,e.y]) == positions,
            "return to ferry tile"): return
    if not await tap(KEY_RIGHT): return
    if not await wait_for(func(s): return s.canWaitAtInput, "face ferry interaction"): return
    if not await open_invitation(): return
    if not await wait_for(func(s): return s.wait == "ChoiceWait" and s.dialoguePanel.choicesVisible, "second Yes/No"): return
    if not await tap(KEY_LEFT): return
    var yes := (view.find_child("Choice", true, false) as Control).get_node("Yes") as Label
    if not check(yes.text.begins_with("› "), "Left focuses Yes"): return
    if not await tap(KEY_ENTER): return
    if not await wait_for(func(s): return s.canWaitAtInput and s.map == "yard-map", "Yes completes authored transfer"): return
    var returned := sample("reader-returned")
    if not check(returned.flags.any(func(flag): return int(flag) == 10) and not returned.dialoguePanel.visible
            and returned.sessionId == initial.sessionId, "Yes sets F10 and returns control in the same session"): return
    var before_move: Array = returned.entities.map(func(e): return [e.id,e.x,e.y])
    if not await tap(KEY_DOWN): return
    if not await wait_for(func(s): return s.canWaitAtInput and s.entities.map(func(e): return [e.id,e.x,e.y]) != before_move,
            "fresh field direction after Yes"): return
    var moved := sample("reader-moved-after-yes")
    if not check(moved.map == returned.map and moved.sessionId == returned.sessionId, "Fresh direction stays in the returned field"): return
    await reader_quit()

func choice_layout(phase: String) -> bool:
    var panel := view.get_node_or_null("FieldUi/Content/StoryDialogue/DialoguePanel") as Control
    if not check(panel != null and panel.is_visible_in_tree(), phase + ": active field dialogue panel"): return false
    var reader := panel.get_node_or_null("ReadingArea") as Control
    var question := panel.get_node_or_null("ReadingArea/Dialogue") as Label
    var row := panel.get_node_or_null("Choice") as Control
    var yes := panel.get_node_or_null("Choice/Yes") as Label
    var no := panel.get_node_or_null("Choice/No") as Label
    var bar_ctrl := host.find_child("ActionHintBar", true, false) as Control
    if not check(panel.get_node_or_null("DialogueHint") == null and reader != null and question != null and row != null and yes != null and no != null and bar_ctrl != null and bar_ctrl.is_visible_in_tree(),
            phase + ": reader, Yes/No and ActionHintBar nodes"): return false
    var pane := panel.get_global_rect()
    var reading := reader.get_global_rect()
    var choices := row.get_global_rect()
    var bar_rect := bar_ctrl.get_global_rect()
    var bar_obs := action_bar()
    var metrics := {"label":phase,"pane":pane,"reader":reading,"choices":choices,"actionBar":bar_rect,
        "question":reading_glyphs(question,36,reading),"yes":reading_glyphs(yes,36,choices),
        "no":reading_glyphs(no,36,choices),"hintFontSize":int(bar_obs.hintFontSize)}
    samples.append(metrics)
    if not check(root.get_visible_rect().encloses(pane) and pane.encloses(reading) and pane.encloses(choices)
            and root.get_visible_rect().encloses(bar_rect) and not reading.intersects(choices)
            and not pane.intersects(bar_rect), phase + ": pane, reader, choices and ActionHintBar are contained and disjoint"): return false
    var status := panel.get_node("DialogueStatus") as Label
    if not check(not status.is_visible_in_tree(), phase + ": choice shows no progress status"): return false
    for name_ in ["question","yes","no"]:
        if not check(metrics[name_].fits, phase + ": " + name_ + " resolved size and full glyph fit"): return false
    return check(not yes.get_global_rect().intersects(no.get_global_rect()) and int(bar_obs.hintFontSize) == 29 and ("No" in bar_obs.summary or "否" in bar_obs.summary),
        phase + ": separate Yes/No rows and ActionHintBar binding directions")

func remaining_reader() -> void:
    var client := native_reading_sample(self, "reader-native")
    samples.append(client)
    if not check(client.valid and client.focused and client.client == [1920,1080], "Focused native 1920x1080 client"): return
    var input := native_input_sample(self, host, {"confirm":KEY_ENTER,"cancel":KEY_X,
        "right":KEY_RIGHT,"left":KEY_LEFT,"up":KEY_UP,"down":KEY_DOWN})
    samples.append(input)
    if not check(input.ready, "Uncovered input with Cancel distinct from Menu and no held keys"): return
    if case_name == "reader-battle-failure":
        await battle_failure_reader()
    else:
        await source_choice_reader()

func source_choice_reader() -> void:
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "Map 3 approach"): return
    var initial := sample("source-approach")
    if not check(initial.map == "map-3" and not initial.flags.any(func(flag): return int(flag) in [89,603]),
            "Same-map approach before messenger and answer flags"): return
    if not await tap(KEY_UP): return
    if not await read_messenger(): return
    if not await wait_for(func(s): return s.get("choice") != null and int(s.choice.Work.Phase) == 2,
            "Source choice held release"): return
    var held := sample("source-held")
    if not check(held.gameplayHeld and held.choice.Work.Yes and not held.canWaitForChoice,
            "Held reading Confirm leaves the source choice unanswered"): return
    await frames(4)
    if not check(state().token == held.token and not state().canWaitForChoice, "Held Confirm preserves the wait token"): return
    key_event(KEY_ENTER, false)
    if not await wait_for(func(s): return s.canWaitForChoice and not s.choiceRequiresRelease, "Source choice input after release"): return
    var choice := sample("source-ready")
    if not check(choice.token == held.token and choice.dialogue == held.dialogue and choice.flags == held.flags
            and choice.dialoguePanel.choicesVisible, "Releasing the reading gesture admits a fresh answer on the same question"): return
    if not choice_layout("source-choice-1080"): return
    var accept := case_name == "reader-source-yes"
    if accept:
        root.size = Vector2i(3800,2100)
        await process_frame
        var resized := native_reading_sample(self, "source-resize-first-frame")
        samples.append(resized)
        if not check(resized.valid and resized.focused and resized.client == [3800,2100], "Real near-4K resize with choice open"): return
        var after := sample("source-resized")
        if not check(after.sessionId == choice.sessionId and after.token == choice.token and after.dialogue == choice.dialogue
                and after.flags == choice.flags and after.canWaitForChoice, "Resize preserves the ready source choice"): return
        if not choice_layout("source-choice-resize"): return
    if not await tap(KEY_RIGHT): return
    if not check(not state().choice.Work.Yes and state().token == choice.token, "Right selects No on the same source wait"): return
    if not choice_layout("source-no-selected"): return
    if not await tap(KEY_LEFT): return
    if not check(state().choice.Work.Yes and state().token == choice.token, "Left restores Yes without answering"): return
    if not await tap(KEY_ENTER if accept else KEY_X): return
    var next_text := 535 if accept else 532
    if not await wait_for(func(s): return s.textId != null and int(s.textId) == next_text and s.canWaitForText,
            "Branch to the next source reading"): return
    var branch := sample("source-choice-branch")
    if not check(branch.sessionId == initial.sessionId and branch.choice == null and not branch.dialoguePanel.choicesVisible
            and branch.flags.any(func(flag): return int(flag) == 89) == accept,
            "Fresh input takes the expected source branch and clears the choice"): return
    await reader_quit()

func read_messenger() -> bool:
    var deadline := Time.get_ticks_msec() + 55000
    var previous_text := -1
    while Time.get_ticks_msec() < deadline:
        if not await focus(): return false
        var s := state()
        if not check(s.failure == null, "Messenger route remains healthy"): return false
        if s.visibleCharacters >= 0 and s.visibleCharacters < s.totalCharacters:
            if not await tap(KEY_ENTER): return false
        elif s.canWaitForText or (s.get("w1") != null and s.w1.AtInput):
            var id := int(s.textId) if s.textId != null else -1
            if id != previous_text:
                sample("source-reading-" + str(id))
                previous_text = id
            if id == 531:
                key_event(KEY_ENTER, true)
                return true
            if not await tap(KEY_ENTER): return false
        else: await process_frame
    return fail("Messenger did not reach text 531")

func battle_failure_reader() -> void:
    var battle := host.get_node_or_null("BattleSessionView")
    if not check(battle != null and battle.is_visible_in_tree(), "Production battle owns the stopped session"): return
    if not await wait_for(func(s): return s.story.kind == "DialogueWait" and s.story.presented,
            "Admitted battle reading before region fault"): return
    var pending := state()
    if not check(not pending.feedbackVisible and int(pending.round) == 0, "Mounted healthy battle awaits region text"): return
    samples.append({"label":"battle-region-pending","state":battle_failure_state(pending),"story":pending.story})
    if not await tap(KEY_ENTER): return
    await frames(4)
    var stopped := state()
    if not check(view == battle and stopped.sessionId == pending.sessionId and stopped.failure == "battle-program-instruction" and stopped.stopReason == "Unsupported"
            and stopped.feedbackVisible and not stopped.menu.visible and not stopped.hudPanel.visible,
            "Reached global battle failure outside command menus and auxiliary readers"): return
    var panel := battle.get_node_or_null("BattleUi/Content/BattleFeedback") as Control
    var body := panel.get_node_or_null("Help") as Label if panel != null else null
    if not check(panel != null and body != null and panel.is_visible_in_tree(), "Active battle feedback label"): return
    var pane := panel.get_global_rect()
    var glyphs := reading_glyphs(body,36,pane)
    samples.append({"label":"global-battle-failure","pane":pane,"body":glyphs,"state":battle_failure_state(stopped)})
    if not check(root.get_visible_rect().encloses(pane) and glyphs.fits and stopped.failure in body.text,
            "36-unit failure diagnostic with complete glyphs inside its frame"): return
    for code in [KEY_ENTER, KEY_X, KEY_RIGHT]:
        if not await tap(code): return
    var after := state()
    samples.append({"label":"global-battle-failure-after-input","state":battle_failure_state(after)})
    if not check(battle_failure_state(after) == battle_failure_state(stopped) and not after.menu.visible,
            "Confirm, Cancel and direction cannot advance the stopped battle"): return
    await reader_quit()

func battle_failure_state(s: Dictionary) -> Dictionary:
    var snapshot := {}
    for key in ["sessionId","revision","observationSequence","stopReason","failure","failureKind","feedbackVisible",
            "feedback","round","queueCursor","selection","regionFlags","storyFlags"]:
        snapshot[key] = s[key]
    return snapshot

func stopped_reader() -> void:
    await frames(8)
    var stopped := sample("reader-stopped")
    if not check(stopped.failure == "text-input-without-window" and stopped.failureVisible,
            "Existing text-wait diagnostic is visible"): return
    var panel := view.find_child("FailurePanel", true, false) as Control
    var body := panel.find_child("TransitionFailure", true, false) as Label if panel != null else null
    var hint := panel.find_child("FailureHint", true, false) as Label if panel != null else null
    if not check(panel != null and panel.is_visible_in_tree() and body != null and hint != null, "Active field failure labels"): return
    var pane := panel.get_global_rect()
    var message := reading_glyphs(body,36,pane)
    var operations := reading_glyphs(hint,29,pane)
    samples.append({"label":"failure-glyphs","pane":pane,"body":message,"hint":operations})
    if not check(root.get_visible_rect().encloses(pane) and not body.get_global_rect().intersects(hint.get_global_rect()),
            "Failure panel and disjoint labels fit"): return
    if not check(message.fits and stopped.failure in body.text, "36-unit typed diagnostic and complete glyphs"): return
    if not check(operations.fits and "→" in hint.text and not "Continue" in hint.text,
            "29-unit real exit route and complete glyphs"): return
    if not await tap(KEY_ENTER): return
    if not await tap(KEY_ESCAPE): return
    await frames(8)
    var after := sample("reader-stopped-after-input")
    for key in ["sessionId","revision","wait","token","map","flags","failure"]:
        if not check(after[key] == stopped[key], "Stopped Confirm/Cancel preserves " + key): return
    if not check(after.failureVisible and not after.dialoguePanel.visible and not after.canWaitAtInput,
            "Fault remains visible with gameplay still stopped"): return
    await reader_quit()

func reader_click(button: Button) -> void:
    var point := root.get_stretch_transform() * button.get_global_transform_with_canvas() * (button.size / 2)
    for pressed in [true,false]:
        var event := InputEventMouseButton.new()
        event.position = point
        event.global_position = point
        event.button_index = MOUSE_BUTTON_LEFT
        event.pressed = pressed
        Input.parse_input_event(event)
        await frames(3)

func reader_quit() -> void:
    var menu := host.find_child("SystemMenuEntry", true, false) as Button
    if not check(menu != null and menu.is_visible_in_tree() and not menu.disabled, "Persistent Menu available"): return
    await reader_click(menu)
    var exit_row := host.find_child("SystemQuit", true, false) as Button
    if not check(exit_row != null and exit_row.is_visible_in_tree() and not exit_row.disabled, "Ordinary Quit available"): return
    await reader_click(exit_row)
    var slots := host.find_child("SaveSlotView", true, false)
    if not check(slots != null, "Quit confirmation mounted"): return
    var confirm: Dictionary = JSON.parse_string(slots.call("ReadSaveObservationJson"))
    if not check(confirm.state == "confirm-quit" and int(confirm.selected) == 0, "Quit prompt starts on Cancel"): return
    if not await tap(KEY_DOWN): return
    confirm = JSON.parse_string(slots.call("ReadSaveObservationJson"))
    if not check(int(confirm.selected) == 1, "Down selects Quit"): return
    samples.append({"label":"ordinary-quit","panel":confirm.state,"selected":int(confirm.selected)})
    var output := OS.get_environment("SF2_VIEWPORT_OUTPUT")
    var file := FileAccess.open(output, FileAccess.WRITE)
    if not check(file != null, "Write the finite reader receipt"): return
    file.store_string(JSON.stringify({"passed":true,"failures":failures,"unavailable":unavailable,
        "elapsedMs":Time.get_ticks_msec()-began,"samples":samples}))
    file.close()
    await tap(KEY_ENTER)
    fail("Ordinary Quit did not exit")


func authored() -> void:
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "authored control"): return
    var initial := sample("field-context")
    var initial_bar := action_bar()
    if not check(not initial.dialoguePanel.visible and initial_bar.visible and initial_bar.summary.contains("Talk"), "Field hides dialogue and shows actual Talk in ActionHintBar"): return
    if not await tap(KEY_ENTER): return
    await frames(3)
    var started := sample("talk-reveal")
    if not layout(started): return
    if case_name == "top" and not check(started.dialoguePanel.placement == "top", "Bottom subject selects top once"): return
    if not check(not started.dialoguePanel.portraitVisible and started.dialoguePanel.speakerName == null, "No invented portrait/name"): return
    if case_name == "instant":
        if not check(started.visibleCharacters < 0, "Instant mode delivers immediately"): return
    else:
        if not check(started.visibleCharacters >= 0 and started.visibleCharacters < started.totalCharacters, "Incremental reveal reached"): return
        await tap(KEY_ESCAPE)
        if not check(state().token == started.token, "Cancel does not skip ordinary text"): return
        key_event(KEY_ENTER,true)
        await frames(3)
        var revealed := sample("reveal-all")
        if not check(revealed.token == started.token and revealed.visibleCharacters >= revealed.totalCharacters, "Reveal-all retains real input token"): return
        await frames(20)
        var echo := InputEventKey.new()
        echo.keycode = KEY_ENTER; echo.pressed = true; echo.echo = true
        Input.parse_input_event(echo)
        await frames(3)
        if not check(state().token == started.token, "Held/echo Confirm cannot acknowledge"): return
        key_event(KEY_ENTER,false)
        await frames(2)
        var stable_place: String = state().dialoguePanel.placement
        view.hide()
        await frames(10)
        if not check(state().token == started.token, "Hidden dialogue retains pending token"): return
        view.show()
        await frames(3)
        if not check(state().dialoguePanel.placement == stable_place, "Hidden return keeps placement"): return
    if case_name in ["overflow","repeat"]:
        var long_text := sample("measured-overflow")
        if not check(long_text.dialoguePanel.moreBelow and long_text.dialoguePanel.lines > 25, "Measured content needs reading pages"): return
        var pages := 0
        while state().dialoguePanel.moreBelow and pages < 20:
            if not await tap(KEY_ENTER): return
            pages += 1
            if not check(state().token == started.token, "Reading page never acknowledges"): return
        sample("last-reading-page")
        if not check(not state().dialoguePanel.moreBelow and pages > 0, "Full text can be read at 30px"): return
    if not await tap(KEY_ENTER): return
    if case_name == "failure":
        await frames(20)
        var failed := sample("stopped-scene")
        if not check(failed.failure != null and failed.failureVisible, "Controlled existing failure readable"): return
        var before: int = failed.revision
        await tap(KEY_ENTER); await tap(KEY_ESCAPE); await frames(20)
        if not check(state().revision == before and state().failure == failed.failure, "Failure retains state without fake retry"): return
        finish(true); return
    if case_name == "repeat":
        var repeated := sample("repeated-new-window")
        if not check(repeated.wait == "DialogueWait" and repeated.token != started.token and repeated.dialogue == started.dialogue and repeated.dialoguePanel.scroll == 0 and repeated.dialoguePanel.moreBelow, "Identical new window resets reading independently of text prefix"): return
        await tap(KEY_ENTER)
        var pages := 0
        while state().dialoguePanel.moreBelow and pages < 20:
            await tap(KEY_ENTER)
            pages += 1
        if not check(not state().dialoguePanel.moreBelow, "Repeated window readable from beginning"): return
        await tap(KEY_ENTER)
    if not await wait_for(func(s): return s.wait == "ChoiceWait", "authored choice"): return
    var choice := sample("authored-question")
    if not layout(choice): return
    if not check(choice.dialogue == started.dialogue and choice.dialoguePanel.choicesVisible and choice.choice.Work == null, "Question retained with actual simplified choice semantics"): return
    if not await tap(KEY_ESCAPE): return
    if not await wait_for(func(s): return s.canWaitAtInput, "No returns control"): return
    var declined := sample("declined-closed")
    if not check(not declined.dialoguePanel.visible and not declined.flags.any(func(f): return int(f) == 10), "Cancel=No closes the window"): return
    var before_move: Array = declined.entities.map(func(e): return [e.id,e.x,e.y])
    await tap(KEY_UP if case_name == "top" else KEY_DOWN)
    if not await wait_for(func(s): return s.canWaitAtInput, "fresh movement"): return
    if not check(state().entities.map(func(e): return [e.id,e.x,e.y]) != before_move, "Fresh direction works after close"): return
    if case_name in ["overflow","repeat"]:
        finish(true); return
    # Return to the same actual interaction, then choose Yes.
    await tap(KEY_DOWN if case_name == "top" else KEY_UP)
    if not await wait_for(func(s): return s.canWaitAtInput, "return step"): return
    await tap(KEY_RIGHT)
    if not await wait_for(func(s): return s.canWaitAtInput, "face obstruction"): return
    await tap(KEY_ENTER)
    if not await ready_text(): return
    await tap(KEY_ENTER)
    if not await wait_for(func(s): return s.wait == "ChoiceWait", "second choice"): return
    await tap(KEY_ENTER)
    await frames(3)
    var automatic := sample("accepted-automatic")
    var auto_bar := action_bar()
    if not check(automatic.flags.any(func(f): return int(f) == 10) and not auto_bar.summary.contains("Continue") and not auto_bar.summary.contains("▾"), "Yes retains automatic scene without false Continue"): return
    if not await wait_for(func(s): return s.canWaitAtInput and s.map == "yard-map", "automatic transfer return"): return
    var returned := sample("returned-control")
    if not check(not returned.dialoguePanel.visible and returned.sessionId == initial.sessionId, "Same-session automatic close/control"): return
    finish(true)

func private_scene() -> void:
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "Zone8 approach input"): return
    sample("private-before-zone")
    await tap(KEY_DOWN)
    if not await wait_for(func(s): return s.canWaitAtInput, "Zone8 approach"): return
    await tap(KEY_RIGHT)
    var last_text := -1
    var reached_portrait := false
    var deadline := Time.get_ticks_msec()+60000
    while Time.get_ticks_msec() < deadline:
        if not await focus(): return
        var s := state()
        if not check(s.failure == null, "Healthy private scene"): return
        var p: Dictionary = s.dialoguePanel
        if p.visible:
            if not text_window: placement = p.placement
            if not check(p.placement == placement, "Placement stable for window lifetime"): return
            text_window = true
        else: text_window = false
        if p.portraitVisible and not reached_portrait:
            await frames(2)
            var portrait := sample("private-portrait-child-draw")
            if not layout(portrait): return
            if not check(portrait.portraitProjection != null and portrait.portraitProjection.id >= 0, "Existing real portrait selector and draw"): return
            reached_portrait = true
        var text := int(s.textId) if s.textId != null else -1
        if text != last_text and not s.dialogue.is_empty():
            await frames(2)
            var line := sample("private-text-"+str(text))
            if not layout(line): return
            last_text = text
        if text == 535 and s.canWaitForText and case_name == "private-yes":
            var accepted := sample("source-yes-next-input")
            if not check(accepted.choice == null and not accepted.dialoguePanel.choicesVisible, "Source Yes returns to actual next text with choice deleted"): return
            finish(true); return
        if text == 525 and s.canWaitForText and case_name == "private":
            sample("private-525-input")
            if not check(reached_portrait, "Real source portrait reached"): return
            finish(true); return
        if s.wait == "ChoiceWait" and s.canWaitForChoice and not s.choiceRequiresRelease:
            var question := sample("source-choice-default")
            if not layout(question): return
            if not check(question.choice.Work.Yes, "Source default answer retained"): return
            await tap(KEY_RIGHT)
            sample("source-choice-no-focus")
            await tap(KEY_LEFT)
            var answer_key := KEY_ENTER if case_name == "private-yes" else KEY_ESCAPE
            key_event(answer_key,true)
            await frames(5)
            var held := sample("source-choice-held-release")
            if not check(held.entrySkip == null and held.choice.Work.Yes == (case_name == "private-yes"), "Actual answer and skip exclusion retained under held key"): return
            key_event(answer_key,false)
            await frames(3)
        elif s.canWaitAtInput and last_text > 525:
            var returned := sample("source-choice-return")
            if not check(not returned.dialoguePanel.visible, "Source decline closes window"): return
            await tap(KEY_DOWN)
            if not await wait_for(func(x): return x.canWaitAtInput, "source fresh movement"): return
            sample("source-fresh-control")
            finish(true); return
        elif s.visibleCharacters >= 0 and s.visibleCharacters < s.totalCharacters:
            await tap(KEY_ENTER)
        elif s.canWaitForText or (s.get("w1") != null and s.w1.AtInput):
            await tap(KEY_ENTER)
        else: await process_frame
    fail("Private bounded seam deadline")

func battle_story() -> void:
    if not await wait_for(func(s): return s.get("stage") == "Movement", "battle start"): return
    for step in range(2):
        await tap(KEY_UP)
        if not await wait_for(func(s): return s.get("stage") == "Movement" and JSON.parse_string(view.call("ReadSceneObservationJson")).movement == null, "settled battle preview"): return
    await tap(KEY_ENTER); await tap(KEY_SPACE)
    var delivered := 0
    var previous := -1
    var deadline := Time.get_ticks_msec()+45000
    while Time.get_ticks_msec() < deadline:
        if not await focus(): return
        var s := state()
        if not check(s.failure == null, "Healthy battle story"): return
        if s.story.active:
            if s.story.kind == "DialogueWait" and s.story.presented:
                if int(s.story.token) != previous:
                    previous = int(s.story.token); delivered += 1
                    var line := sample("battle-story-"+str(delivered))
                    if not layout(line): return
                    if not check(line.story.cameraSlot == 1 and line.cameraFocus.size() == 1, "Story camera retains actual subject"): return
                await tap(KEY_ENTER)
            else: await process_frame
        elif delivered >= 2 and s.get("stage") == "Movement":
            sample("battle-story-closed")
            if not check(not s.story.panel.visible, "Battle story closes after real acknowledgements"): return
            var preview: float = s.previewY
            await tap(KEY_DOWN)
            if not await wait_for(func(x): return JSON.parse_string(view.call("ReadSceneObservationJson")).movement == null, "fresh battle preview"): return
            if not check(state().previewY != preview, "Fresh battle movement after story"): return
            sample("battle-fresh-movement")
            finish(true); return
        else: await process_frame
    fail("Bounded battle-story deadline")


func skip_entry() -> void:
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "skip authored start"): return
    await tap(KEY_ENTER)
    await tap(KEY_ENTER)
    await tap(KEY_ENTER)
    if not await wait_for(func(s): return s.wait == "ChoiceWait", "choice before eligible intro"): return
    if not check(not action_bar().summary.contains("Skip"), "Choice never offers skip"): return
    await tap(KEY_ENTER)
    if not await wait_for(func(_s): return action_bar().summary.contains("Skip"), "actual eligible entry hint"): return
    sample("eligible-entry-hint")
    key_event(KEY_ESCAPE,true)
    if not await wait_for(func(s): return s.get("battleHandoffPending",false), "held skip handoff"): return
    var held := sample("skip-held-handoff")
    if not check(held.skipRequiresRelease and held.battleHandoffPending, "Held skip cannot become combat input"): return
    key_event(KEY_ESCAPE,false)
    if not await wait_for(func(s): return s.get("stage") == "Movement", "skip release to battle"): return
    sample("skip-released-combat")
    await tap(KEY_ENTER)
    if not check(state().stage == "ActionChoice", "Fresh Confirm opens actual menu"): return
    await tap(KEY_ESCAPE)
    if not check(state().stage == "Movement", "Fresh Cancel closes menu normally"): return
    sample("skip-fresh-controls")
    finish(true)
