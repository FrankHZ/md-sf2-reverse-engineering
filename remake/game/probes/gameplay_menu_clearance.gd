extends "res://probes/engine_demo_battle_ui_observation.gd"

# Read mounted controls and send ordinary input after a controlled field or battle start.
var menu_button: Button
var geometry_errors: Array[String] = []

func ui_scale_for(vp: Rect2) -> float:
    return minf(vp.size.x / 1920.0, vp.size.y / 1080.0) if (vp.size.x > 1920.0 and vp.size.y > 1080.0) else 1.0


func ui_to_viewport_rect(r: Dictionary) -> Dictionary:
    var s := ui_scale_for(root.get_visible_rect())
    return {"x": r.x * s, "y": r.y * s, "width": r.width * s, "height": r.height * s}


func world_rect_to_ui(r: Rect2) -> Rect2:
    var s := ui_scale_for(root.get_visible_rect())
    return Rect2(r.position / s, r.size / s)


func click_ui(r: Dictionary) -> void:
    await click(ui_to_viewport_rect(r))


func measure(page: String, controls: Array, labels: Array = []) -> void:
    var button := menu_button.get_global_rect()
    var viewport := root.get_visible_rect()
    var scale := ui_scale_for(viewport)
    var ui_vp := Rect2(Vector2.ZERO, viewport.size / scale)
    var area_w := minf(1920.0, ui_vp.size.x)
    var area := Rect2((ui_vp.size.x - area_w) / 2.0, 0.0, area_w, ui_vp.size.y)
    var bar := host.find_child("ActionHintBar",true,false) as Control
    var bar_rect := bar.get_global_rect() if bar != null else Rect2()
    if not menu_button.is_visible_in_tree() or menu_button.disabled or bar == null or not bar.is_visible_in_tree() \
            or not is_equal_approx(bar_rect.end.y, area.end.y - 26.0) or not bar_rect.grow(1.0).encloses(button):
        geometry_errors.append(page + ": Menu unavailable or outside ActionHintBar anchor")
    var reservation := bar_rect.grow_side(SIDE_TOP, 12)
    var row := native_reading_sample(self, page)
    var runtime: Dictionary = JSON.parse_string(host.call("ReadEntryPreparationObservationJson"))
    row.merge({"page":page, "window":str(viewport.size), "uiScale":scale, "menu":str(button), "controls":{}, "labels":[],
        "transform":str(root.get_final_transform()), "input":"Godot InputEvent", "peakWorkingSet":runtime.peakWorkingSet})
    for control: Control in controls:
        var bounds := control.get_global_rect()
        row.controls[str(control.name)] = str(bounds)
        var inside_bar := bar != null and (control == bar or bar.is_ancestor_of(control))
        if not control.is_visible_in_tree() or not ui_vp.grow(1.0).encloses(bounds) or (not inside_bar and bounds.intersects(reservation)):
            geometry_errors.append(page + ": " + str(control.name) + " hidden, clipped or covered by ActionHintBar")
    if demo_case == "relative-decision" and "CommandPanel" in row.controls:
        var layout := view.find_child("CommandMenu",true,false).get_node("Layout")
        var commands := layout.get_node("CommandPanel") as Control
        var detail := layout.get_node("DescriptionPanel") as Control
        var live: Dictionary = state().menu.layout
        row.rows = live.commands.map(func(command): return command.rect)
        row.reading = live.reader.rect
        for command in row.rows:
            if not commands.get_global_rect().encloses(reading_bounds(command)):
                geometry_errors.append(page + ": command row escapes its frame")
        if not detail.get_global_rect().encloses(reading_bounds(row.reading)):
            geometry_errors.append(page + ": clipped reader escapes its frame")
    for label: Label in labels:
        var glyphs := Rect2()
        for i in label.text.length():
            var character := label.get_character_bounds(i)
            if character.has_area():
                character = label.get_global_transform() * character
                glyphs = glyphs.merge(character) if glyphs.has_area() else character
        row.labels.append({"text":label.text, "glyphs":str(glyphs)})
        var inside_bar := bar != null and bar.is_ancestor_of(label)
        if not label.is_visible_in_tree() or not glyphs.has_area() or not label.get_global_rect().grow(1).encloses(glyphs) or (not inside_bar and reservation.intersects(glyphs)):
            geometry_errors.append(page + ": clipped or covered label " + label.text)
    samples.append(row)

