extends "res://probes/host_ui_observation.gd"

# Current preference/layout and Yeel/house consumer; campaign traversal has its own observer.
# Finite actual host inputs. Checkpoint input is admitted before a session exists.
# Samples retain only the changed state/UI, never map payloads or per-frame dumps.
var preference_path: String
var slot_path: String
var guide_seen := false

func _initialize() -> void:
    if case_name != "reading-search":
        super._initialize()
        return
    create_timer(90).timeout.connect(func(): check(false, "School Search observation deadline"); finish())
    call_deferred("run")

func applied() -> Dictionary: return observation(host, "ReadSettingsHostObservationJson").applied
func progress() -> Variant: return observation(host, "ReadPersistenceObservationJson").progress
func guidance() -> Dictionary: return state().get("guidance", {})
func player(s: Dictionary) -> Dictionary:
    for e in s.get("entities", []):
        if e.id == "entity-0": return e
    return {}
func capture(label: String) -> void:
    var s := state()
    var menu: Dictionary = s.get("fieldMenu", {}).duplicate(true)
    for command in menu.get("menu", {}).get("commands", []): command.erase("art")
    for row in menu.get("menu", {}).get("list", {}).get("rows", []): row.erase("art")
    if not menu.get("visible", false):
        menu = {"visible":false, "index":menu.get("index")}
    var text: Variant = s.get("fieldText")
    if text is Dictionary:
        text = {"phase":text.Phase, "index":text.Index, "end":text.End, "projection":text.Projection, "token":text.Token}
    samples.append({"label":label, "map":s.get("map"), "flags":s.get("flags"), "player":player(s),
        "wait":s.get("wait"), "failure":s.get("failure"), "guidance":guidance(), "fieldMenu":menu, "worldGeometry":s.get("worldGeometry"),
        "text":text, "textId":s.get("textId"), "canWaitForText":s.get("canWaitForText"),
        "dialoguePanel":s.get("dialoguePanel"), "help":s.get("help"), "musicWait":s.get("musicWait"),
        "settings":settings(), "applied":applied()})

func field_settings() -> void:
    await key(KEY_F10)
    check(not guidance().get("visible", false), "host Menu immediately hides world guidance")
    for i in range(5):
        if selected_menu() == "Settings": break
        await key(KEY_DOWN)
    await key(KEY_ENTER)
    check(find("SettingsView") != null, "ordinary field Settings")

func return_field() -> void:
    if find("SettingsView") != null: await cancel_settings()
    if find("SystemMenuView") != null: await key(KEY_ESCAPE)
    await frames(4)

func set_guidance(on: bool, apply_: bool = true) -> void:
    await field_settings(); await select_setting("guidance")
    if settings().draft.ModernGuidance != on: await key(KEY_RIGHT)
    if apply_: await select_setting("apply"); await key(KEY_ENTER)
    else: await key(KEY_ESCAPE)
    await return_field()

func settle(label: String) -> Dictionary:
    var began := Time.get_ticks_msec()
    var text_checkpoint := -1
    for i in range(6500):
        await process_frame
        var s := state()
        if s.get("failure") != null: check(false, label + ": " + str(s.failure)); capture(label); return s
        if s.has("stage"): return s
        if s.get("textId") != null and int(s.textId) != text_checkpoint:
            # Each reached dialogue is a new live checkpoint, still under the host's55s total deadline.
            text_checkpoint = int(s.textId); began = Time.get_ticks_msec()
            samples.append({"label":label + ":text", "id":text_checkpoint, "wait":s.wait,
                "guidanceHidden":not guidance().get("visible", false)})
        if s.get("canWaitAtInput", false) and not player(s).get("moving", true): return s
        if s.get("canWaitForText", false):
            check(not guidance().get("visible", false), label + ": dialogue hides guidance")
            await key(KEY_ENTER)
        elif s.get("wait") in ["FieldTextWait", "W1TextWait", "DialogueWait"] and i % 2 == 0:
            # The production reader accepts fresh Reveal/Continue intent before its logical end.
            await key(KEY_ENTER)
        if Time.get_ticks_msec() - began > 30000: break
    check(false, label + ": 30s checkpoint bound"); capture(label); return state()

func navigate(goal: Vector2i, label: String, expected_map: String = "") -> Dictionary:
    var s := state(); var origin_map: String = s.map
    var rejected := {}
    for movement in range(150):
        if s.has("stage") or not failures.is_empty(): return s
        var origin := Vector2i(int(player(s).x) / 384, int(player(s).y) / 384)
        if origin == goal: return s
        var words: Array = []
        var view := find("ExplorationSessionView")
        for y in range(0, 64, 4): words.append_array(view.call("ReadLayoutRegion", 0, y, 64, 4).words)
        var queue: Array[Vector2i] = [origin]
        var paths: Dictionary = {origin:[]}; var selected: Array = []
        while not queue.is_empty():
            var at: Vector2i = queue.pop_front()
            for d in [Vector2i.UP, Vector2i.LEFT, Vector2i.DOWN, Vector2i.RIGHT]:
                var n: Vector2i = at + d
                if n.x < 0 or n.y < 0 or n.x >= 64 or n.y >= 64 or paths.has(n) or rejected.has(str([at,d])): continue
                var word: int = int(words[n.y * 64 + n.x]); var marker := word & 0x3C00
                if (word & 0xC000) == 0xC000 and marker != 0x400 and n != goal: continue
                if marker == 0x1000 and n != goal: continue
                if s.entities.any(func(e): return e.id != "entity-0" and e.Visible and (int(e.flagsA) & 0x80) != 0 and absi(int(e.x) - n.x * 384) < 256 and absi(int(e.y) - n.y * 384) < 256): continue
                paths[n] = paths[at] + [d]
                if n == goal: selected = paths[n]; queue.clear(); break
                queue.append(n)
        if selected.is_empty(): check(false, label + ": no existing layout path"); return s
        var d: Vector2i = selected[0]
        await key(KEY_UP if d == Vector2i.UP else KEY_DOWN if d == Vector2i.DOWN else KEY_LEFT if d == Vector2i.LEFT else KEY_RIGHT)
        s = await settle(label)
        if s.has("stage") or s.map != origin_map:
            check(s.has("stage") or s.map == expected_map, label + ": actual map handoff"); capture(label); return s
        if Vector2i(int(player(s).x) / 384, int(player(s).y) / 384) == origin: rejected[str([origin,d])] = true
    check(false, label + ": movement bound"); return s

