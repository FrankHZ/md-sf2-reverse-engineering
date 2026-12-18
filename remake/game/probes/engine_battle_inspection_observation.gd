extends "res://probes/engine_world_viewport_observation.gd"

# Finite actual input/state/projection witness. No gameplay setters or screenshots.
const ReadingNav := preload("res://probes/settings_navigation.gd")
var battle_reading := OS.get_environment("SF2_BATTLE_READING_CASE")
var events: Dictionary = {}
var route := OS.get_environment("SF2_INSPECTION_ROUTE")
var private_case := OS.get_environment("SF2_INSPECTION_PRIVATE") == "1"
var hidden_case := OS.get_environment("SF2_INSPECTION_HIDDEN") == "1"

func state() -> Dictionary:
    var battle := host.find_child("BattleSessionView", true, false)
    view = battle if battle != null and battle.is_visible_in_tree() else host.find_child("ExplorationSessionView", true, false)
    return JSON.parse_string(view.call("ReadObservationJson"))

func sample(label: String) -> Dictionary:
    var s := state()
    var row := {"label":label}
    for key in ["sessionId", "revision", "observationSequence", "stage", "actor", "previewX", "previewY", "selection",
            "movement", "inspectionEntryPending", "inspectionRelease", "mainSeed", "thinkingSeed", "queueCursor",
            "turnOrder", "failure", "inspection", "mapWidth", "mapHeight", "appearance"]:
        row[key] = s.get(key)
    if s.has("inspection"): row.board = board()
    samples.append(row)
    return s

func board() -> Dictionary:
    return JSON.parse_string(view.get_node("MapViewport").call("ReadTerrainJson"))

# Measure only labels mounted by the visible page being exercised.
func reading_bounds(value: Dictionary) -> Rect2:
    return Rect2(float(value.x),float(value.y),float(value.width),float(value.height))

func reading_window(expected: Vector2i) -> bool:
    if battle_reading.is_empty(): return true
    var id := root.get_window_id()
    var client := DisplayServer.window_get_size(id)
    var screen := DisplayServer.window_get_current_screen(id)
    var handle := DisplayServer.window_get_native_handle(DisplayServer.WINDOW_HANDLE, id)
    samples.append({"label":"native-window","pid":OS.get_process_id(),"hwnd":str(handle),
        "client":[client.x,client.y],"requested":[expected.x,expected.y],
        "viewport":str(root.get_visible_rect()),"usable":str(DisplayServer.screen_get_usable_rect(screen)),
        "dpi":DisplayServer.screen_get_dpi(screen),"scale":DisplayServer.screen_get_scale(screen)})
    return check(handle != 0 and client == expected and root.get_visible_rect().has_area(),
        "Actual native client %s, expected %s" % [client,expected])

func reading_label(scope: Node, name_: String, expected: int,
        region := Rect2(), clip := false) -> bool:
    if not check(scope != null and is_instance_valid(scope), "Active owner for " + name_): return false
    var label := scope.find_child(name_, true, false) as Control
    if not check(label != null and label.is_visible_in_tree(), "Mounted label under %s: %s" % [scope.name,name_]): return false
    var bounds := label.get_global_rect()
    var glyphs := Rect2()
    var complete := true
    var font := label.get_theme_font("font")
    var size := label.get_theme_font_size("font_size")
    var copy := str(label.get("text"))
    if label is Label:
        var text_label := label as Label
        for i in copy.length():
            if copy[i].strip_edges().is_empty(): continue
            var c: Rect2 = label.get_global_transform() * text_label.get_character_bounds(i)
            complete = complete and c.has_area() and font.has_char(copy.unicode_at(i))
            if c.has_area(): glyphs = glyphs.merge(c) if glyphs.has_area() else c
    elif label is Button:
        var text_size := font.get_string_size(copy, HORIZONTAL_ALIGNMENT_LEFT, -1, size)
        glyphs = Rect2(bounds.get_center() - text_size / 2, text_size)
    var container := region if region.has_area() else root.get_visible_rect()
    samples.append({"label":"battle-reading","path":str(label.get_path()),"font":size,"expected":expected,
        "client":str(DisplayServer.window_get_size(root.get_window_id())),"viewport":str(root.get_visible_rect()),
        "rect":str(bounds),"region":str(container),"glyphs":str(glyphs),"completeGlyphs":complete,"text":copy})
    return check(size == expected and glyphs.has_area() and complete and bounds.grow(1).encloses(glyphs)
        and (clip or container.grow(1).encloses(glyphs)),
        "Readable %s under %s at %s, bounds %s glyphs %s" % [name_,scope.name,size,bounds,glyphs])

func reading_card(card: Control) -> bool:
    var box := card.get_global_rect()
    if not reading_label(card,"CharacterName",ReadingNav.BODY_SIZE,box): return false
    var role := card.find_child("ClassLevel",true,false) as Label
    if role.is_visible_in_tree() and not reading_label(card,"ClassLevel",ReadingNav.BODY_SIZE,box): return false
    for gauge_name in ["HP","MP"]:
        var gauge := card.find_child(gauge_name,true,false)
        for name_ in ["Label","Value"]:
            if not reading_label(gauge,name_,ReadingNav.BODY_SIZE,box): return false
    return true

func action_bar_obs() -> Dictionary:
    return JSON.parse_string(host.call("ReadSettingsHostObservationJson")).actionBar