func cover(by_click: bool) -> bool:
    var caller := view
    var before := state()
    var stable := resources(before) if before.has("stage") else field_position(before)
    if by_click:
        var point := root.get_final_transform() * ((menu_button.get_global_rect().end - Vector2(3,3)) * ui_scale_for(root.get_visible_rect()))
        await move_mouse(point); await mouse(point,true)
        if not expect(host.find_child("SystemMenuView",true,false) == null,"Press alone leaves caller active"): return false
        await mouse(point,false)
    else: await act("menu")
    var settings := host.find_child("SystemSettings",true,false) as Button
    if not expect(settings != null and settings.theme_type_variation == "EntrySelectedButton" and not caller.can_process() and
            host.find_child("SystemResume",true,false) == null,
            "Menu opens focused on Settings and pauses its caller"): return false
    await act("cancel")
    var after := state()
    return expect(caller.can_process() and menu_button.is_visible_in_tree() and
        stable == (resources(after) if before.has("stage") else field_position(after)) and
        before.get("selection") == after.get("selection") and before.get("candidate") == after.get("candidate") and
        before.get("menu",{}).get("command") == after.get("menu",{}).get("command") and
        before.get("inspection",{}).get("cursor") == after.get("inspection",{}).get("cursor") and
        before.get("inspection",{}).get("page") == after.get("inspection",{}).get("page"),
        "Back restores the running caller, selection and cursor")

func field_position(s: Dictionary) -> Array:
    return [s.sessionId, s.map, s.entities[0].x, s.entities[0].y, s.gold]

func field() -> bool:
    if not await wait_for(func(s):return s.get("canWaitAtInput",false),"settled field"): return false
    var footer := host.find_child("ActionHintBar",true,false)
    var adventure := footer.find_child("FieldMenuShortcut",true,false)
    var binding := footer.find_child("FieldMenuEntry",true,false)
    var title := footer.find_child("FieldMenuTitle",true,false)
    var items_row := footer.find_child("HintItems",true,false)
    var field_labels: Array = [binding, title]
    if items_row != null:
        for child in items_row.find_children("*", "Label", true, false):
            if child is Label and child.is_visible_in_tree():
                field_labels.append(child)
    measure("field", [footer,adventure], field_labels)
    for key in ["normal","hover","pressed","disabled"]:
        var style := menu_button.get_theme_stylebox(key) as StyleBoxFlat
        if not expect(style != null and style.border_width_left == 1,"Menu single outline in "+key): return false
    if not expect(menu_button.get_theme_stylebox("focus") is StyleBoxFlat,"Menu has separate focus outline"): return false
    if not await cover(true): return false
    await click_ui(control_rect(adventure))
    if not expect(state().fieldMenu.visible,"Adventure entry clickable after host Back"): return false
    await act("cancel")
    return expect(state().canWaitAtInput and not state().fieldMenu.visible,"Back restores exploration")

func bar_hint_labels(bar: Node) -> Array:
    var labels: Array = []
    var items_row := bar.find_child("HintItems", true, false)
    if items_row != null:
        for child in items_row.find_children("*", "Label", true, false):
            if child is Label and child.is_visible_in_tree():
                labels.append(child)
    return labels