func menu_check(expected: bool) -> void:
    var aid := guidance().duplicate(true)
    await key(KEY_ESCAPE)
    # Compare at the same paused menu boundary; free-field ambient ticks may consume RNG after Back.
    var before: Variant = progress()
    check(state().fieldMenu.visible and guidance().get("visible", false) == expected, "root menu retains the independent objective or Off/coverage hiding")
    check(guidance().panelId == aid.panelId and guidance().text == aid.text and guidance().objectiveKey == aid.objectiveKey,
        "opening root menu retains the same panel and complete current objective")
    check(not "Message unavailable" in guidance().text, "objective has valid localized operands")
    var frozen := state()
    capture("gameplay-menu")
    if expected:
        var paragraphs: PackedStringArray = aid.text.split("\n")
        var expected_paragraphs := 1 if aid.get("routeKey") == null else 2
        check(aid.visible and paragraphs.size() == expected_paragraphs and
            not paragraphs[0].strip_edges().is_empty() and
            (expected_paragraphs == 1 or not paragraphs[1].strip_edges().is_empty()),
            "field and root menu show the objective and only the available detail")
        var layout: Dictionary = state().fieldMenu.menu
        check(layout.rect.x >= 32 and layout.rect.y >= 32 and layout.rect.x + layout.rect.width <= root.size.x - 32 and
            layout.rect.y + layout.rect.height <= root.size.y - 32, "complete command group stays in safe bounds")
        var r: Dictionary = guidance().rect
        check(not Rect2(r.x,r.y,r.width,r.height).intersects(Rect2(layout.rect.x,layout.rect.y,layout.rect.width,layout.rect.height)),
            "independent objective avoids actual command bounds")
        check_player_clear()
        check(not guidance().text in layout.reason, "command help has no duplicate objective")
        check(guidance().fontSize == 30 and find("FieldGuidance").find_children("ObjectivePanel", "Panel", true, false).size() == 1,
            "exactly one passive objective panel keeps30px body")
        var initial_index: int = state().fieldMenu.index
        await key(KEY_RIGHT); await key(KEY_DOWN)
        check(state().fieldMenu.index == (initial_index + 1) % 5, "passive objective never takes command direction focus")
        await key(KEY_UP)
        if initial_index == 0:
            await key(KEY_K if applied().Bindings.has("confirm") else KEY_ENTER)
            check(state().partyStatus.visible and not state().fieldMenu.visible and not guidance().get("visible", false), "Member covers both aids")
            await key(KEY_ESCAPE)
            check(state().fieldMenu.visible and state().fieldMenu.index == initial_index and guidance().visible == expected,
                "Party Back retains command and restores the same objective")
    check(state().revision == frozen.revision and state().flags == frozen.flags and state().party == frozen.party and
        state().mainSeed == frozen.mainSeed and state().thinkingSeed == frozen.thinkingSeed, "reading/Party input preserves live revision, story, party and RNG")
    var after: Variant = progress()
    if after != before: samples.append({"label":"menu-progress-difference", "before":before, "after":after})
    check(after == before, "query/menu/Party/Back do not alter save progress")
    await key(KEY_ESCAPE)
    check(not state().fieldMenu.visible and guidance().visible == expected and guidance().panelId == aid.panelId and guidance().text == aid.text,
        "closing root menu retains the same independent objective")

func check_player_clear() -> void:
    var s := state(); var p := player(s); var g: Dictionary = s.worldGeometry; var r: Dictionary = guidance().rect
    var actor := Rect2((Vector2(p.x,p.y) / 16 - Vector2(g.cameraX,g.cameraY)) * 4,Vector2(96,96)).grow(24)
    check(not Rect2(r.x,r.y,r.width,r.height).intersects(actor), "objective avoids actual projected player with24px clearance")

func check_text_only(detail: Variant = null) -> void:
    var aid := guidance()
    var view := find("FieldGuidance")
    check(aid.visible and aid.get("routeKey") == detail and
        aid.text.split("\n").size() == (1 if detail == null else 2),
        "the field renders the objective and only the available detail")
    check(view.get_child_count() == 1 and view.get_child(0).name == "ObjectivePanel" and not aid.has("markerVisible"),
        "field guidance projection contains only the text panel")

func town_flow() -> void:
    var knows_hawel: bool = 610.0 in state().flags
    check(guidance().get("objectiveKey") == ("guidance.find-hawel" if knows_hawel else null) and
        guidance().visible == knows_hawel, "before invitation retain only the disclosed Hawel task")
    check(not "Kazin" in str(guidance().get("text", "")) and
        not "WWWWWWW" in str(guidance().get("text", "")),
        "before guide disclosure no companion name")
    await menu_check(knows_hawel)
    await key(KEY_ENTER)
    for i in range(400):
        if state().get("canWaitForText", false): break
        await process_frame
    var flags: Array = state().flags
    await key(KEY_ESCAPE)
    check(state().flags == flags and not 72.0 in state().flags and not guidance().visible, "Cancel cannot complete guide dialogue")
    await settle("kazin-invitation")
    check(72.0 in state().flags and guidance().visible and guidance().get("objectiveKey") == "guidance.visit-hawel",
        "real caller changes the disclosed goal to visiting Hawel with the guide")
    var declared: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(OS.get_environment("SF2_HOST_UI_START"))).start.get("names", {})
    if declared.has("ally-4"):
        await key(KEY_ESCAPE)
        check(declared["ally-4"] in guidance().text, "admitted seven-character custom companion name is preserved")
        await key(KEY_ESCAPE)
    capture("after-invitation")
    await menu_check(true)
    var bytes := FileAccess.get_file_as_string(preference_path)
    await set_guidance(false, false)
    check(applied().ModernGuidance and guidance().visible and FileAccess.get_file_as_string(preference_path) == bytes, "Cancel retains On and exact preferences")
    await set_guidance(false)
    check(not applied().ModernGuidance and not guidance().visible, "Apply Off hides destination immediately")
    await menu_check(false)
    check(not JSON.parse_string(FileAccess.get_file_as_string(preference_path)).modernGuidance, "Off persisted")
    var at := player(state())
    await key(KEY_DOWN); await settle("off-ordinary-move")
    check(player(state()).y != at.y, "Off retains ordinary movement")
    await set_guidance(true)
    check(guidance().visible, "On republishes live destination")
    await field_settings(); await select_setting("guidance"); await key(KEY_RIGHT)
    var lock_path := preference_path.get_base_dir().path_join("input.lock")
    check(DirAccess.rename_absolute(lock_path, lock_path + ".retained") == OK, "retain prior owned lock file")
    check(DirAccess.make_dir_absolute(lock_path) == OK, "owned actual write refusal")
    var previous := FileAccess.get_file_as_string(preference_path)
    await select_setting("apply"); await key(KEY_ENTER)
    check(find("SettingsView") != null and applied().ModernGuidance and FileAccess.get_file_as_string(preference_path) == previous, "failed Apply retains both aids' applied preference and bytes")
    capture("write-refused"); check(DirAccess.remove_absolute(lock_path) == OK, "remove owned empty fault directory")
    check(DirAccess.rename_absolute(lock_path + ".retained", lock_path) == OK, "restore prior owned lock file")
    await return_field()
    for size_ in [Vector2i(1920,1080), Vector2i(2560,1440)]:
        root.size = size_; await frames(6)
        check(guidance().visible and guidance().mouseFilter == "Ignore", "supported layout has passive destination")
        var r: Dictionary = guidance().rect
        check(r.x >= 32 and r.y >= 32 and r.x + r.width <= size_.x - 32 and r.y + r.height <= size_.y - 32, "destination remains in safe edge")
        var before := player(state())
        for pressed in [true,false]:
            var e := InputEventMouseButton.new(); e.button_index = MOUSE_BUTTON_LEFT; e.pressed = pressed
            e.position = Vector2(r.x + 24, r.y + 24); Input.parse_input_event(e); await frames()
        check(player(state()).x == before.x and player(state()).y == before.y, "destination click never travels")
        capture("layout-" + str(size_))
    root.size = Vector2i(1280,720); await frames(5)
    check(window().recovery != null and not guidance().get("visible", false), "small-window recovery hides guidance")
    root.size = Vector2i(1920,1080); await frames(5)
    check(guidance().visible, "recovery requeries destination")
    var before_translation: String = guidance().text
    await field_settings(); await select_setting("language"); await key(KEY_RIGHT); await select_setting("apply"); await key(KEY_ENTER); await return_field()
    check(guidance().text != before_translation and guidance().objectiveKey == "guidance.visit-hawel",
        "live locale switch translates the same task")
    check_text_only()
    if declared.has("ally-4"):
        check(declared["ally-4"] in guidance().text, "localized goal retains the custom companion name")
    await menu_check(true)
    check(applied().GraphicsMode == "hd", "guidance and language preserve #1703 HD choice")
    await pad(JOY_BUTTON_B)
    check(state().fieldMenu.visible, "mapped controller Cancel opens gameplay menu")
    var focused: int = state().fieldMenu.index
    await pad(JOY_BUTTON_DPAD_DOWN)
    check(state().fieldMenu.index == (focused + 1) % 5 and guidance().visible, "controller directions belong only to current menu while objective remains")
    await pad(JOY_BUTTON_B)
    await navigate(Vector2i(7,1), "visible-north-approach")
    await frames(8)
    check_text_only()
    capture("visible-town-exit")
    var s := await navigate(Vector2i(7,0), "yeel-north-exit", "map-66")
    check(s.map == "map-66" and guidance().map == s.map and guidance().objectiveKey == "guidance.visit-hawel" and ("Route not available" in guidance().text or "暂无可用路线" in guidance().text),
        "real transfer retains the task and reports the route is unavailable")
    check_text_only("guidance.route-unavailable")
    capture("overworld-incomplete")