func inspection_reading(label: String) -> bool:
    if battle_reading.is_empty(): return true
    var current: Dictionary = state().inspection
    var inspection := view.get_node_or_null("BattleUi/Content/Inspection")
    if not check(inspection != null and inspection.is_visible_in_tree(), "Active battle canvas owns Inspection"): return false
    if not check(inspection.get_node_or_null("InspectionFooter") == null, "Inspection retired internal InspectionFooter"): return false
    var bar_obs := action_bar_obs()
    if not check(bar_obs.visible and int(bar_obs.hintFontSize) == ReadingNav.HINT_SIZE and bar_obs.secondaryVisible,
            "ActionHintBar projects inspection cues and Return/Back at hint size"): return false
    match label:
        "cursor":
            var hover := inspection.get_node("HoverCard") as Control
            var terrain := inspection.get_node("TerrainPanel") as Control
            return reading_card(hover) and reading_label(terrain,"TerrainReading",ReadingNav.BODY_SIZE,terrain.get_global_rect())
        "full":
            var full := inspection.get_node("Details") as Control
            for field in ["MemberName", "Class", "MagicTitle", "ItemsTitle", "ATTACK", "ATTACKValue"]:
                if not reading_label(full,field,ReadingNav.BODY_SIZE,full.get_global_rect()): return false
        "options":
            var options := inspection.get_node("Options/Commands")
            for i in range(4):
                var row := options.get_node("Command" + str(i)) as Control
                if not reading_label(row,"Caption",ReadingNav.BODY_SIZE,row.get_global_rect()): return false
        "map":
            var overview := inspection.get_node("Overview") as Control
            var map_box := overview.get_global_rect()
            for field in ["Legend", "TerrainTitle", "KnownUnits"]:
                if not reading_label(overview,field,ReadingNav.BODY_SIZE,map_box): return false
            var terrain := overview.find_child("TerrainLegend",true,false)
            for entry in terrain.get_children():
                if entry is HBoxContainer and entry.is_visible_in_tree():
                    if not reading_label(entry,"Class",ReadingNav.BODY_SIZE,map_box): return false
            var scroll := overview.find_child("KnownScroll",true,false) as Control
            if not reading_label(scroll,"Unit" + str(int(current.overview.selected)),ReadingNav.BODY_SIZE,scroll.get_global_rect()): return false
    return true

func send_action(action: String, pressed: bool) -> void:
    var e: InputEvent = events[action].duplicate()
    if e is InputEventJoypadMotion or e is InputEventJoypadButton: e.device = 0
    if e is InputEventJoypadMotion: e.axis_value = events[action].axis_value if pressed else 0.0
    else: e.pressed = pressed
    Input.parse_input_event(e)
    await frames(2)

func act(action: String) -> void:
    await send_action(action, true)
    await send_action(action, false)

func bind_events() -> void:
    var menu := InputMap.action_get_events("sf2_menu")
    for action in ["up", "right", "down", "left", "attack", "confirm", "cancel", "menu", "target"]:
        var mapped := InputMap.action_get_events("sf2_" + action)
        if not battle_reading.is_empty() and action == "cancel":
            # Gameplay Cancel has an installed alternative to the global Menu shortcut.
            mapped = mapped.filter(func(binding): return not menu.any(func(shared): return binding.is_match(shared, true)))
        for e in mapped:
            if route == "pad" and e is InputEventJoypadButton or route == "axis" and e is InputEventJoypadMotion:
                events[action] = e
                break
        if not events.has(action):
            events[action] = mapped.filter(func(e): return e is InputEventKey)[0]
    if not battle_reading.is_empty():
        samples.append({"label":"installed-input","route":route,
            "cancel":events["cancel"].as_text(),"menu":events["menu"].as_text(),
            "confirm":events["confirm"].as_text()})

func settled() -> bool:
    return await wait_for(func(s): return s.get("movement") == null and s.get("stage") == "Movement", "Movement delivery")

func inspect_page(page: String) -> bool:
    await frames(2)
    var i: Dictionary = state().inspection
    return check(i.active and i.page == page, "Inspection page: " + page + " actual=" + str(i))

func signature(s: Dictionary) -> Array:
    return [s.sessionId, s.revision, s.observationSequence, s.mainSeed, s.thinkingSeed, s.queueCursor,
        s.turnOrder, s.selection, s.storyFlags, s.gold, s.statuses, s.inventories, s.itemCustody, s.deathCredit,
        s.actors.map(func(a): return [a.id,a.x,a.y,a.hp,a.mp,a.exp,a.kills,a.defeats,a.status,a.attack,a.defense,a.items,a.spells])]

func cursor_to(x: int, y: int) -> bool:
    var safety := 0
    while state().inspection.cursor.X != x or state().inspection.cursor.Y != y:
        if ended: return false
        var p: Dictionary = state().inspection.cursor
        await act("right" if p.X < x else "left" if p.X > x else "down" if p.Y < y else "up")
        safety += 1
        if safety > 110: return fail("Cursor did not reach admitted cell")
    return true

func enter_battle() -> bool:
    var deadline := Time.get_ticks_msec() + 25000
    var nudged := false
    while Time.get_ticks_msec() < deadline:
        var s := state()
        if s.get("failure") != null: return fail("Entry failure: " + str(s.failure))
        if s.get("stage") == "Movement" and s.get("movement") == null: return true
        if s.get("canWaitAtInput",false) and not nudged:
            nudged = true
            await act("down")
        elif s.get("canWaitForText",false) or s.get("scene",{}).get("requiresAcknowledgement",false) or "Reveal / Continue" in str(s.get("help","")):
            await act("confirm")
        else: await process_frame
    return fail("Controlled approach did not reach ordinary player boundary")