func inspect_map() -> bool:
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    var inspection := view.find_child("Inspection",true,false)
    if not expect(inspection.get_node_or_null("InspectionFooter") == null, "Inspection retired internal InspectionFooter"): return false
    var hover := inspection.get_node("HoverCard") as Control
    var footer := host.find_child("ActionHintBar",true,false) as Control
    var back := footer.find_child("FieldMenuShortcut",true,false) as Button
    var terrain := inspection.get_node("TerrainPanel") as Control
    measure("inspection-unit", [hover,terrain,footer,back], hover.find_children("*","Label",true,false) + bar_hint_labels(footer))
    if not expect(state().inspection.hover.actor == state().actor,"Acting unit in hover card"): return false
    var cell: Dictionary = state().inspection.cursor
    var subject := world_rect_to_ui(Rect2(cell_point(cell.X,cell.Y)-Vector2(48,48),Vector2(96,96)))
    if not expect(not hover.get_global_rect().intersects(subject),"Card clears inspected unit"): return false
    if demo_case == "relative-inspection":
        if not await resize_geometry(Vector2i(2560,1440),"wide-cursor",[hover,terrain,footer,back]): return false
        subject = world_rect_to_ui(Rect2(cell_point(cell.X,cell.Y)-Vector2(48,48),Vector2(96,96)))
        if not expect(not hover.get_global_rect().intersects(subject.grow(16)) and state().inspection.cursor == cell,
            "Cursor stack still clears its projected unit after Menu clearance"): return false
    if not await cover(true): return false
    await act("down")
    if not expect(state().inspection.hover.actor == null,"Reach adjacent empty ground"): return false
    measure("inspection-ground",[terrain,footer,back],bar_hint_labels(footer))
    await act("confirm")
    if not await inspect_page("Options"): return false
    var options: Dictionary = state().inspection.options
    if demo_case == "relative-inspection":
        var options_panel := inspection.get_node("Options") as Control
        if not await resize_geometry(Vector2i(2560,1440),"wide-options",[options_panel]): return false
        options = state().inspection.options
        if not expect(reading_bounds(options.rect).position.is_equal_approx(Vector2(1332,160)),
            "Options keeps its logical 1080p right dock under decoupled scaling"): return false
    await click_ui(options.commandList.rows[1].rect)
    if not await inspect_page("Map"): return false
    var panel := inspection.get_node("Overview") as Control
    var clients := [Vector2i(1920,1080),Vector2i(2560,1440)] if demo_case == "relative-inspection" \
        else [Vector2i(2560,1440),Vector2i(1920,1080)]
    for window in clients:
        if demo_case == "relative-inspection":
            if not await resize_geometry(window,"overview-"+str(window),[panel,footer]): return false
            if not expect(is_equal_approx(panel.position.y, 32.0),
                "Map starts at the top gameplay inset without top-right Menu tax"): return false
        else:
            root.size = window; await frames(6)
        measure("overview",[panel,footer],[panel.get_node("Legend")] + bar_hint_labels(footer))
        if not await cover(demo_case == "relative-inspection"): return false
    var s := state()
    var overview: Dictionary = s.inspection.overview
    var unit: Dictionary = overview.units[0]
    var map: Dictionary = overview.map
    var point := panel.global_position + Vector2(map.x+(unit.Position.X+0.5)*map.width/s.mapWidth,
        map.y+(unit.Position.Y+0.5)*map.height/s.mapHeight)
    await click_ui({"x":point.x-1,"y":point.y-1,"width":2,"height":2})
    if not expect(state().inspection.page == "Cursor" and state().inspection.cursor == unit.Position,
            "Click on relocated map returns to the chosen unit"): return false
    if demo_case == "relative-inspection":
        var rclick := Vector2(2160, 720)
        var s_ui := ui_scale_for(root.get_visible_rect())
        for candidate in [Vector2(2160, 720), Vector2(2040, 540), Vector2(2240, 240)]:
            var ui_pt: Vector2 = candidate / s_ui
            if not hover.get_global_rect().has_point(ui_pt) and not terrain.get_global_rect().has_point(ui_pt) \
                    and not footer.get_global_rect().has_point(ui_pt) and not menu_button.get_global_rect().has_point(ui_pt):
                rclick = candidate
                break
        var rp := InputEventMouseButton.new()
        rp.button_index = MOUSE_BUTTON_RIGHT; rp.position = rclick; rp.pressed = true
        Input.parse_input_event(rp); await frames(2)
        var jitter := InputEventMouseMotion.new()
        jitter.position = rclick + Vector2(1, 0); jitter.relative = Vector2(1, 0)
        Input.parse_input_event(jitter); await frames(2)
        var rr := InputEventMouseButton.new()
        rr.button_index = MOUSE_BUTTON_RIGHT; rr.position = rclick + Vector2(1, 0); rr.pressed = false
        Input.parse_input_event(rr); await frames(3)
        if not expect(not state().inspection.active, "Right-click with 1px motion at 2560x1440 exits inspection"): return false
        root.size = Vector2i(1920,1080); await frames(6)
    else:
        await act("cancel")
    return await settled()