func compact_flow() -> void:
    for size_ in [Vector2i(1920,1080), Vector2i(2560,1440)]:
        root.size = size_; await frames(6)
        var aid := guidance()
        check(aid.visible and aid.mouseFilter == "Ignore" and aid.fontSize == 30, "supported compact objective is readable and passive")
        var label := find("FieldGuidance").find_child("Destination", true, false) as Label
        var natural_width := 0.0
        for line in label.text.split("\n"):
            natural_width = maxf(natural_width, label.get_theme_font("font").get_string_size(line,HORIZONTAL_ALIGNMENT_LEFT,-1,30).x)
        check(absf(aid.rect.width - (minf(448,natural_width) + 32)) < 2, "short copy shrinks to measured text; long copy caps at480px")
        check(aid.lines > label.text.split("\n").size() if natural_width > 449 else aid.lines == label.text.split("\n").size(),
            "long copy wraps naturally without reducing font or dropping the objective or next step")
        var r: Dictionary = aid.rect
        check(Rect2(Vector2(32,32),Vector2(size_) - Vector2(64,64)).encloses(Rect2(r.x,r.y,r.width,r.height)), "full wrapped panel stays within safe edges")
        var text_rect: Dictionary = aid.textRect
        check(r.height >= text_rect.height + 24 and r.width >= text_rect.width + 32, "panel contains every wrapped line with padding")
        check_player_clear()
        await menu_check(true); await menu_check(true)
        capture("compact-" + str(size_))
    root.size = Vector2i(1280,720); await frames(5)
    check(window().recovery != null and not guidance().visible, "below-minimum recovery hides compact objective")
    root.size = Vector2i(1920,1080); await frames(5)
    await set_guidance(false); await menu_check(false)
    check(not guidance().visible, "Off hides independent objective with root closed")
    await set_guidance(true); await menu_check(true)

func house_flow() -> void:
    var flags: Array = state().get("flags", [])
    if not (72.0 in flags and 503.0 in flags and guidance().get("visible", false)):
        check(false, "expected settled post-battle field and its current objective")
        return
    capture("post-battle-approach"); await menu_check(true)
    check_text_only()
    await edge(KEY_SHIFT, true)
    var s := await navigate(Vector2i(6,5), "house-entry", "map-43")
    await edge(KEY_SHIFT, false)
    check(s.map == "map-43" and 4.0 in s.flags and 612.0 in s.flags and not 72.0 in s.flags and
        guidance().visible and guidance().get("objectiveKey") == "guidance.ancient-shrine-goal" and
        guidance().get("routeKey") == null,
        "actual house scene replaces the guide objective with the disclosed Ancient Shrine goal")
    check_text_only()
    capture("house-completed"); await menu_check(true)

func field_type_sample(mark: String) -> void:
    var footer := find("ActionHintBar") as Control
    var shortcut := find("FieldMenuShortcut") as Control
    var destination := find("Destination") as Label
    var objective := find("ObjectivePanel") as Control
    var binding := find("FieldMenuEntry") as Label
    var title := find("FieldMenuTitle") as Label
    var client := DisplayServer.window_get_size(root.get_window_id())
    var viewport := root.get_visible_rect()
    samples.append({"label":mark, "client":[client.x,client.y], "viewport":rect(viewport),
        "guidance":guidance(), "footer":rect(footer.get_global_rect()),
        "shortcut":rect(shortcut.get_global_rect()), "binding":binding.text, "title":title.text,
        "sizes":[destination.get_theme_font_size("font_size"), title.get_theme_font_size("font_size"),
            binding.get_theme_font_size("font_size")]})
    check(guidance().visible and destination.get_theme_font_size("font_size") == 36,
        mark + ": mounted destination and route body size")
    check(objective.get_global_rect().encloses(destination.get_global_rect()) and destination.get_line_count() >= 2
        and destination.get_combined_minimum_size().y <= destination.size.y + 1,
        mark + ": measured route lines fit the objective frame")
    check(footer.is_visible_in_tree() and shortcut.is_visible_in_tree() and viewport.encloses(footer.get_global_rect())
        and footer.get_global_rect().encloses(shortcut.get_global_rect())
        and not objective.get_global_rect().intersects(footer.get_global_rect()), mark + ": guidance and footer stay disjoint")
    check(title.get_theme_font_size("font_size") == 36
        and binding.get_theme_font_size("font_size") == 29
        and not binding.get_global_rect().intersects(title.get_global_rect()), mark + ": separate Menu title and binding")

func click_field_shortcut() -> void:
    var binding := find("FieldMenuEntry") as Label
    var title := find("FieldMenuTitle") as Label
    var gap := Vector2((binding.get_global_rect().end.x + title.get_global_rect().position.x) / 2,
        title.get_global_rect().get_center().y)
    for pressed in [true, false]:
        var click := InputEventMouseButton.new()
        click.button_index = MOUSE_BUTTON_LEFT; click.pressed = pressed
        click.position = root.get_stretch_transform() * gap
        click.global_position = click.position
        Input.parse_input_event(click); await frames()

func type_shortcut() -> void:
    await click_field_shortcut()
    var menu: Dictionary = state().fieldMenu
    var menu_rect: Dictionary = menu.menu.rect
    var bounds := Rect2(menu_rect.x, menu_rect.y, menu_rect.width, menu_rect.height)
    var objective := find("ObjectivePanel") as Control
    check(menu.visible and guidance().visible and not bounds.intersects(objective.get_global_rect()),
        "Gap click opens field commands and the objective avoids the arranged command rectangle")
    await reading_input("confirm")
    check(state().partyStatus.visible and not guidance().visible and not (find("ActionHintBar") as Control).is_visible_in_tree(),
        "Member cover suppresses both field surfaces")
    await reading_input("cancel")
    await reading_input("cancel")
    check(state().canWaitAtInput and not state().partyStatus.visible and not state().fieldMenu.visible,
        "Member and command Back return to usable field")