func purity(baseline: Array, label: String) -> bool:
    return check(signature(state()) == baseline, "Post-undo purity: " + label)

func real_returns() -> bool:
    var origin := sample("initial-player-boundary")
    # Action Cancel remains Movement. It must take a later B to enter inspection.
    await act("confirm")
    if not check(state().stage == "ActionChoice", "Ordinary action menu opened"): return false
    await act("cancel")
    if not await settled(): return false
    if not check(not state().inspection.active, "Action-menu Cancel returns only to Movement"): return false
    # No-move entry is read-only, not a fabricated Cancel/revision.
    var before := signature(state())
    await send_action("cancel", true)
    if not await inspect_page("Cursor"): return false
    await frames(10)
    if not purity(before, "held no-move B enters once"): return false
    await send_action("cancel", false)
    await act("confirm")
    if not check(not state().inspection.active and state().stage == "Movement", "Current actor C resumes Movement directly"): return false
    if not purity(before,"current actor C"): return false
    await act("cancel")
    await act("attack")
    if not await inspect_page("Full"): return false
    if not check(state().inspection.full != null, "Actual reused scalar detail widgets mounted"): return false
    await send_action("confirm", true)
    if not check(not state().inspection.active and state().stage == "Movement", "Current actor A sheet closes to Movement"): return false
    await frames(10)
    if not purity(before, "held sheet close cannot confirm gameplay"): return false
    await send_action("confirm", false)
    # Real provisional Movement B must undo/deliver before entry.
    var range: Array = board().movementRange.destinations
    var direction := ""
    for row in [["right",1,0],["down",0,1],["left",-1,0],["up",0,-1]]:
        if range.any(func(p): return p.X == origin.previewX + row[1] and p.Y == origin.previewY + row[2]):
            direction = row[0]
            break
    if not check(not direction.is_empty(), "Existing content supplies a legal neighbor"): return false
    await act(direction)
    if not await settled(): return false
    if not check(state().previewX != origin.previewX or state().previewY != origin.previewY, "Actual provisional move reached another tile"): return false
    await send_action("cancel", true)
    var undo := sample("actual-undo-pending")
    if not check(undo.movement != null and undo.inspectionEntryPending and not undo.inspection.active,
            "Movement B awaits actual return delivery before inspection"): return false
    # Controls during actual delivery cannot open inspection or submit gameplay.
    await send_action("attack", true)
    await send_action("attack", false)
    if not await wait_for(func(s): return s.inspection.active, "post-undo inspection"): return false
    var base := sample("post-undo-baseline")
    if not check(base.previewX == origin.previewX and base.previewY == origin.previewY and base.movement == null
            and base.inspection.cursor.X == origin.previewX and base.inspection.cursor.Y == origin.previewY,
            "Real undo restored origin then inspection cursor starts there"): return false
    await frames(8)
    if not purity(signature(base), "held entry remains read-only"): return false
    await send_action("cancel", false)
    var baseline := signature(state())
    var units: Array = state().inspection.units
    for ally in [true,false]:
        var candidates := units.filter(func(u): return u.Ally == ally and u.Actor.Value != base.actor)
        if candidates.is_empty(): continue
        var u: Dictionary = candidates[0]
        if not await cursor_to(u.Position.X,u.Position.Y): return false
        await act("attack")
        if not await inspect_page("Full"): return false
        var full: Dictionary = state().inspection
        if not check(full.unit.Actor.Value == u.Actor.Value and full.unit.Ally == ally,
                "Live full details bind selected disclosed unit"): return false
        # Wheel over an offered full-sheet list remains local reading input.
        var items_rect: Dictionary = full.full.items.rect
        var wheel := InputEventMouseButton.new()
        wheel.position=Vector2(items_rect.x+10,items_rect.y+10); wheel.button_index=MOUSE_BUTTON_WHEEL_DOWN; wheel.pressed=true
        Input.parse_input_event(wheel); await frames(2)
        if not purity(baseline,"full-sheet wheel reading"): return false
        await act("cancel")
        if not await inspect_page("Cursor"): return false
        await act("confirm")
        if not await inspect_page("Short"): return false
        if not check(state().inspection.shortStatus.visible and state().inspection.land.Actor.Value == u.Actor.Value,
                "Actual short card and actor-qualified land effect"): return false
        await act("confirm")
        if not await inspect_page("Cursor"): return false
    if not purity(baseline,"other-unit detail caller returns"): return false
    # Opposing legal edges, off-camera disclosed unit and on-demand Map.
    for corner in [[0,0],[base.mapWidth-1,base.mapHeight-1]]:
        if not await cursor_to(corner[0],corner[1]): return false
        if not await wait_for(func(_s): return board().settled,"inspection camera settle"): return false
        sample("camera-edge-"+str(corner))
        var b := board()
        if base.mapWidth*96 <= 1920 and not check(is_equal_approx(b.board.x,(1920-base.mapWidth*96)/2.0),"Small board stays centered horizontally"): return false
        if base.mapHeight*96 <= 1080 and not check(is_equal_approx(b.board.y,(1080-base.mapHeight*96)/2.0),"Small board stays centered vertically"): return false
        if not check(b.cellSize == 96 and b.scale == 1 and b.clip and b.cursorRole == "Inspection" and b.cellCursor.visible,
                "Cursor uses retained clipped 96px board at edge"): return false
        if not check(b.visibleLocal.x >= 0 and b.visibleLocal.y >= 0
                and b.visibleLocal.x+b.visibleLocal.width <= base.mapWidth*96+0.01
                and b.visibleLocal.y+b.visibleLocal.height <= base.mapHeight*96+0.01,"Camera clipped to admitted area"): return false
    var off := units.filter(func(u): return u.Actor.Value != base.actor and (abs(u.Position.X-base.previewX)>10 or abs(u.Position.Y-base.previewY)>6))
    if private_case and not check(not off.is_empty(),"Existing private battle supplies disclosed off-camera unit"): return false
    if not off.is_empty():
        if not await cursor_to(off[0].Position.X,off[0].Position.Y): return false
        await act("confirm")
        if not await inspect_page("Short"): return false
        sample("off-camera-live-short")
        await act("cancel")
    var empty := Vector2i(0,0)
    while units.any(func(u): return u.Position.X == empty.x and u.Position.Y == empty.y): empty.x += 1
    if not await cursor_to(empty.x,empty.y): return false
    if not await wait_for(func(_s): return board().settled,"camera before Map"): return false
    await act("confirm")
    if not await inspect_page("Options"): return false
    var camera_before := [board().cameraX,board().cameraY]
    await act("left"); await act("confirm")
    if not await inspect_page("Map"): return false
    var map := sample("on-demand-map")
    if not check(map.inspection.overview.units == units and not map.inspection.overview.pointerActions
            and map.inspection.overview.camera.width>0,"Map consumes only disclosed area/units and camera rectangle"): return false
    await send_action("down",true)
    await create_timer(0.3).timeout
    await send_action("down",false)
    if not check(state().inspection.overview.selected != 0 and camera_before == [board().cameraX,board().cameraY],
            "Known-unit list navigates without moving camera or actors"): return false
    await act("cancel")
    if not await inspect_page("Options"): return false
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    if not purity(baseline,"Map/options/cursor"): return false
    # Reuse same directional hold and lifecycle owners.
    await cursor_to(0,0)
    await send_action("right",true)
    await create_timer(0.3).timeout
    if not check(state().inspection.cursor.X > 1,"Existing repeat owner repeats inspection cursor"): return false
    root.focus_exited.emit()
    var held: Dictionary = state().inspection.cursor
    await create_timer(0.2).timeout
    root.focus_entered.emit()
    await create_timer(0.2).timeout
    if not check(state().inspection.cursor == held,"Focus handlers clear repeat across return"): return false
    await send_action("right",false)
    await tap_pause(baseline)
    if ended: return false
    await send_action("right",true)
    await frames(2)
    await send_action("cancel",true)
    if not check(not state().inspection.active,"B closes cursor"): return false
    await create_timer(0.25).timeout
    if not purity(baseline,"held direction plus B exit cannot move actor"): return false
    await send_action("cancel",false)
    await send_action("right",false)
    if not purity(baseline,"all browse/close returns"): return false
    sample("same-origin-Movement-return")
    return true