func battle() -> bool:
    if not await enter_battle(): return false
    if not await wait_for(func(_s):return board().settled,"camera settles"): return false
    if not await inspect_map(): return false
    await act("confirm")
    for i in range(posmod(1-state().menu.command,4)): await act("down")
    var layout := view.find_child("CommandMenu",true,false).get_node("Layout")
    await frames(8)
    var footer := layout.get_node("DescriptionPanel")
    var reader := footer.find_child("Reader",true,false)
    var reading_area := reader.get_node("ReadingArea")
    var body := reader.find_child("Body",true,false)
    for window in [Vector2i(1920,1080),Vector2i(2560,1440),Vector2i(1920,1080)]:
        root.size = window; await frames(6)
        if not await wait_for(func(_s):return board().settled,"decision camera after resize"): return false
        measure("decision",[layout.get_node("ActorCard"),layout.get_node("Commands"),footer,reading_area],
            [body])
        if not expect(reading_area.clip_contents and reading_area.get_global_rect().intersects(body.get_global_rect()),
                "Selected refusal is mounted in the clipped reader"): return false
        var actor_cell := world_rect_to_ui(Rect2(cell_point(state().previewX,state().previewY) - Vector2(48,48),Vector2(96,96)))
        samples[-1].actorCell = str(actor_cell); samples[-1].cameraSettled = board().settled
        if not expect(not footer.get_global_rect().intersects(actor_cell),"Reason clears the acting unit"): return false
        if not expect(state().menu.layout.commands[1].selected,"Magic row remains selected"): return false
        if window.y == 1440 and not expect(footer.size.x == layout.get_node("ActorCard").size.x,
                "Long reason uses normal column when height permits"): return false
    await act("cancel")
    if not expect(state().stage == "Movement","Mapped Cancel restores movement"): return false
    await act("confirm")
    for i in range(posmod(1-state().menu.command,4)): await act("down")
    var main: Dictionary = state().menu.layout
    if not await cover(false): return false
    await click_ui(main.commands[0].caption)
    if not expect(state().menu.page == "Target","Click on Attack caption opens targets"): return false
    measure("target",[layout.get_node("TargetCard"),layout.get_node("DescriptionPanel"),layout.find_child("Navigation",true,false)])
    if not await cover(true): return false
    if not expect(state().menu.page == "Target","Host Back restores targeting"): return false
    var target: Dictionary = state().actors.filter(func(a):return a.id == state().candidate)[0]
    var point := cell_point(target.x,target.y)
    await click({"x":point.x-1,"y":point.y-1,"width":2,"height":2})
    var scene := view.find_child("SceneUi",true,false)
    if not await wait_for(func(s):return s.scene.phase != null and scene.is_visible_in_tree(),"ordinary attack enters close-up"): return false
    measure("close-up",[scene.get_node("ActorCard"),scene.get_node("TargetCard")])
    return true

func resize_geometry(client: Vector2i, label: String, controls: Array) -> bool:
    var first := {"seen":false}
    var draw := func() -> void:
        if first.seen or DisplayServer.window_get_size(root.get_window_id()) != client: return
        first.seen = true
        measure(label + "-first-draw", controls)
    RenderingServer.frame_pre_draw.connect(draw)
    root.size = client
    for attempt in 90:
        if first.seen: break
        await process_frame
    RenderingServer.frame_pre_draw.disconnect(draw)
    if not expect(first.seen and DisplayServer.window_get_native_handle(DisplayServer.WINDOW_HANDLE) != 0,
            "First draw at actual HWND client " + str(client)): return false
    await frames(5)
    measure(label + "-settled", controls)
    return expect(geometry_errors.is_empty(), str(geometry_errors))