func type_language(commit: bool) -> void:
    await reading_input("menu")
    await choose_system_action("Settings")
    check(not settings().is_empty(), "Ordinary field Settings opens")
    if settings().is_empty(): return
    await select_setting("language"); await reading_input("confirm")
    check(settings().draft.Language == "zh-CN" and applied().Language == "en",
        "Draft locale leaves the installed language intact")
    if commit:
        await select_setting("apply"); await reading_input("confirm")
    else: await cancel_settings()
    check(settings().is_empty() and selected_menu() == "Settings", "Settings returns to its launching row")
    await reading_input("cancel")
    check(applied().Language == ("zh-CN" if commit else "en"), "Apply or Cancel preserves the expected locale")

func search_node(node: Control) -> Dictionary:
    return {"path":str(node.get_path()),"id":str(node.get_instance_id()),
        "visible":node.is_visible_in_tree(),"rect":rect(node.get_global_rect())}

func search_label(label: Label, expected: int, container: Rect2) -> Dictionary:
    var bounds := label.get_global_rect()
    var glyphs := Rect2()
    var complete := true
    var font := label.get_theme_font("font")
    for i in label.text.length():
        if label.text[i].strip_edges().is_empty(): continue
        var character := label.get_global_transform() * label.get_character_bounds(i)
        complete = complete and character.has_area() and font.has_char(label.text.unicode_at(i))
        if character.has_area(): glyphs = glyphs.merge(character) if glyphs.has_area() else character
    var metric := search_node(label)
    metric.merge({"text":label.text,"size":label.get_theme_font_size("font_size"),"expectedSize":expected,
        "container":rect(container),"glyphs":rect(glyphs),"completeGlyphs":complete,
        "glyphsInLabel":glyphs.has_area() and bounds.grow(1).encloses(glyphs),
        "glyphsInContainer":glyphs.has_area() and container.grow(1).encloses(glyphs)})
    metric.fits = metric.visible and metric.size == expected and metric.completeGlyphs \
        and metric.glyphsInLabel and metric.glyphsInContainer
    return metric

func search_layout(phase: String, current: Dictionary, field: Control, footer: Control) -> Dictionary:
    var panel := field.find_child("DialoguePanel",true,false) as Control
    var sample := {"label":"search-layout","phase":phase,"processFrame":Engine.get_process_frames(),
        "session":current.sessionId,"token":current.token,"wait":current.wait,
        "client":str(DisplayServer.window_get_size(root.get_window_id())),"viewport":rect(root.get_visible_rect()),
        "fieldViewport":rect(field.get_viewport_rect()),"field":search_node(field),
        "statePanel":current.dialoguePanel,"context":search_node(footer),"contextVisible":footer.is_visible_in_tree()}
    if panel == null:
        sample.nodesPresent = false
        samples.append(sample)
        return sample
    sample.pane = search_node(panel)
    var reader := panel.find_child("ReadingArea",true,false) as Control
    var body := panel.find_child("Dialogue",true,false) as Label
    var status := panel.find_child("DialogueStatus",true,false) as Label
    var bar_ctrl := find("ActionHintBar") as Control
    var bar_labels := bar_ctrl.find_child("HintItems", true, false).find_children("*", "Label", true, false).filter(
        func(c): return c is Label and c.is_visible_in_tree() and not c.text.strip_edges().is_empty()) if bar_ctrl != null and bar_ctrl.find_child("HintItems", true, false) != null else []
    var bar_hint: Label = bar_labels[0] as Label if not bar_labels.is_empty() else null
    sample.nodesPresent = panel.find_child("DialogueHint",true,false) == null and reader != null and body != null and status != null and bar_ctrl != null and bar_ctrl.is_visible_in_tree() and bar_hint != null
    if sample.nodesPresent:
        var pane := panel.get_global_rect()
        var reader_rect := reader.get_global_rect()
        var bar_rect := bar_ctrl.get_global_rect()
        sample.reader = search_node(reader)
        sample.body = search_label(body,36,reader_rect)
        sample.hint = search_label(bar_hint,29,bar_rect)
        sample.status = search_node(status)
        if status.is_visible_in_tree():
            sample.status = search_label(status,36,pane)
            var status_rect := status.get_global_rect()
            sample.statusDisjoint = not status_rect.intersects(reader_rect)
        sample.fieldOwnsPane = field.is_ancestor_of(panel)
        sample.fieldOwnsContext = field.is_ancestor_of(footer)
        sample.paneInViewport = root.get_visible_rect().encloses(pane)
        sample.readerInPane = pane.encloses(reader_rect)
        sample.hintInPane = root.get_visible_rect().encloses(bar_rect)
        sample.readerHintDisjoint = not pane.intersects(bar_rect)
    samples.append(sample)
    return sample

func check_search_layout(layout: Dictionary) -> bool:
    var phase: String = layout.phase
    check(layout.nodesPresent, phase + ": Search presenter and ActionHintBar nodes are mounted")
    if not layout.nodesPresent: return false
    check(layout.fieldOwnsPane and layout.fieldOwnsContext, phase + ": Search and context belong to the active field")
    if not failures.is_empty(): return false
    check(layout.paneInViewport and layout.readerInPane and layout.hintInPane
        and layout.readerHintDisjoint and not layout.contextVisible, phase + ": Search layout clears ActionHintBar")
    if not failures.is_empty(): return false
    check(layout.body.fits, phase + ": 36-unit Search body and glyph fit")
    if not failures.is_empty(): return false
    check(layout.hint.fits, phase + ": 29-unit ActionHintBar dismissal hint and glyph fit")
    if not failures.is_empty(): return false
    if layout.status.visible:
        check(layout.status.fits and layout.statusDisjoint, phase + ": visible status is contained and disjoint")
    return failures.is_empty()

func search_owns_input(current: Dictionary, session: String, token: int) -> bool:
    var system := find("SystemMenuView") as Control
    var save := find("SaveSlotView") as Control
    return root.has_focus() and current.get("sessionId") == session and current.get("map") == "map-3" \
        and current.get("failure") == null and current.get("wait") == "FieldSearchWait" \
        and int(current.get("token",-1)) == token and current.dialoguePanel.visible \
        and not current.fieldMenu.visible and not current.partyStatus.visible \
        and (system == null or not system.is_visible_in_tree()) and (save == null or not save.is_visible_in_tree())