func tap_pause(baseline: Array) -> void:
    sample("before-host-menu")
    await act("menu")
    sample("host-menu-paused")
    var paused: Dictionary = JSON.parse_string(host.call("ReadWindowSupportObservationJson"))
    if not check(paused.battlePaused == "Disabled","Host Menu pauses actual battle consumer"): return
    await create_timer(0.2).timeout
    await act("cancel")
    sample("after-host-menu-close")
    if not check(state().inspection.active,"Host modal close returns to existing inspection"): return
    purity(baseline,"host pause and return")

func hidden_appearance() -> bool:
    await act("cancel")
    var initial := sample("hidden-initial-disclosure")
    if not check(not initial.inspection.units.any(func(u): return u.Actor.Value in ["hidden","returner"]),
            "Unplaced hidden/reserve units absent from public cursor/Map roster"): return false
    await act("cancel")
    await act("up")
    if not await settled(): return false
    await act("confirm")
    # Use the ordinary Stay shortcut to reach the real appearance continuation.
    var stay_event: InputEvent = InputMap.action_get_events("sf2_stay").filter(func(e): return e is InputEventKey)[0].duplicate()
    stay_event.pressed=true
    Input.parse_input_event(stay_event)
    await frames(2)
    stay_event=stay_event.duplicate(); stay_event.pressed=false; Input.parse_input_event(stay_event)
    await frames(2)
    if not await wait_for(func(s): return s.appearance.active,"real pending appearance"): return false
    sample("pending-appearance")
    await act("cancel")
    if not check(not state().inspection.active,"Movement B unavailable during appearance delivery"): return false
    if not await wait_for(func(s): return s.stage=="Movement" and not s.appearance.active,"appearance delivery complete"): return false
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    var appeared := sample("delivered-appearance-disclosure")
    if not check(appeared.inspection.units.any(func(u): return u.Actor.Value=="hidden")
            and appeared.inspection.units.any(func(u): return u.Actor.Value=="returner"),"Only delivered appearances join live disclosed roster"): return false
    await act("cancel")
    return true