func decision_placement(layout: Control) -> bool:
    var viewport := root.get_visible_rect()
    var scale := ui_scale_for(viewport)
    var ui_vp := Rect2(Vector2.ZERO, viewport.size / scale)
    var area_w := minf(1920.0, ui_vp.size.x)
    var area := Rect2((ui_vp.size.x - area_w) / 2.0, 0.0, area_w, ui_vp.size.y)
    var card := layout.get_node("ActorCard") as Control
    var detail := layout.get_node("DescriptionPanel") as Control
    var region := area.grow(-32)
    var actor_cell := world_rect_to_ui(Rect2(cell_point(state().previewX,state().previewY) - Vector2(48,48),Vector2(96,96)))
    samples.append({"label":"decision-anchors","area":str(region),"uiScale":scale,"actor":str(actor_cell),
        "card":str(card.get_global_rect()),"reader":state().menu.layout.reader,"boardExtent":str(view.get_node("MapViewport").size)})
    return expect(region.grow(1.0).encloses(card.get_global_rect()) and region.grow(1.0).encloses(detail.get_global_rect())
        and is_equal_approx(card.position.y, area.position.y + 32) and is_equal_approx(detail.get_global_rect().end.y, area.end.y - 120)
        and not detail.get_global_rect().intersects(actor_cell.grow(16))
        and view.get_node("MapViewport").size == viewport.size and board().cellSize == 96,
        "Decision stack fits the logical area above ActionHintBar and clears the actor; the board still fills the native viewport")

func relative_decision() -> bool:
    if not await enter_battle() or not await settled(): return false
    await act("down")
    if not await settled(): return false
    await act("confirm")
    if not expect(state().menu.page == "Main", "Actual movement stop opens Main"): return false
    var layout := view.find_child("CommandMenu",true,false).get_node("Layout") as Control
    var controls := [layout.get_node("ActorCard"),layout.get_node("CommandPanel"),layout.get_node("DescriptionPanel")]
    if not await resize_geometry(Vector2i(1600,900),"fitted-main",controls) or not decision_placement(layout): return false
    if not await resize_geometry(Vector2i(1920,1080),"baseline-main",controls) or not decision_placement(layout): return false
    var original := state()
    var magic: Dictionary = original.menu.layout.commands[1].rect
    var point := Vector2(magic.x + magic.width/2, magic.y + magic.height/2) * ui_scale_for(root.get_visible_rect())
    await move_mouse(point); await mouse(point,true)
    if not await resize_geometry(Vector2i(3560,2089),"near-4k-main",controls) or not decision_placement(layout): return false
    magic = state().menu.layout.commands[1].rect
    point = Vector2(magic.x + magic.width/2, magic.y + magic.height/2) * ui_scale_for(root.get_visible_rect())
    await move_mouse(point); await mouse(point,false)
    if not expect(state().menu.page == "Main" and resources(state()) == resources(original),
        "Old Main press cannot pick its relocated row"): return false
    var row: Dictionary = state().menu.layout.commands[0].rect
    await click_ui({"x":row.x + row.width / 2,"y":row.y + row.height + 2,"width":0,"height":0})
    if not expect(state().menu.page == "Main", "Gap between command rows is inert"): return false
    await click_ui(magic)
    if not expect(state().menu.page == "Magic", "Fresh click at scaled Magic row works"): return false
    var child := state()
    if not await cover(true): return false
    if not expect(state().menu.layout.reader.scroll == child.menu.layout.reader.scroll,
        "System Back preserves Magic reading offset"): return false
    await act("confirm")
    if not expect(state().menu.page == "Target" and state().candidate != null,"Magic opens an actual target offer"): return false
    if not await resize_geometry(Vector2i(1920,1080),"target-resize-back",
            [layout.get_node("TargetCard"),layout.get_node("DescriptionPanel")]): return false
    if not await cover(true): return false
    await act("cancel"); await act("cancel")
    return expect(state().menu.page == "Main" and resources(state()) == resources(original),
        "Target and Magic Back restore Main without a transaction")