func field_reading() -> void:
    root.size = Vector2i(1920,1080); root.position = Vector2i(-20000,-20000)
    host = load("res://Main.tscn").instantiate(); root.add_child(host); root.grab_focus()
    if not await reading_wait(func(): return state().get("canWaitAtInput",false), "Admitted school stair field"): return
    var native_school: bool = root.has_focus() and state().map == "map-3"
    check(native_school, "Native focus and actual school map")
    if not native_school: return
    if case_name == "reading-field":
        for client in [Vector2i(1920,1080), Vector2i(1600,900), Vector2i(3800,2100), Vector2i(2560,1080)]:
            root.size = client
            await process_frame
            check(DisplayServer.window_get_size(root.get_window_id()) == client, "Actual resized client " + str(client))
            field_type_sample("first-frame-" + str(client))
            await frames(4)
        await type_shortcut()
        var initial := FileAccess.get_file_as_bytes(preference_path)
        await type_language(false)
        check(FileAccess.get_file_as_bytes(preference_path) == initial, "Cancelled draft preserves preference bytes")
        field_type_sample("cancelled-language")
    if applied().Language == "en":
        var before := state()
        await type_language(true)
        if not failures.is_empty(): return
        field_type_sample("applied-chinese")
        var after := state()
        check(after.sessionId == before.sessionId and after.flags == before.flags and after.wait == before.wait
            and after.token == before.token, "Display Apply preserves the controlling session, flags and wait")
        root.size = Vector2i(1600,900)
        await frames()
        check(DisplayServer.window_get_size(root.get_window_id()) == Vector2i(1600,900),
            "Search uses the native 1600x900 client")
    var admitted: bool = applied().Language == "zh-CN" \
        and not state().flags.any(func(flag): return int(flag) == 128)
    check(admitted, "Installed Chinese and unchanged pot receipt")
    if not admitted or not failures.is_empty(): return
    for direction in ["left","down","left","left","left","down","down","right","right","right","right","down"]:
        await reading_input(direction)
        if not await reading_wait(func(): return state().get("canWaitAtInput", false) and not player(state()).get("moving",true),
                "Ordinary school approach"): return
    var near := state()
    var traveler := player(near)
    var field := find("ExplorationSessionView") as Control
    var footer := find("ActionHintBar") as Control
    var help_matches := footer.find_child("HintItems", true, false).find_children("*", "Label", true, false).filter(
        func(lbl): return (lbl as Label).is_visible_in_tree() and "搜索" in (lbl as Label).text) if footer != null and footer.find_child("HintItems", true, false) != null else []
    var help: Label = help_matches[0] as Label if not help_matches.is_empty() else null
    var near_pot: bool = near.get("failure") == null and int(traveler.x) == 59 * 384 and int(traveler.y) == 16 * 384 \
        and int(traveler.facing) == 3 and near.fieldMenu.entryVisible
    check(near_pot, "The ordinary approach faces the unclaimed pot from the legal school tile")
    if not near_pot: return
    check(help != null, "ActionHintBar mounts visible Search label")
    if help == null: return
    var gesture := search_label(help,29,footer.get_global_rect())
    gesture.label = "search-gesture"
    samples.append(gesture)
    check(gesture.fits and "搜索" in help.text, "The live operation offers Search and its glyphs fit")
    if not failures.is_empty(): return
    await click_field_shortcut()
    var menu: Dictionary = state().fieldMenu
    var search_available: bool = menu.visible and not menu.requiresRelease and menu.menu.commands[3].enabled
    check(search_available, "Ordinary shortcut opens the available Search row at the pot")
    if not search_available: return
    for i in range(4):
        if int(state().fieldMenu.index) == 3: break
        await reading_input("up")
    menu = state().fieldMenu
    var selected: bool = menu.visible and int(menu.index) == 3 and menu.menu.commands[3].selected \
        and menu.menu.commands[3].enabled and not menu.requiresRelease
    check(selected, "Search is the enabled focused field command")
    if not selected: return
    var confirm: InputEventKey = InputMap.action_get_events("sf2_confirm").filter(func(e): return e is InputEventKey)[0].duplicate()
    confirm.pressed = true
    Input.parse_input_event(confirm)
    Input.flush_buffered_events()
    var found := state()
    var herb_received: bool = found.flags.any(func(flag): return int(flag) == 128)
    samples.append({"label":"search-activation","binding":OS.get_keycode_string(confirm.keycode),
        "wait":found.get("wait"),"token":found.get("token"),"receipt":found.get("search"),
        "flag":herb_received,"reader":found.dialoguePanel.visible,"guidance":guidance().visible})
    var search_found: bool = found.get("failure") == null and found.wait == "FieldSearchWait" and herb_received \
        and found.search is Dictionary and int(found.search.Kind) == 2 and int(found.search.Receipt.Flag) == 128 \
        and not guidance().visible and not found.fieldMenu.visible
    check(search_found, "Search row grants the real herb and opens its wait")
    if not search_found: return
    var token: int = int(found.token)
    var session: String = found.sessionId
    search_layout("activation",found,field,footer)
    # Sample the active reader after normal layout while the same input remains held.
    for phase in ["first-layout-frame","second-layout-frame"]:
        await process_frame
        var shown := state()
        var owns := search_owns_input(shown,session,token)
        check(owns, phase + ": held activation leaves the same Search reader owning input")
        if not owns: return
        if not check_search_layout(search_layout(phase,shown,field,footer)): return
    confirm = confirm.duplicate(); confirm.pressed = false; Input.parse_input_event(confirm); await frames()
    var released := state()
    var retained := search_owns_input(released,session,token)
    samples.append({"label":"search-release","wait":released.wait,"token":released.token,
        "reader":released.dialoguePanel.visible,"inputOwned":retained})
    check(retained, "Activation release preserves the Search reader and token")
    if not retained: return
    await reading_input("confirm")
    var returned := state()
    var handed_back: bool = returned.get("failure") == null and returned.get("sessionId") == session \
        and returned.canWaitAtInput and returned.wait == null \
        and not returned.dialoguePanel.visible and not returned.fieldMenu.visible \
        and returned.flags.any(func(flag): return int(flag) == 128)
    check(handed_back, "Fresh Confirm alone acknowledges Search and restores field input")
    if not handed_back: return
    samples.append({"label":"search-handoff","wait":returned.wait,"fieldInput":returned.canWaitAtInput,"flag":128})
    await reading_input("menu")
    var quit_button := find("SystemQuit") as Button
    check(quit_button != null and quit_button.is_visible_in_tree(), "Ordinary Quit is reachable")
    if quit_button == null or not quit_button.is_visible_in_tree(): return
    await reading_click(quit_button)
    if not await wait_slots("confirm-quit"): return
    var quit_state := slots()
    check(int(quit_state.selected) == 0, "Ordinary Quit starts at Cancel")
    if int(quit_state.selected) != 0: return
    await reading_input("down")
    quit_state = slots()
    check(int(quit_state.selected) == 1, "Down focuses the actual Quit choice")
    if int(quit_state.selected) != 1: return
    samples.append({"label":"ordinary-quit", "panel":quit_state.state,"selected":int(quit_state.selected)})
    var file := FileAccess.open(output, FileAccess.WRITE)
    if file == null: return
    file.store_string(JSON.stringify({"passed":failures.is_empty(), "checks":checks, "failures":failures,
        "case":case_name, "samples":samples}))
    file.close()
    await reading_input("confirm")
    check(false, "Ordinary Quit did not exit")