func terrain_projection() -> bool:
    var s := state()
    var o: Dictionary = s.inspection.overview
    if not check(o.terrainCellCount == s.mapWidth*s.mapHeight and s.inspection.terrain.size()==o.terrainCellCount,
            "Map draws exactly admitted Width×Height terrain cells"): return false
    if not check(o.lastTerrainCell.x==s.mapWidth-1 and o.lastTerrainCell.y==s.mapHeight-1,
            "Map terrain excludes packed source/storage cells"): return false
    if not check(o.terrainClasses.size()>=2,"Existing admitted board has multiple schematic terrain classes"): return false
    var colors: Array = []
    for terrain in o.terrainClasses:
        if not check(terrain.cells==s.inspection.terrain.filter(func(t): return t==terrain.value).size(),
                "Actual drawn class count matches admitted semantic terrain: "+terrain.surface): return false
        if not check(not colors.has(terrain.color),"Terrain classes use distinct schematic colors"): return false
        colors.append(terrain.color)
    return true

func ui_projection() -> bool:
    var initial := signature(state())
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    if not check("详情" in action_bar_obs().summary and "Movement" not in action_bar_obs().summary,"Chinese cursor copy is player-facing in ActionHintBar"): return false
    await act("attack")
    if not await inspect_page("Full"): return false
    var full: Dictionary = state().inspection.full
    if not check(full.stats.any(func(s): return s.label=="等级") and "无异常状态" in full.classText,
            "Shared full-detail labels/status use Chinese locale"): return false
    var up := OS.get_keycode_string(events.up.keycode)
    var down := OS.get_keycode_string(events.down.keycode)
    var full_bar: String = str(action_bar_obs().summary)
    if not check(up in full_bar and down in full_bar and "Up/Down" not in full_bar,
            "Detail scrolling hints in ActionHintBar use installed remapped directions"): return false
    sample("zh-remapped-full-details")
    await act("cancel")
    await act("cancel")
    var others: Array = state().inspection.units.filter(func(u): return u.Actor.Value != state().actor)
    var other: Dictionary = others[0]
    if not await cursor_to(other.Position.X,other.Position.Y): return false
    await act("confirm")
    if not await inspect_page("Short"): return false
    var short: Dictionary = state().inspection
    var terrain_text: String = str(short.terrainPanel.text) if short.terrainPanel != null else ""
    if not check("地形效果" in terrain_text and str(int(short.land.Percent))+"%" in terrain_text
            and "Regular" not in terrain_text and "Centaur" not in terrain_text and "Movement" not in terrain_text,
            "Localized land effect names inspected actor and location without raw mover enums"): return false
    if not check("无异常状态" in short.shortStatus.role,"Shared short card status uses Chinese locale"): return false
    sample("zh-remapped-short-status")
    await act("cancel")
    var units: Array = state().inspection.units
    var empty := Vector2i(0,0)
    while units.any(func(u): return u.Position.X==empty.x and u.Position.Y==empty.y): empty.x+=1
    if not await cursor_to(empty.x,empty.y): return false
    if not await wait_for(func(_s): return board().settled,"UI Map camera baseline"): return false
    await act("confirm")
    if not check("选择" in action_bar_obs().summary and "确认" in action_bar_obs().summary,"Options ActionHintBar localized"): return false
    await act("left"); await act("confirm")
    if not await inspect_page("Map"): return false
    if not await terrain_projection(): return false
    var map: Dictionary = state().inspection
    if not check("地图" in map.overview.legend and "已知单位" in map.overview.knownText and "地形" in map.overview.terrainTitle,
            "Map legend, terrain and known-unit labels localized"): return false
    var map_bar: String = str(action_bar_obs().summary)
    if not check(up in map_bar and down in map_bar,"Map list ActionHintBar hints use mapped directions"): return false
    var camera := [board().cameraX,board().cameraY]
    await act("down")
    if not check(camera==[board().cameraX,board().cameraY],"Localized terrain Map reads camera without moving it"): return false
    sample("zh-remapped-terrain-map")
    var settings: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson"))
    for key in settings.localization.rows:
        if str(key).begins_with("battle.inspect."):
            var row: Dictionary = settings.localization.rows[key]
            if not check(row.EffectiveLocale=="zh-CN" and row.Reason==null,"Inspection locale row admitted: "+key): return false
    await act("cancel"); await act("cancel"); await act("cancel")
    if not purity(initial,"localized details/terrain Map closes"): return false
    # Same owned process, existing region-only controlled input; no new route replay.
    root.remove_child(host); host.queue_free(); await frames(2)
    host=load("res://Main.tscn").instantiate(); root.add_child(host); await frames(4)
    if not check(host.call("StartPreVoyageLocalizationObservation",OS.get_environment("SF2_INSPECTION_REGION_START"))=="started","Region UI admission"): return false
    if not await enter_battle(): return false
    var region_baseline := signature(state())
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    var region: Dictionary = board().region
    if not check(region.Origin.X==16 and region.Origin.Y==19,"Terrain Map uses existing nonzero source region"): return false
    units=state().inspection.units
    empty=Vector2i(state().mapWidth-1,state().mapHeight-1)
    while units.any(func(u): return u.Position.X==empty.x and u.Position.Y==empty.y): empty.x-=1
    if not await cursor_to(empty.x,empty.y): return false
    if not await wait_for(func(_s): return board().settled,"nonzero-region UI camera"): return false
    await act("confirm"); await act("confirm")
    if not await inspect_page("Map"): return false
    if not await terrain_projection(): return false
    sample("zh-nonzero-region-terrain-map")
    await act("cancel"); await act("cancel"); await act("cancel")
    return purity(region_baseline,"nonzero-region terrain Map closes")