func relative_inspection() -> bool:
    if not await enter_battle() or not await settled() or not await inspect_map(): return false
    await act("confirm"); await act("attack")
    if not expect(state().menu.page == "Target" and state().candidate != null, "Adjacent authored enemy is targetable"): return false
    await act("confirm")
    var scene := view.find_child("SceneUi",true,false)
    if not await wait_for(func(s):return s.scene.get("requiresAcknowledgement",false) and scene.is_visible_in_tree(),
        "Ordinary attack reaches an acknowledged close-up"): return false
    var card := scene.get_node("ActorCard") as Control
    var target := scene.get_node("TargetCard") as Control
    measure("baseline-close-up",[card,target])
    var token = state().scene.waitToken
    var baseline := card.get_global_rect()
    if not await resize_geometry(Vector2i(2560,1440),"wide-close-up",[card,target]): return false
    var wide := card.get_global_rect()
    if not expect(wide.position.is_equal_approx(baseline.position) and is_equal_approx(wide.position.y, 32.0),
        "Close-up card keeps its logical 1080p top inset at 2560x1440"): return false
    if not await resize_geometry(Vector2i(1920,1080),"restored-close-up",[card,target]): return false
    return expect(card.get_global_rect() == baseline and state().scene.waitToken == token,
        "Close-up returns to its earlier rect and retains delivery token")

func ordinary_battle_quit() -> bool:
    await click_ui(control_rect(menu_button))
    var quit_button := host.find_child("SystemQuit",true,false) as Control
    if not expect(quit_button != null,"System exposes ordinary Quit"): return false
    for step in 5:
        if quit_button.theme_type_variation == "EntrySelectedButton": break
        await act("down")
    if not expect(quit_button.theme_type_variation == "EntrySelectedButton", "Mapped navigation reveals Quit"): return false
    await act("confirm")
    var slots := host.find_child("SaveSlotView",true,false)
    if not expect(slots != null,"Ordinary Quit asks for confirmation"): return false
    await act("down")
    var choice: Dictionary = JSON.parse_string(slots.call("ReadSaveObservationJson"))
    if not expect(choice.get("state") == "confirm-quit" and choice.get("selected") == 1,
        "Actual Quit consequence selected"): return false
    samples.append({"label":"ordinary-quit","phase":choice.get("state")})
    var file := FileAccess.open(OS.get_environment("SF2_VIEWPORT_OUTPUT"),FileAccess.WRITE)
    file.store_string(JSON.stringify({"passed":true,"failures":[],"elapsedMs":Time.get_ticks_msec()-began,"samples":samples}, "  "))
    file.close()
    await act("confirm")
    return expect(false,"Ordinary Quit command should end the tree")

func run() -> void:
    root.size = Vector2i(1920,1080)
    host = load("res://Main.tscn").instantiate(); root.add_child(host); await frames(6)
    var relative := demo_case in ["relative-decision","relative-inspection"]
    if not relative:
        var result = host.call("StartPreVoyageLocalizationObservation",OS.get_environment("SF2_COMPACT_START"))
        if not expect(result == "started","Registered world and controlled start admitted: "+str(result)): return
    else:
        root.grab_focus()
        if not expect(host.find_child("BattleSessionView",true,false) != null,"Authored battle admitted"): return
    bind_events(); await frames(6)
    menu_button = host.find_child("SystemMenuEntry",true,false) as Button
    var ok: bool
    if demo_case == "relative-decision": ok = await relative_decision()
    elif demo_case == "relative-inspection": ok = await relative_inspection()
    else: ok = await field() if not state().has("stage") else await battle()
    if ok: ok = expect(geometry_errors.is_empty(),str(geometry_errors))
    if ok and relative: ok = await ordinary_battle_quit()
    finish(ok)