func run() -> void:
    if case_name in ["reading-field","reading-search"]:
        if output.is_empty() or not OS.get_environment("SF2_SAVE_NAMESPACE").begins_with("issue2457-"):
            push_error("Select disposable issue2457-* preferences and an explicit output"); quit(2); return
        preference_path = OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-preferences/input.json")
        await field_reading()
        finish()
        return
    if case_name in ["post-cabin", "post-save", "post-continue"]:
        await post_run()
        return
    var save_namespace := OS.get_environment("SF2_SAVE_NAMESPACE")
    if output.is_empty() or not (save_namespace.begins_with("issue1705-") or save_namespace.begins_with("issue2151-")):
        push_error("Use disposable issue1705-* or issue2151-* preferences and explicit output"); quit(2); return
    var namespace_root := OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE"))
    preference_path = namespace_root.path_join("sf2-preferences/input.json")
    slot_path = namespace_root.path_join("sf2-opening/slot1.json")
    node_added.connect(observe_node)
    root.size = Vector2i(1920,1080); root.position = Vector2i(-20000,-20000)
    host = load("res://Main.tscn").instantiate(); root.add_child(host); root.grab_focus(); await frames(10)
    check(root.has_focus(), "native window input owner")
    if case_name == "continue":
        check(not applied().ModernGuidance, "restart reads explicit Off")
        await open_witch_settings(); await select_setting("defaults"); await key(KEY_ENTER)
        check(settings().draft.ModernGuidance and not applied().ModernGuidance, "Restore defaults stages On only")
        await cancel_settings()
        check(not applied().ModernGuidance, "Cancel defaults preserves explicit Off")
        await key(KEY_DOWN); await key(KEY_DOWN); await key(KEY_ENTER)
        if await wait_slots("continue-slots"): await key(KEY_ENTER)
        for i in range(1800):
            if find("ExplorationSessionView") != null: break
            await process_frame
        await settle("ordinary-continue")
        check(not applied().ModernGuidance and not guidance().visible, "Continue never restores old preference")
        capture("continued-off")
        var previous_session: String = state().sessionId
        var original_slot := FileAccess.get_file_as_string(slot_path)
        await set_guidance(true)
        var continued := guidance()
        check(continued.visible and continued.sessionId == previous_session and continued.map == state().map,
            "On after Continue publishes the restored field's objective")
        capture("continued-on")
        await set_guidance(false)
        var preferences := FileAccess.get_file_as_string(preference_path)
        check(not FileAccess.file_exists(slot_path.replace("slot1.json", "slot2.json")), "New Game uses an empty owned second slot")
        await tap("menu")
        await choose_system_action("NewGame")
        await key(KEY_UP); await key(KEY_ENTER)
        if await wait_slots("new-game-slots"):
            await key(KEY_DOWN); await key(KEY_ENTER); await frames(4); await key(KEY_ENTER)
            if await wait_slots("enemy-targeting"): await key(KEY_ENTER)
            if await wait_slots("confirm-new-game"): await key(KEY_DOWN); await key(KEY_ENTER)
        for i in range(1800):
            if state().get("sessionId") != previous_session: break
            await process_frame
        check(state().get("sessionId") != previous_session and not applied().ModernGuidance and not guidance().visible,
            "real New Game keeps explicit Off without old session guidance")
        check(FileAccess.get_file_as_string(slot_path) == original_slot and FileAccess.get_file_as_string(preference_path) == preferences,
            "New Game retains old slot and preference bytes")
        capture("new-game-off"); finish(); return
    if case_name == "override":
        await open_witch_settings()
        await select_setting("assist"); await key(KEY_ENTER)
        check(settings().readOnly and not applied().ModernGuidance and (find("Setting_guidance") as Button).disabled, "read-only override disables guidance editing")
        await cancel_settings()
    var result: String = host.call("StartPreVoyageLocalizationObservation", OS.get_environment("SF2_HOST_UI_START"))
    check(result == "started", "ordinary selected content admits initial checkpoint: " + result)
    if result != "started": finish(); return
    await settle("initial")
    if case_name == "compact": await compact_flow()
    elif case_name == "town": await town_flow()
    elif case_name == "house": await house_flow()
    elif case_name == "override":
        var bytes := FileAccess.get_file_as_string(preference_path)
        await key(KEY_ENTER); await settle("override-invitation")
        check(72.0 in state().flags and not guidance().visible, "real invitation retains read-only Off")
        await menu_check(false)
        check(FileAccess.get_file_as_string(preference_path) == bytes, "read-only guidance override never publishes preferences")
    elif case_name == "revisit":
        check(state().map == "map-43" and 4.0 in state().flags and 612.0 in state().flags and not 72.0 in state().flags, "admitted completed F612 house revisit")
        check(guidance().visible and guidance().get("objectiveKey") == "guidance.ancient-shrine-goal" and
            guidance().get("routeKey") == null,
            "F612 revisit retains the Ancient Shrine goal")
        await menu_check(true)
        var flags: Array = state().flags
        await key(KEY_UP); await settle("revisit-move")
        check(state().flags == flags and guidance().visible and guidance().get("objectiveKey") == "guidance.ancient-shrine-goal",
            "revisit movement retains current goal without replaying the scene")
        capture("revisit")
    elif case_name == "save":
        await key(KEY_F10); await key(KEY_DOWN); await key(KEY_ENTER)
        if await wait_slots("save-slots"):
            await key(KEY_ENTER); await key(KEY_DOWN); await key(KEY_ENTER)
            if await wait_slots("saved"): await key(KEY_ENTER)
        check(FileAccess.file_exists(slot_path), "already eligible ordinary save succeeds")
        var saved := FileAccess.get_file_as_string(slot_path)
        capture("saved-guidance")
        await set_guidance(false)
        check(FileAccess.get_file_as_string(slot_path) == saved, "guidance never writes gameplay slot")
        capture("saved-then-off")
    finish()

func finish() -> void:
    if ended: return
    if case_name.begins_with("post-"):
        ended = true
        write_post_report()
        quit(1)
        return
    if host != null and find("ExplorationSessionView") != null: capture("terminal")
    ended = true
    var file := FileAccess.open(output, FileAccess.WRITE)
    if file != null:
        file.store_string(JSON.stringify({"passed":failures.is_empty(), "checks":checks, "failures":failures,
            "case":case_name, "samples":samples})); file.close()
    if is_instance_valid(host): host.queue_free()
    await frames(12)
    quit(0 if failures.is_empty() and file != null else 1)

# The post-voyage cases use a settled input boundary and report only finite checkpoints.
func post_entry() -> Dictionary:
    return observation(find("SessionEntryView"), "ReadEntryObservationJson")

func post_opening() -> Dictionary:
    return observation(host, "ReadOpeningObservationJson")

func input_host() -> Dictionary:
    return observation(host, "ReadSettingsHostObservationJson")

func tap(action: String) -> void:
    for event in InputMap.action_get_events("sf2_" + action):
        if event is InputEventKey:
            await key(event.keycode)
            return
    check(false, "Keyboard binding for " + action)

func post_sample(label: String) -> void:
    var s := state()
    var p := player(s)
    var e := post_entry()
    var h := input_host()
    var prep := observation(host, "ReadEntryPreparationObservationJson")
    samples.append({"label":label, "map":s.get("map"), "position":[int(p.get("x", 0)) / 384, int(p.get("y", 0)) / 384],
        "facing":p.get("facing"), "flags":s.get("flags"), "partyLists":s.get("partyLists"),
        "egressMap":s.get("egressMap"), "sessionId":s.get("sessionId"), "settledFieldEntry":s.get("settledFieldEntry"),
        "waitingAtInput":s.get("waitingAtInput"), "releaseBarrier":h.get("releaseBarrier"), "held":h.get("held"),
        "wait":s.get("wait"), "textId":s.get("textId"), "canWaitForChoice":s.get("canWaitForChoice"),
        "choiceRequiresRelease":s.get("choiceRequiresRelease"), "choice":s.get("choiceProjection"),
        "guidance":s.get("guidance"), "entryStage":e.get("stage"), "continueText":e.get("continueText"),
        "entryFailure":e.get("failure"), "entryAssetError":e.get("assetError"), "systemMenu":selected_menu(),
        "openingActive":post_opening().get("active"), "openingError":post_opening().get("error"),
        "slots":slots(), "fieldError":s.get("failure"), "presentationError":s.get("presentation", {}).get("error"),
        "localizationFallback":s.get("displayFallback"), "peakWorkingSet":prep.get("peakWorkingSet")})