func menu_save_sample(label: String) -> Dictionary:
    var s:=sample(label)
    var button: Button=host.find_child("SystemSave",true,false)
    var load_button: Button=host.find_child("SystemLoad",true,false)
    var reason: Label=host.find_child("SystemMenuNotice",true,false)
    var persistence: Dictionary=JSON.parse_string(host.call("ReadPersistenceObservationJson"))
    var row: Dictionary=samples[-1]
    row.saveEntry={"enabled":not button.disabled,"loadEnabled":load_button != null and not load_button.disabled,"reason":reason.text if reason != null else "","strictAvailability":persistence.availability}
    return row.saveEntry

func fresh_save_entry() -> bool:
    var baseline:=signature(state())
    var before: Dictionary=JSON.parse_string(host.call("ReadPersistenceObservationJson"))
    if not check(before.availability.Error=="save-battle-music-unknown","Fresh battle has no earlier music observation"): return false
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    await act("menu")
    var inspected:=menu_save_sample("fresh-inspection-Save-entry")
    await act("cancel")
    if not check(state().inspection.active,"Pure Menu close preserves inspection"):return false
    if not purity(baseline,"fresh inspection Menu open/close"):return false
    await act("cancel")
    await act("menu")
    var ordinary:=menu_save_sample("fresh-ordinary-Movement-Save-entry")
    if not check(ordinary.enabled,"Existing ordinary Movement Menu enables Save"):return false
    await act("cancel")
    if OS.get_environment("SF2_INSPECTION_SAVE_ENTRY")=="reproduce":
        return check(inspected.enabled,"Fresh inspection Menu must also offer existing host Save")
    if not check(inspected.enabled and inspected.loadEnabled and not ("Save / Load" in inspected.reason) and not ("保存／读档" in inspected.reason),
            "Fresh inspection Save offer is enabled with truthful eligibility"):return false
    # A second fresh ordinary entry verifies actual capture, not history bound by the comparison menu.
    root.remove_child(host);host.queue_free();await frames(2)
    host=load("res://Main.tscn").instantiate();root.add_child(host);await frames(4)
    if not check(host.call("StartPreVoyageLocalizationObservation",OS.get_environment("SF2_INSPECTION_START"))=="started","Fresh save verification admission"):return false
    if not await enter_battle():return false
    var fresh:=signature(state())
    await act("cancel");await act("menu")
    var offered:=menu_save_sample("fresh-inspection-before-explicit-Save")
    if not check(offered.enabled and offered.strictAvailability.Error=="save-battle-music-unknown",
            "Pure menu offer assesses live music while strict capture remains unavailable until Save"):return false
    if not purity(fresh,"Save eligibility query does not publish history"):return false
    await act("down");await act("confirm")
    if not await wait_for(func(_s):return JSON.parse_string(host.call("ReadPersistenceObservationJson")).panel=="save-slots","inspection Save slot chooser"):return false
    var captured: Dictionary=JSON.parse_string(host.call("ReadPersistenceObservationJson"))
    samples.append({"label":"actual-strict-save-capture","persistence":captured})
    if not check(captured.availability.Allowed and captured.progress!=null and captured.progress.Story.Music!=null,
            "Explicit Save publishes actual music and passes strict capture before writing"):return false
    if not check(state().revision==fresh[1]+1 and state().observationSequence==fresh[2]+1,
            "Only explicit music observation publishes the expected single revision"):return false
    await act("confirm")
    if not check(JSON.parse_string(host.call("ReadPersistenceObservationJson")).panel=="confirm-save","Actual slot confirmation"):return false
    await act("down");await act("confirm")
    if not await wait_for(func(_s):return JSON.parse_string(host.call("ReadPersistenceObservationJson")).panel=="saved","disposable Save and return publication"):return false
    var slots:Node=host.find_child("SaveSlotView",true,false)
    samples.append({"label":"disposable-save-published","panel":JSON.parse_string(slots.call("ReadSaveObservationJson"))})
    await send_action("confirm",true)
    await frames(10)
    if not check(state().stage=="Movement" and not state().inspection.active,
            "Save-and-return retires changed-revision inspection without confirming gameplay"):return false
    await send_action("confirm",false)
    if not check(state().sessionId==fresh[0] and signature(state()).slice(3)==fresh.slice(3),
            "Actual Save preserves actor/origin/path, seeds, queue, resources and story"):return false
    sample("inspection-save-returned-Movement")
    return true

# Short authored corridor with one ground ally, a hovering enemy and both factions' occupied cells.
func range_checkpoint(label: String, baseline: Array, role: String, actor := "", origin_x := 0,
        reachable_x: Array = [], stop_x: Array = []) -> bool:
    var s := sample(label)
    var b: Dictionary = samples[-1].board
    var movement: Dictionary = b.movementRange
    if not check(signature(s) == baseline and s.failure == null and s.scene.error == null,
            label + ": authoritative state, seeds and runtime health"): return false
    if not check(b.cursorRole == role and not b.actionRange.visible, label + ": one board field owner"): return false
    if actor.is_empty():
        return check(not movement.visible and movement.actor == null and movement.reachableCells == null
            and movement.destinations == null, label + ": movement field cleared")
    var settings: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson"))
    if not check(movement.steady == settings.applied.ReducedFlash, label + ": range follows Reduced Flash"): return false
    var reachable := reachable_x.map(func(x): return {"X":float(x),"Y":3.0})
    var stops := stop_x.map(func(x): return {"X":float(x),"Y":3.0})
    var tint := "ff625e" if actor == "raider" else "78e9f3"
    return check(movement.visible and movement.actor == actor and movement.origin == {"X":float(origin_x),"Y":3.0}
        and movement.reachableCells == reachable and movement.drawnReachableCells == reachable
        and movement.destinations == stops and movement.drawnDestinations == stops
        and movement.tint == tint and movement.drawnTint == tint,
        label + ": actual draw uses the origin, traversable cells, legal stops and faction tint")