func post_until(ready: Callable, label: String) -> bool:
    var end := Time.get_ticks_msec() + 20000
    while Time.get_ticks_msec() < end:
        if ready.call(): return true
        await process_frame
    check(false, label)
    post_sample("timeout: " + label)
    return false

func post_ok(ok: bool, message: String) -> bool:
    check(ok, message)
    if not ok: post_sample("failed: " + message)
    return ok

func tile() -> Vector2i:
    var p := player(state())
    return Vector2i(int(p.get("x", -384)) / 384, int(p.get("y", -384)) / 384)

func numbers(values: Array) -> Array:
    return values.map(func(value): return int(value))

func ready_field() -> bool:
    var s := state()
    var h := input_host()
    return s.get("settledFieldEntry", false) and root.has_focus() and not h.get("held", true) and not h.get("releaseBarrier", true) and post_entry().is_empty() and not post_opening().get("active", true)

func expected_aid(goal: String, detail: Variant = null) -> bool:
    var aid := guidance()
    var content: String = aid.get("text", "")
    var paragraphs := content.split("\n")
    var expected_detail: Variant = null if detail == null else "guidance." + detail
    return aid.get("visible", false) and aid.get("map") == state().get("map") \
        and aid.get("sessionId") == state().get("sessionId") and aid.get("objectiveKey") == "guidance." + goal \
        and aid.get("routeKey") == expected_detail and paragraphs.size() == (1 if detail == null else 2) \
        and not content.contains("Message unavailable") and not content.ends_with("\n")

func healthy_field() -> bool:
    var s := state()
    return s.get("failure") == null and s.get("presentation", {}).get("error") == null and s.get("displayFallback") == null

func cabin_choice_ready() -> bool:
    var s := state()
    return s.get("wait") == "ChoiceWait" and s.get("canWaitForChoice", false) and not s.get("choiceRequiresRelease", true) and not s.get("gameplayHeld", true) and s.get("choiceProjection", {}).get("visible", false)

func post_cabin() -> bool:
    if not await post_until(func(): return ready_field() and expected_aid("help-ship-crew", "bring-plank"), "Cabin admits settled input and renders guidance"): return false
    var s := state()
    var flags := numbers(s.flags)
    var members := [0, 1, 2, 3, 4, 5]
    if not post_ok(s.map == "map-14" and tile() == Vector2i(40,8) and int(player(s).facing) == 2 and
            700 in flags and 703 in flags and not 89 in flags and not 257 in flags and
            numbers(s.partyLists.Joined) == members and numbers(s.partyLists.Active) == members and healthy_field(), "First cabin predecessor"): return false
    post_sample("cabin-start")
    for move in [["right",41,8],["up",41,7],["up",41,6],["up",41,5],
            ["right",42,5],["right",43,5],["right",44,5]]:
        await tap(move[0])
        if not await post_until(func(): return ready_field() and tile() == Vector2i(move[1], move[2]), "Settled plank approach " + str(move)): return false
    await tap("right")
    for attempt in range(20):
        if cabin_choice_ready(): break
        if not await post_until(func(): return cabin_choice_ready() or state().get("canWaitForText", false), "Plank dialogue input or choice ready"): return false
        if not cabin_choice_ready(): await tap("confirm")
    if not post_ok(cabin_choice_ready() and tile() == Vector2i(45,5) and not guidance().get("visible", true) and healthy_field(), "Plank choice is visible and ready after release; field guidance hidden"): return false
    post_sample("choice-ready")
    if state().choice.Work.Yes: await tap("right")
    if not await post_until(func(): return cabin_choice_ready() and not state().choice.Work.Yes and state().choiceProjection.no.begins_with("› "), "No selected and released before Confirm"): return false
    post_sample("choice-no")
    await tap("confirm")
    if not await post_until(func(): return ready_field() and expected_aid("help-ship-crew", "bring-plank"), "No returns control and cabin guidance"): return false
    flags = numbers(state().flags)
    if not post_ok(state().map == "map-14" and tile() == Vector2i(45,5) and 257 in flags and not 89 in flags and healthy_field(), "Decline writes F257 without boarding"): return false
    post_sample("cabin-return")
    await tap("left")
    if not await post_until(func(): return ready_field() and tile() == Vector2i(44,5) and expected_aid("help-ship-crew", "bring-plank"), "One ordinary Left after No"): return false
    post_sample("cabin-step")
    return post_ok(healthy_field(), "Cabin step has no field or presentation failure")

func post_menu(action: String) -> bool:
    await tap("menu")
    if not await post_until(func(): return not selected_menu().is_empty(), "System Menu opens at real field input"): return false
    var button := find("System" + action) as Button
    if not post_ok(button != null and not button.disabled, action + " is enabled"): return false
    for step in range(6):
        if selected_menu() == action:
            post_sample("system-" + action)
            await tap("confirm")
            return true
        await tap("up")
    return post_ok(false, action + " is reachable")

func slot_stage(expected: String) -> bool:
    return await post_until(func(): return slots().get("state") == expected, "Slot stage " + expected)

func post_slot_files() -> PackedStringArray:
    var directory := slot_path.get_base_dir()
    var files := PackedStringArray()
    for name_ in DirAccess.get_files_at(directory):
        if name_.begins_with("slot") and name_.ends_with(".json") and name_.get_basename().trim_prefix("slot").is_valid_int():
            files.append(directory.path_join(name_))
    return files

func post_payload() -> Dictionary:
    var files := post_slot_files()
    if files.size() != 1: return {}
    slot_path = files[0]
    var envelope: Variant = JSON.parse_string(FileAccess.get_file_as_string(slot_path))
    if not envelope is Dictionary: return {}
    var record: Variant = JSON.parse_string(Marshalls.base64_to_utf8(envelope.payload))
    if not record is Dictionary or int(record.slot) != int(slot_path.get_file().get_basename().trim_prefix("slot")):
        return {}
    return record

func pacalon_progress(s: Dictionary) -> bool:
    var flags := numbers(s.get("flags", []))
    return (s.get("map") == "map-2" and s.get("egressMap") == "map-25" and
        526 in flags and not 530 in flags and 19 in numbers(s.partyLists.Joined) and 19 in numbers(s.partyLists.Reserve))

func post_save() -> bool:
    if not await post_until(func(): return ready_field() and expected_aid("explore-pacalon"), "Pacalon admits settled input and renders guidance"): return false
    if not post_ok(pacalon_progress(state()) and tile() == Vector2i(21,30) and int(player(state()).facing) == 1 and healthy_field(), "First drought-state Pacalon predecessor with Ketto refuge"): return false
    if not post_ok(post_slot_files().is_empty(), "The ordinary Save starts with no numbered slots"): return false
    var last_error := ""
    var deadline := Time.get_ticks_msec() + 15000
    while Time.get_ticks_msec() < deadline:
        if ready_field():
            var offer: Dictionary = observation(host, "ReadPersistenceObservationJson").availability
            if offer.Allowed: break
            var error := str(offer.Error)
            if error != last_error:
                samples.append({"label":"capture-pending", "error":error})
                last_error = error
        await frames(3)
    if not post_ok(ready_field() and observation(host, "ReadPersistenceObservationJson").availability.Allowed,
            "Production capture reaches a legal boundary: " + last_error): return false
    post_sample("pacalon-before-save")
    if not await post_menu("Save") or not await slot_stage("save-slots"): return false
    if not post_ok(int(slots().selected) == 0 and str(slots().choices[0]).begins_with("Create"), "Create is the first Save row"): return false
    post_sample("save-slots")
    await tap("confirm")
    if not await slot_stage("confirm-save"): return false
    await tap("down")
    await tap("confirm")
    if not await slot_stage("saved"): return false
    var record := post_payload()
    if not post_ok(int(record.get("formatVersion", -1)) == 8 and int(record.sequence) == 1, "Ordinary Save published a numbered v8 slot"): return false
    post_sample("pacalon-saved")
    samples[-1].record = {"version":int(record.formatVersion), "slot":int(record.slot),
        "sequence":int(record.sequence), "bytes":FileAccess.get_file_as_bytes(slot_path).size()}
    await tap("confirm")
    return await post_until(func(): return ready_field() and slots().is_empty(), "Saved Return restores field input")

func witch_text_ready(id: int) -> bool:
    var e := post_entry()
    return (e.get("stage") == "continue-dialogue" and e.get("continueText") != null and
        int(e.continueText) == id and not e.get("latched", true))

func witch_text(id: int) -> bool:
    if not await post_until(func(): return witch_text_ready(id), "Witch text %d after input release" % id): return false
    var e := post_entry()
    post_sample("witch-%d" % id)
    return post_ok(e.dialogue.visible and e.dialogue.lines > 0 and not e.dialogue.moreBelow and e.failure == null and e.assetError == null and state().get("sessionId") == null and not input_host().get("held", true), "Witch text %d precedes the mount and input is released" % id)

func post_continue() -> bool:
    var record := post_payload()
    if not post_ok(int(record.get("formatVersion", -1)) == 8 and int(record.sequence) == 1,
            "Fresh process uses the single published v8 slot"): return false
    var original := FileAccess.get_file_as_string(slot_path)
    var slot_label := "Slot %d · " % int(record.slot)
    await tap("confirm")
    if not await post_until(func(): return post_entry().get("stage") == "dialogue", "Witch greeting mounted"): return false
    await tap("equipment")
    if not await post_until(func(): return post_entry().get("selectedAction") == "Continue", "Ordinary Witch Continue selected"): return false
    await tap("confirm")
    if not await witch_text(225): return false
    if not post_ok(slots().is_empty(), "No slot page before acknowledging 225"): return false
    await tap("confirm")
    if not await slot_stage("continue-slots"): return false
    var choices: Array = slots().choices
    var target := choices.find_custom(func(value): return str(value).begins_with(slot_label))
    if not post_ok(target >= 0, "Published numbered slot appears in Continue"): return false
    for step in range(maxi(0, target - int(slots().selected))): await tap("down")
    for step in range(maxi(0, int(slots().selected) - target)): await tap("up")
    if not post_ok(int(slots().selected) == target, "Published slot selected"): return false
    post_sample("continue-slots")
    await tap("confirm")
    if not await witch_text(226): return false
    await tap("confirm")
    if not await witch_text(224): return false
    await tap("confirm")
    if not await post_until(func(): return ready_field() and expected_aid("explore-pacalon"), "Cold Continue restores field input and recomputes the current objective"): return false
    var s := state()
    var saved_party: Dictionary = record.data.party
    var saved_registers: Dictionary = record.data.registers
    var expected_active: Array = saved_party.activeAllies.map(func(id): return int(str(id).trim_prefix("ally-")))
    if not post_ok(pacalon_progress(s) and tile() == Vector2i(21,30) and int(player(s).facing) == 1 and
            numbers(s.flags) == numbers(saved_registers.flags) and numbers(s.partyLists.Active) == expected_active and
            s.egressMap == saved_registers.egressMap and healthy_field(), "Restored pose, flags, formation and refuge match the slot"): return false
    post_sample("pacalon-continued")
    await tap("up")
    if not await post_until(func(): return ready_field() and tile() == Vector2i(21,29) and expected_aid("explore-pacalon"), "One ordinary Up after Continue"): return false
    post_sample("pacalon-step")
    return post_ok(healthy_field() and FileAccess.get_file_as_string(slot_path) == original, "Cold Continue and movement preserve the slot bytes")

func post_run() -> void:
    var save_root := OS.get_environment("SF2_SAVE_ROOT")
    var space := OS.get_environment("SF2_SAVE_NAMESPACE")
    if output.is_empty() or not save_root.is_absolute_path() or not space.begins_with("issue2436-") or space.get_file() != space or DisplayServer.get_name() == "headless":
        push_error("Use an owned issue2436-* native namespace and explicit output")
        quit(2)
        return
    slot_path = save_root.path_join(space).path_join("sf2-opening/slot1.json")
    root.size = Vector2i(1920,1080)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    root.grab_focus()
    if not await post_until(func(): return not InputMap.action_get_events("sf2_equipment").is_empty() and (find("OpeningSkip") != null or post_entry().get("stage") == "title"), "Ordinary entry initializes"): finish(); return
    if post_opening().get("active", false): await tap("equipment")
    if not await post_until(func(): return post_entry().get("stage") == "title" and not post_opening().get("active", true) and not input_host().get("releaseBarrier", true), "Opening exited to Title"): finish(); return
    if not post_ok(root.has_focus() and find("OpeningSkip") == null and post_opening().get("journey") == null and post_opening().get("error") == null, "Native input owner at Title with no session, opening or Witch overlay"): finish(); return
    post_sample("title")
    var flow_ok: bool
    if case_name == "post-continue":
        flow_ok = await post_continue()
    else:
        var result: String = host.call("StartPreVoyageLocalizationObservation", OS.get_environment("SF2_HOST_UI_START"))
        if not post_ok(result == "started", "Production reader admits pre-session start: " + result): finish(); return
        flow_ok = await post_cabin() if case_name == "post-cabin" else await post_save()
    if not flow_ok or not await post_menu("Quit") or not await slot_stage("confirm-quit"):
        finish()
        return
    await tap("down")
    if not post_ok(int(slots().selected) == 1, "Ordinary Quit selected in confirmation"): finish(); return
    post_sample("quit-confirmation")
    write_post_report()
    await tap("confirm")
    await create_timer(4).timeout
    check(false, "Ordinary Quit did not exit the process")
    finish()

func write_post_report() -> void:
    var file := FileAccess.open(output, FileAccess.WRITE)
    if file != null:
        file.store_string(JSON.stringify({"passed":failures.is_empty(), "checks":checks, "failures":failures, "case":case_name, "samples":samples}))
        file.close()