func footer_mouse(bounds: Dictionary, button: MouseButton, pressed: bool) -> void:
    var event := InputEventMouseButton.new()
    event.position = root.get_stretch_transform() * Vector2(bounds.x+bounds.width/2,bounds.y+bounds.height/2)
    event.button_index = button
    event.pressed = pressed
    Input.parse_input_event(event)
    await frames(3)

func open_reading_system_menu() -> bool:
    var entry := host.find_child("SystemMenuEntry", true, false) as Button
    if not check(entry != null and entry.is_visible_in_tree() and not entry.disabled,
            "Visible host Menu entry can cover the retained page"): return false
    var box := entry.get_global_rect()
    var hit := {"x":box.position.x,"y":box.position.y,"width":box.size.x,"height":box.size.y}
    await footer_mouse(hit,MOUSE_BUTTON_LEFT,true)
    await footer_mouse(hit,MOUSE_BUTTON_LEFT,false)
    var system := host.get_node_or_null("HostUi/Content/SystemMenuView") as Control
    var window: Dictionary = JSON.parse_string(host.call("ReadWindowSupportObservationJson"))
    return check(system != null and system.is_visible_in_tree() and window.battlePaused == "Disabled",
        "Native Menu button covers the retained battle page")

func visible_return(page: String, parent: String, resize := false) -> bool:
    var inspection: Dictionary = state().inspection
    var bar := action_bar_obs()
    var frame := Rect2(bar.rect.x,bar.rect.y,bar.rect.width,bar.rect.height)
    var button := Rect2(bar.secondaryRect.x,bar.secondaryRect.y,bar.secondaryRect.width,bar.secondaryRect.height)
    if not check(inspection.page == page and inspection.footer == null and bar.visible and root.get_visible_rect().encloses(frame) and
        bar.secondaryVisible and frame.grow(1).encloses(button) and button.has_area(),
        page+": ActionHintBar mounts the return affordance"): return false
    await footer_mouse(bar.capsuleRect,MOUSE_BUTTON_LEFT,true)
    await footer_mouse(bar.capsuleRect,MOUSE_BUTTON_LEFT,false)
    if not await inspect_page(page): return false
    if resize:
        await footer_mouse(bar.secondaryRect,MOUSE_BUTTON_LEFT,true)
        root.size = Vector2i(2560,1440)
        await frames(8)
        bar = action_bar_obs()
        await footer_mouse(bar.secondaryRect,MOUSE_BUTTON_LEFT,false)
        if not await inspect_page(page): return false
        root.size = Vector2i(1600,900)
        await frames(8)
        bar = action_bar_obs()
    await footer_mouse(bar.secondaryRect,MOUSE_BUTTON_LEFT,true)
    await footer_mouse(bar.secondaryRect,MOUSE_BUTTON_LEFT,false)
    if parent == "Movement":
        return check(not state().inspection.active and state().stage == "Movement", "Visible ActionHintBar Back restores Movement")
    return await inspect_page(parent)

func inspected_movement_range() -> bool:
    var baseline := signature(state())
    if not range_checkpoint("ordinary-movement", baseline, "Movement", "swordsman", 2, [1,2,3,4], [1,2,4]): return false
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    if not inspection_reading("cursor"): return false
    await act("right")
    if not range_checkpoint("ground-ally", baseline, "Inspection", "lookout", 3, [1,2,3,4], [1,3,4]): return false
    if not await cursor_to(7,3): return false
    if not range_checkpoint("hovering-enemy", baseline, "Inspection", "raider", 7, [4,5,6,7], [4,5,7]): return false
    await act("confirm")
    if not await inspect_page("Full") or not range_checkpoint("details", baseline, "None"): return false
    if not inspection_reading("full"): return false
    if not await visible_return("Full","Cursor",true): return false
    if not range_checkpoint("details-back", baseline, "Inspection", "raider", 7, [4,5,6,7], [4,5,7]): return false
    if battle_reading.is_empty():
        await act("menu")
        var covered: Dictionary = JSON.parse_string(host.call("ReadWindowSupportObservationJson"))
        if not check(covered.battlePaused == "Disabled", "Host Menu owns covered battle"): return false
    elif not await open_reading_system_menu(): return false
    if not range_checkpoint("host-cover", baseline, "None"): return false
    await act("cancel")
    if not await inspect_page("Cursor"): return false
    if not range_checkpoint("cover-back", baseline, "Inspection", "raider", 7, [4,5,6,7], [4,5,7]): return false
    var land_label := "地形效果" if TranslationServer.get_locale().begins_with("zh") else "Land effect"
    if not check(state().inspection.terrainPanel.text.begins_with(land_label), "Occupied cell land effect label"): return false
    if not await cursor_to(5,3): return false
    if not range_checkpoint("empty-cell", baseline, "Inspection"): return false
    var empty: Dictionary = state().inspection
    var empty_bar: Dictionary = action_bar_obs()
    if not check(not empty.hover.visible and empty.footer == null and empty.terrainPanel.visible and empty.terrainPanel.text.begins_with(land_label) and "(5, 3)" in empty.terrainPanel.text and
        not Rect2(empty_bar.rect.x,empty_bar.rect.y,empty_bar.rect.width,empty_bar.rect.height).intersects(
        Rect2(empty.terrainPanel.rect.x,empty.terrainPanel.rect.y,empty.terrainPanel.rect.width,empty.terrainPanel.rect.height)), "Empty ground identity appears once, separate from controls"): return false
    await act("confirm")
    if not await inspect_page("Options") or not range_checkpoint("options", baseline, "None"): return false
    if not inspection_reading("options"): return false
    await act("confirm")
    if not await inspect_page("Members") or not range_checkpoint("members", baseline, "None"): return false
    var members: Dictionary = state().inspection.roster
    if not check(members.card.visible and not members.prepareVisible, "Member details share the roster page"): return false
    await footer_mouse(members.closeRect,MOUSE_BUTTON_LEFT,true)
    await footer_mouse(members.closeRect,MOUSE_BUTTON_LEFT,false)
    if not await inspect_page("Options"): return false
    await act("down"); await act("confirm")
    if not await inspect_page("Map") or not range_checkpoint("map", baseline, "None"): return false
    if not inspection_reading("map"): return false
    if not battle_reading.is_empty():
        var map_before: Dictionary = state().inspection.overview
        await act("down")
        if not check(int(state().inspection.overview.selected) != int(map_before.selected)
            and state().inspection.overview.map == map_before.map, "Known-unit focus preserves schematic bounds"): return false
        if not inspection_reading("map"): return false
    if not await visible_return("Map","Options"): return false
    if not await visible_return("Options","Cursor"): return false
    if not await inspect_page("Cursor") or not range_checkpoint("options-back", baseline, "Inspection"): return false
    if not check(state().inspection.cursor == {"X":5.0,"Y":3.0}, "Back retains the empty cell"): return false
    await act("right"); await act("right")
    if not range_checkpoint("enemy-before-exit", baseline, "Inspection", "raider", 7, [4,5,6,7], [4,5,7]): return false
    if not await visible_return("Cursor","Movement"): return false
    return range_checkpoint("exit-to-ordinary-movement", baseline, "Movement", "swordsman", 2, [1,2,3,4], [1,2,4])

func run() -> void:
    root.size=Vector2i(1920,1080)
    host=load("res://Main.tscn").instantiate(); root.add_child(host); root.grab_focus()
    await frames(4)
    bind_events()
    if private_case:
        var admitted=host.call("StartPreVoyageLocalizationObservation",OS.get_environment("SF2_INSPECTION_START"))
        if not check(admitted=="started","Registered connected controlled admission: "+str(admitted)): return
        await frames(2)
    if not await enter_battle(): return
    if case_name == "inspected-movement-range":
        if not reading_window(Vector2i(1920,1080)): return
        if not await inspected_movement_range(): return
        root.remove_child(host); host.queue_free(); await frames(2)
        finish(true)
        return
    if not OS.get_environment("SF2_INSPECTION_SAVE_ENTRY").is_empty():
        if not await fresh_save_entry():return
        root.remove_child(host);host.queue_free();await frames(2)
        finish(true)
        return
    if OS.get_environment("SF2_INSPECTION_UI_ONLY")=="1":
        if not await ui_projection(): return
        root.remove_child(host); host.queue_free(); await frames(2)
        finish(true)
        return
    if not await real_returns(): return
    if hidden_case and not await hidden_appearance(): return
    # Actual host replacement removes the old view/context, never restores its focus/actor.
    await act("cancel")
    var old_session=state().sessionId
    root.remove_child(host); host.queue_free(); await frames(2)
    host=load("res://Main.tscn").instantiate(); root.add_child(host); await frames(4)
    if private_case:
        var admitted=host.call("StartPreVoyageLocalizationObservation",OS.get_environment("SF2_INSPECTION_REGION_START"))
        if not check(admitted=="started","Replacement admission"): return
        await frames(2)
    if not await enter_battle(): return
    if not check(state().sessionId != old_session and not state().inspection.active,"Session replacement retires disposable inspection"): return
    sample("replacement-retired")
    if private_case:
        # Supplement only geometry on an existing admitted nonzero-origin encounter.
        await act("cancel")
        if not await inspect_page("Cursor"): return
        var region: Dictionary = board().region
        if not check(region != null and region.Origin.X == 16 and region.Origin.Y == 19,
                "Existing Battle02 region exercises admitted nonzero origin"): return
        for edge in [[0,0],[state().mapWidth-1,state().mapHeight-1]]:
            if not await cursor_to(edge[0],edge[1]): return
            if not await wait_for(func(_s): return board().settled,"nonzero region camera"): return
            var b := board()
            if not check(is_equal_approx(b.board.x,(region.Origin.X*24-b.cameraX)*4)
                    and is_equal_approx(b.board.y,(region.Origin.Y*24-b.cameraY)*4)
                    and b.cellSize==96 and b.scale==1,"Camera applies source-region offset once at fixed scale"): return
            if not check(b.cameraX>=region.Origin.X*24 and b.cameraY>=region.Origin.Y*24
                    and b.cameraX+480<=(region.Origin.X+state().mapWidth)*24
                    and b.cameraY+270<=(region.Origin.Y+state().mapHeight)*24,"Camera never exposes neighboring packed area"): return
            sample("nonzero-region-edge-"+str(edge))
        await act("cancel")
    root.remove_child(host); host.queue_free(); await frames(2)
    finish(true)
