extends SceneTree

# Small actual-host geometry/input witness. No session setters, screenshots or frame dumps.
var host: Node
var view: Node
var failures: Array = []
var unavailable: Array = []
var samples: Array = []
var began := Time.get_ticks_msec()
var ended := false
var recovered := false
var case_name := OS.get_environment("SF2_VIEWPORT_CASE")

static func native_reading_sample(tree: SceneTree, label: String) -> Dictionary:
    var id := tree.root.get_window_id()
    var handle := DisplayServer.window_get_native_handle(DisplayServer.WINDOW_HANDLE, id)
    var client := DisplayServer.window_get_size(id)
    var viewport := tree.root.get_visible_rect().size
    var screen := DisplayServer.window_get_current_screen(id)
    return {"label":label, "pid":OS.get_process_id(), "hwnd":str(handle), "display":DisplayServer.get_name(),
        "client":[client.x, client.y], "viewport":[viewport.x, viewport.y],
        "dpi":DisplayServer.screen_get_dpi(screen), "focused":tree.root.has_focus(),
        "valid":handle != 0 and client.x > 0 and client.y > 0}

static func native_input_sample(tree: SceneTree, host_: Node, bindings: Dictionary) -> Dictionary:
    var applied: Dictionary = JSON.parse_string(host_.call("ReadSettingsHostObservationJson"))
    var window: Dictionary = JSON.parse_string(host_.call("ReadWindowSupportObservationJson"))
    var unbound: Array = []
    for action in bindings:
        var key := InputEventKey.new()
        key.keycode = bindings[action]
        if not InputMap.event_is_action(key, "sf2_" + action) or (action == "cancel" and InputMap.event_is_action(key, "sf2_menu")):
            unbound.append(action)
    var covered: bool = window.recovery != null or window.startupPending
    for page in ["SystemMenuView", "SettingsView", "SaveSlotView"]:
        var control := host_.get_node_or_null("HostUi/Content/" + page) as Control
        covered = covered or (control != null and control.is_visible_in_tree())
    return {"label":"native-input", "focused":tree.root.has_focus(), "releaseBarrier":applied.releaseBarrier,
        "held":applied.held, "covered":covered, "unbound":unbound,
        "ready":tree.root.has_focus() and not covered and unbound.is_empty() and applied.releaseBarrier == false and applied.held == false}

static func reading_glyphs(label: Label, expected: int, region: Rect2) -> Dictionary:
    var size := label.get_theme_font_size("font_size")
    var font := label.get_theme_font("font")
    var bounds := label.get_global_rect()
    var glyphs := Rect2()
    var complete := true
    for i in label.text.length():
        if label.text[i].strip_edges().is_empty(): continue
        var glyph: Rect2 = label.get_global_transform() * label.get_character_bounds(i)
        complete = complete and glyph.has_area() and font.has_char(label.text.unicode_at(i))
        if glyph.has_area(): glyphs = glyphs.merge(glyph) if glyphs.has_area() else glyph
    return {"text":label.text, "mounted":label.is_visible_in_tree(), "font":size, "expected":expected,
        "scale":[label.get_global_transform().get_scale().x, label.get_global_transform().get_scale().y],
        "rect":bounds, "glyphs":glyphs, "region":region, "lines":label.get_line_count(),
        "fits":label.is_visible_in_tree() and size == expected and complete and glyphs.has_area()
            and bounds.grow(1).encloses(glyphs) and region.grow(1).encloses(glyphs)}

static func playback_reading(tree: SceneTree, owner: Node, scene: Dictionary, caption_name: String) -> Dictionary:
    var ui := owner.find_child("SceneUi", true, false)
    if ui == null: return {"fits":false, "missing":"SceneUi"}
    var caption := ui.get_node_or_null(caption_name) as Label
    var bar := tree.root.find_child("ActionHintBar", true, false) as Control
    if caption == null or bar == null: return {"fits":false, "missing":"caption or ActionHintBar"}
    var viewport := tree.root.get_visible_rect()
    var body := reading_glyphs(caption, 36, viewport)
    var hint_label: Label = null
    var items_row := bar.find_child("HintItems", true, false)
    if items_row != null:
        for child in items_row.find_children("*", "Label", true, false):
            if child is Label and child.is_visible_in_tree() and not child.text.strip_edges().is_empty():
                hint_label = child
                break
    var action_hint: bool = scene.get("requiresAcknowledgement", false) and bar.is_visible_in_tree() and hint_label != null
    var hint := reading_glyphs(hint_label, 29, viewport) if action_hint else {}
    var no_card_overlap := true
    for card in ["actorCard", "targetCard"]:
        var status: Dictionary = scene.get(card, {})
        if status.get("visible", false):
            var rect: Dictionary = status.rect
            var card_box := Rect2(float(rect.x), float(rect.y), float(rect.width), float(rect.height))
            no_card_overlap = no_card_overlap and not card_box.intersects(body.glyphs)
    return {"body":body, "hint":hint if action_hint else null, "cardsClear":no_card_overlap,
        "fits":ui.find_child("DialogueHint", true, false) == null and body.fits and body.scale == [1.0, 1.0] and no_card_overlap and (not action_hint or hint.fits)}


func _initialize() -> void:
    create_timer(75).timeout.connect(func(): fail("75-second observer deadline"))
    call_deferred("run")

func fail(message: String) -> bool:
    if not ended:
        failures.append(message)
        finish()
    return false

func check(ok: bool, message: String) -> bool:
    return true if ok else fail(message)

func focus() -> bool:
    if ended: return false
    if not root.has_focus():
        if recovered:
            unavailable.append("Native focus lost after one recovery")
            finish(true)
            return false
        recovered = true
        root.grab_focus()
        var deadline := Time.get_ticks_msec() + 1000
        while not root.has_focus() and Time.get_ticks_msec() < deadline: await process_frame
        if not root.has_focus():
            unavailable.append("Native focus unavailable")
            finish(true)
            return false
    return true

func state() -> Dictionary:
    var field := host.find_child("ExplorationSessionView", true, false)
    view = field if field != null and not field.is_queued_for_deletion() else host.find_child("BattleSessionView", true, false)
    return JSON.parse_string(view.call("ReadObservationJson"))

func sample(label: String) -> Dictionary:
    var current := state()
    var row := {"label":label, "focused":root.has_focus(), "owner":str(view.name)}
    if case_name.begins_with("resize-"):
        row.window = {"size":[root.size.x,root.size.y], "position":[root.position.x,root.position.y], "mode":root.mode, "display":DisplayServer.get_name()}
    if case_name.begins_with("resize-paused-"):
        row.window.dpi = DisplayServer.screen_get_dpi(root.current_screen)
        current.pausedMenu = paused_menu()
        row.pausedMenu = current.pausedMenu
    for key in ["sessionId", "revision", "simulationTick", "mode", "map", "stage", "actor", "failure", "wait", "stop", "stopReason", "viewport", "mapViewport", "worldGeometry", "cameraProjection", "logicalView", "entities", "authoredDraws", "authoredGround", "party", "gold", "flags", "cursor", "token", "actors", "previewRect", "zoom", "menu", "help", "dialogue", "choiceProjection", "entrySkip", "battleHandoffPending", "retreat", "scene", "battleChoices", "textId", "skipRequiresRelease", "battleMounted"]:
        if current.has(key): row[key] = current[key]
    var board := host.find_child("MapViewport", true, false)
    if board != null and current.has("stage"):
        row.terrain = JSON.parse_string(board.call("ReadTerrainJson"))
    samples.append(row)
    return current

# Resize only this observer's off-screen native window; never change desktop mode/settings.
# The current viewport center is the retained world anchor, subject to legal-area clamp.
func resize_world() -> void:
    root.position = Vector2i(-20000, -20000)
    await frames(90)
    var initial := sample("resize-initial")
    var sizes := [Vector2i(1600,900), Vector2i(1920,1200), Vector2i(2560,1440), Vector2i(2560,1080), Vector2i(1920,1080)]
    for size in sizes:
        var before := state()
        root.size = size
        await frames(3)
        sample("resize-first-" + str(size))
        await frames(90)
        var after := sample("resize-settled-" + str(size))
        var canvas := Vector2(1920,1080) if size == Vector2i(1600,900) else Vector2(size)
        if not check(root.size == size and Vector2(after.viewport.width,after.viewport.height) == canvas, "Physical client and logical viewport resize"): return
        if not check((root.get_stretch_transform() * canvas).distance_to(Vector2(size)) < 1, "Logical canvas projects to actual client"): return
        if not check(after.failure == null and after.sessionId == initial.sessionId and after.entities[0].x == initial.entities[0].x and after.entities[0].y == initial.entities[0].y, "Resize retains session/player position without adapter errors"): return
        if not check(after.worldGeometry.cellSize == 96 and after.worldGeometry.pixelScale == 4, "Resize retains source scale"): return
        var draw: Dictionary = after.authoredDraws[0]
        var player: Dictionary = after.entities[0]
        var projected := (Vector2(player.x,player.y) / 16 + Vector2(12,12) - Vector2(after.worldGeometry.cameraX,after.worldGeometry.cameraY)) * 4
        if not check(draw.Visible and Vector2(draw.X,draw.Y).distance_to(projected) <= 0.01, "Actual authored draw follows resized camera"): return
        var bounds: Dictionary = before.worldGeometry.bounds
        var old_center := Vector2(before.worldGeometry.cameraX, before.worldGeometry.cameraY) + Vector2(before.viewport.width, before.viewport.height) / 8
        var desired := old_center - canvas / 8
        var extent := canvas / 4
        var expected := Vector2(
            bounds.x + (bounds.width - extent.x) / 2 if bounds.width <= extent.x else clampf(desired.x, bounds.x, bounds.x + bounds.width - extent.x),
            bounds.y + (bounds.height - extent.y) / 2 if bounds.height <= extent.y else clampf(desired.y, bounds.y, bounds.y + bounds.height - extent.y))
        var actual := Vector2(after.worldGeometry.cameraX, after.worldGeometry.cameraY)
        samples.append({"label":"anchor-check", "expectedOrigin":[expected.x,expected.y], "actualOrigin":[actual.x,actual.y], "centerDriftSourcePixels":[actual.x-desired.x,actual.y-desired.y]})
        if case_name == "resize-story":
            # Controlled program explicitly frames source point (25.5,25.5) cells.
            expected = Vector2(25.5,25.5) * 24 - extent / 2 + Vector2(0,24)
            if not check(actual.distance_to(expected) <= 0.26, "Explicit story camera remains authoritative"): return
        elif case_name in ["resize-edge", "resize-low"]:
            var edge := Vector2(bounds.x + bounds.width - extent.x, bounds.y + bounds.height - extent.y) if case_name == "resize-edge" else Vector2(bounds.x,bounds.y)
            if not check(actual.distance_to(edge) <= 0.26, "Legal edge clamp retains priority over anchor"): return
        elif OS.get_environment("SF2_VIEWPORT_RESIZE_CHECK") == "1":
            if not check(actual.distance_to(expected) <= 0.26, "Resize preserves center anchor except legal clamp/centering"): return
    if case_name != "resize-story":
        if not await tap(KEY_RIGHT): return
        if not await wait_for(func(s): return s.get("canWaitAtInput", false), "fresh movement after resize"): return
        await frames(15)
        var moved := sample("resize-fresh-input")
        if not check(moved.entities[0].x > initial.entities[0].x, "Fresh input remains usable after resize"): return
    finish(true)

func paused_menu() -> String:
    for menu in ["SettingsView", "SystemMenuView", "PartyStatus"]:
        var control := host.find_child(menu, true, false) as Control
        if control != null and control.is_visible_in_tree(): return menu
    return "FieldMenu" if state().fieldMenu.visible else ""

func paused_draw_frame(current: Dictionary) -> int:
    if case_name == "resize-paused-private":
        var camera = current.get("cameraProjection")
        return 0 if camera == null else camera.processFrame
    return 0 if current.authoredDraws.is_empty() else current.authoredDraws[0].Frame

func paused_resize_sample(label: String, old_state: Dictionary, menu: String, mode: int) -> bool:
    var deadline := Time.get_ticks_msec() + 4000
    while Time.get_ticks_msec() < deadline:
        await process_frame
        var current := state()
        if root.mode != mode or current.viewport == old_state.viewport or \
                paused_draw_frame(current) <= paused_draw_frame(old_state): continue
        var first := sample(label + "-first-draw")
        await frames(20)
        var settled := sample(label + "-settled")
        for rendered in [first, settled]:
            if not check(rendered.failure == null and rendered.pausedMenu == menu, "Caller remains visible after " + label): return false
            for key in ["sessionId", "revision", "simulationTick", "entities", "party", "gold", "flags", "cursor", "token"]:
                if not check(rendered[key] == old_state[key], "Paused snapshot retains " + key): return false
            var viewport := Vector2(rendered.viewport.width, rendered.viewport.height)
            if not check(rendered.worldGeometry.cachedViewport == rendered.viewport, "Camera uses current logical viewport on " + label): return false
            var bounds: Dictionary = rendered.worldGeometry.bounds
            var camera := Vector2(rendered.worldGeometry.cameraX, rendered.worldGeometry.cameraY)
            var ground := Rect2((Vector2(bounds.x, bounds.y) - camera) * 4, Vector2(bounds.width, bounds.height) * 4)
            var legal := ground.intersection(Rect2(Vector2.ZERO, viewport))
            if case_name == "resize-paused-private":
                var projection: Dictionary = rendered.cameraProjection
                if not check(Vector2(projection.width,projection.height) == viewport and projection.background.draws > 0,
                        "Private background uses resized draw extent"): return false
                if not check(projection.legalScreen == rendered.worldGeometry.legalScreen, "Private clip follows the legal world"): return false
                var previous: Dictionary = old_state.cameraProjection
                if not check(projection.exteriorColor == previous.exteriorColor and projection.logicalView == previous.logicalView,
                        "Private exterior and plane identity are retained"): return false
                if not check(not projection.actors.is_empty() and projection.foreground != null,
                        "Private actor and foreground passes are present"): return false
                if not check(projection.actors.any(func(actor): return actor.entity == "entity-0" and actor.visible),
                        "The settled player remains visible near the map edge on " + label): return false
                # More visible terrain can add high-priority restores between actor passes.
                var old_order: Array = previous.actors.map(func(actor): return actor.entity)
                var new_order: Array = projection.actors.map(func(actor): return actor.entity)
                if not check(new_order == old_order and projection.background.pass < projection.foreground.pass and
                        projection.foreground.pass < projection.actors[0].pass,
                        "Private background, foreground and actor order is retained"): return false
                if label == "maximize" and not check(projection.foreground.draws > 0,
                        "Wider private field draws the foreground plane"): return false
                continue
            var drawn: Dictionary = rendered.authoredGround
            if not check(Rect2(drawn.x, drawn.y, drawn.width, drawn.height).is_equal_approx(legal),
                    "Draw clips to the current viewport and legal world bounds on " + label): return false
            if case_name == "resize-paused-small":
                if not check(legal.size.x < viewport.x and legal.size.y < viewport.y and legal.get_center().distance_to(viewport / 2) <= 1,
                        "Small legal room retains centered exterior"): return false
            elif not check(legal.size == viewport, "Large interior fills resized viewport on " + label): return false
            var entity: Dictionary = rendered.entities[0]
            var draw: Dictionary = rendered.authoredDraws[0]
            var center := (Vector2(entity.x,entity.y) / 16 + Vector2(12,12) - camera) * 4
            if not check(draw.Visible and Vector2(draw.X,draw.Y).distance_to(center) <= 0.01, "Rendered actor follows resized camera"): return false
        return true
    sample(label + "-unavailable")
    return fail("No new rendered viewport after " + label)

func resize_paused() -> void:
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "pauseable exploration"): return
    root.size = Vector2i(1600,900)
    await frames(10)
    var menu := "FieldMenu"
    if case_name in ["resize-paused-system", "resize-paused-settings"]:
        if not await tap(KEY_ESCAPE): return
        menu = "SystemMenuView"
        if case_name == "resize-paused-settings":
            if not await tap(KEY_ENTER): return
            menu = "SettingsView"
    else:
        if not await tap(KEY_X): return
        if case_name == "resize-paused-member":
            if not await tap(KEY_ENTER): return
            menu = "PartyStatus"
    if not check(paused_menu() == menu, "Mapped input reaches " + menu): return
    var before := sample("windowed-paused")
    root.mode = Window.MODE_MAXIMIZED
    if not await paused_resize_sample("maximize", before, menu, Window.MODE_MAXIMIZED): return
    var larger := state()
    root.mode = Window.MODE_WINDOWED
    root.size = Vector2i(1600,900)
    if not await paused_resize_sample("restore", larger, menu, Window.MODE_WINDOWED): return
    if not check(root.size == Vector2i(1600,900), "Restored original physical client size"): return
    for _step in range(2):
        if paused_menu().is_empty(): break
        if not await tap(KEY_ESCAPE): return
    if not check(paused_menu().is_empty(), "Fresh Back returns to field"): return
    if case_name != "resize-paused-private":
        if not await tap(KEY_RIGHT): return
        if not await wait_for(func(s): return s.entities[0].x > before.entities[0].x and s.canWaitAtInput, "fresh movement after pause"): return
    sample("resumed")
    finish(true)

func wait_for(test: Callable, label: String, seconds := 8.0) -> bool:
    var deadline := Time.get_ticks_msec() + int(seconds * 1000)
    while Time.get_ticks_msec() < deadline:
        if not await focus(): return false
        var current := state()
        if current.get("failure") != null:
            sample("failure")
            return fail("Adapter/session failure: " + str(current.failure))
        if test.call(current): return true
        await process_frame
    sample("deadline-" + label)
    return fail("Deadline: " + label)

func key_event(code: Key, pressed: bool) -> void:
    var event := InputEventKey.new()
    event.keycode = code
    event.pressed = pressed
    Input.parse_input_event(event)

func tap(code: Key) -> bool:
    if not await focus(): return false
    key_event(code, true)
    await process_frame
    await process_frame
    key_event(code, false)
    await process_frame
    return not ended

func frames(count: int) -> void:
    for index in range(count):
        if ended: return
        await process_frame

func geometry(current: Dictionary) -> bool:
    if not check(current.viewport.width == 1920 and current.viewport.height == 1080, "Actual 1920x1080 host"): return false
    if not check(current.mapViewport == current.viewport, "Common full world rectangle"): return false
    if current.has("worldGeometry"):
        if not check(current.worldGeometry.cellSize == 96 and current.worldGeometry.pixelScale == 4, "Field shared cell/sampling"): return false
        var projection = current.get("cameraProjection")
        if projection != null:
            if not check(projection.scale == 4 and not projection.actors.is_empty(), "Private actual actor/plane draw available"): return false
            for actor in projection.actors:
                if not check(actor.width == 96 and actor.height == 96, "Ordinary source sprite frame remains 96px"): return false
    else:
        var terrain: Dictionary = samples[-1].terrain
        if not check(terrain.cellSize == 96 and terrain.scale == 1 and terrain.pixelScale == 4, "Battle fixed scale"): return false
        for actor in terrain.actors:
            if not check(actor.outputWidth == 96 and actor.outputHeight == 96 and actor.scale == 4, "Private battle sprite matches field scale"): return false
    return true

# Small public controlled packages, prepared before ordinary host admission.
func prepare_resize() -> void:
    var doc: Dictionary = JSON.parse_string(FileAccess.get_file_as_string("res://../content/authored/harbor-arrival.json"))
    var map: Dictionary = doc.world.maps[0]
    map.layout = []
    for y in range(64):
        var row: Array = []
        row.resize(64); row.fill(0); map.layout.append(row)
    map.areas = [{"minX":4,"minY":4,"maxX":59,"maxY":59}]
    map.entities = []; map.events = []
    doc.start.position = {"x":30,"y":30}
    if case_name == "resize-edge": doc.start.position = {"x":58,"y":58}
    if case_name == "resize-low": doc.start.position = {"x":5,"y":5}
    if case_name in ["resize-small", "resize-paused-small"]:
        map.areas = [{"minX":51,"minY":10,"maxX":61,"maxY":19}]
        doc.start.position = {"x":55,"y":14}
    if case_name == "resize-story":
        doc.world.programs.append({"id":"resize-camera","instructions":[
            {"op":"camera-target","position":{"x":25,"y":25}}, {"op":"wait-view"},
            {"op":"text-cursor","text":100}, {"op":"show-text","mode":"single","speaker":null}, {"op":"end"}]})
        doc.start.program = {"program":"resize-camera","instruction":0}
    var file := FileAccess.open(OS.get_environment("SF2_VIEWPORT_RESIZE_PACKAGE"), FileAccess.WRITE)
    file.store_string(JSON.stringify(integral_numbers(doc))); file.close()

func integral_numbers(value: Variant) -> Variant:
    if value is Dictionary:
        for key in value: value[key] = integral_numbers(value[key])
    elif value is Array:
        for index in range(value.size()): value[index] = integral_numbers(value[index])
    elif value is float and value == floor(value): return int(value)
    return value

# Inspect one moving actor against the same stationary source tiles and draw order.
func roof_occlusion() -> void:
    for frame in range(900):
        await process_frame
        if host.find_child("ExplorationSessionView", true, false) != null and state().get("canWaitAtInput", false):
            break
    if not check(view != null and state().get("canWaitAtInput", false) and state().map == "map-6",
            "Post-audience Map6 field input"): return
    var near_4k := OS.get_environment("SF2_VIEWPORT_ROOF_NEAR_4K") == "1"
    var size := Vector2i(3586, 2040) if near_4k else Vector2i(1920, 1080)
    root.size = size
    await frames(5)
    var region := Vector4i(19, 48, 4, 5)
    view.call("ObserveLayoutRegion", region.x, region.y, region.z, region.w)
    var baseline: Dictionary = {}
    var words: Array = []
    var roof: Variant
    var sequence := 0
    var anchor := Vector2.ZERO
    var clipped := 0
    var facings: Dictionary = {}
    var crossing: Dictionary = {}
    var completed_crossing := false
    for frame in range(285):
        await RenderingServer.frame_post_draw
        var layout: Dictionary = view.call("ReadLayoutRegion", region.x, region.y, region.z, region.w)
        if layout.draw == null or layout.draw.drawSequence == sequence: continue
        sequence = layout.draw.drawSequence
        var current := state()
        var camera: Dictionary = current.cameraProjection
        var center := Vector2(camera.cameraX, camera.cameraY)
        if words.is_empty():
            if not check(root.size == size and Vector2i(camera.width, camera.height) == size,
                    "Native roof sample uses the requested window and draw extent"): return
            anchor = center
            words = layout.words
            roof = layout.roof
            for use in layout.draw.uses:
                if use.overlay and use.highPriority and use.subject == null:
                    baseline[roof_tile(use)] = use
            samples.append({"layout":words, "roof":roof, "viewport":current.viewport, "pid":OS.get_process_id(),
                "window":[root.size.x,root.size.y], "baseline":baseline.values(), "camera":anchor})
        if not check(current.failure == null and not layout.draw.overflow and center == anchor and
                layout.words == words and layout.roof == roof, "Stable Map6 camera, roof and working layout"): return
        var actor: Dictionary = {}
        var uses: Array = []
        var covered: Dictionary = {}
        for candidate in camera.actors:
            if candidate.entity == "entity-134": actor = candidate
        for use in layout.draw.uses:
            if not use.overlay or use.subject != "entity-134": continue
            var tile := roof_tile(use)
            covered[tile] = true
            var base: Dictionary = baseline[tile]
            var before := Vector2(base.textureX - base.x / camera.scale, base.textureY - base.y / camera.scale)
            var repaint := Vector2(use.textureX - use.x / camera.scale, use.textureY - use.y / camera.scale)
            if not check(before.is_equal_approx(repaint) and base.resourceIdentity == use.resourceIdentity and
                    use.words == base.words and use.highPriority and not actor.highPriority and
                    base.pass < actor.pass and actor.pass < use.pass and not use.clipUv and not base.clipUv,
                    "Occlusion uses the baseline texel transform after actor ink"): return
            if not is_equal_approx(use.textureX, roundf(use.textureX)) or not is_equal_approx(use.textureY, roundf(use.textureY)):
                clipped += 1
            uses.append(use)
        for tile in baseline:
            var phase: int = crossing.get(tile, 0)
            if covered.has(tile) and phase == 1: crossing[tile] = 2
            if not covered.has(tile):
                if phase == 0: crossing[tile] = 1
                if phase == 2: completed_crossing = true
        if not uses.is_empty(): facings[actor.facing] = true
        samples.append({"tick":camera.simulationTick, "actor":actor, "uses":uses})
    if not check(completed_crossing and clipped > 0 and facings.size() >= 2,
            "Moving NPC crosses fractional roof edges and leaves an unobstructed sample"): return
    samples.append({"audio":JSON.parse_string(host.call("ReadAudioObservationJson")), "fractionalClips":clipped})
    finish(true)

func roof_tile(use: Dictionary) -> Vector4i:
    return Vector4i(use.sourceX, use.sourceY, use.block, use.tile)

const FallbackSettings := preload("res://probes/settings_navigation.gd")

func apply_fallback_settings(change_locale: bool) -> bool:
    var entry := host.find_child("SystemMenuEntry", true, false) as Button
    if not check(entry != null and entry.is_visible_in_tree() and not entry.disabled, "Visible host Menu entry"): return false
    for pressed in [true, false]:
        var event := InputEventMouseButton.new()
        event.position = entry.get_global_rect().get_center()
        event.button_index = MOUSE_BUTTON_LEFT
        event.pressed = pressed
        Input.parse_input_event(event)
        await frames(2)
    var system := host.get_node_or_null("HostUi/Content/SystemMenuView")
    if not check(system != null and system.is_visible_in_tree(), "System Menu owns input"): return false
    var choice := system.find_child("SystemSettings", true, false) as Button
    if not check(choice != null and choice.is_visible_in_tree(), "Visible Settings row"): return false
    for i in range(6):
        if choice.theme_type_variation == "EntrySelectedButton": break
        await FallbackSettings.tap(self, "down")
    if not check(choice.theme_type_variation == "EntrySelectedButton", "Settings row receives selection"): return false
    await FallbackSettings.tap(self, "confirm")
    var settings := host.get_node_or_null("HostUi/Content/SettingsView")
    if not check(settings != null and settings.is_visible_in_tree(), "Settings owns input"): return false
    if change_locale:
        if not await FallbackSettings.setting(settings, "language"): return fail("Language setting is reachable")
        await FallbackSettings.tap(self, "confirm")
    if not await FallbackSettings.setting(settings, "apply"): return fail("Apply is reachable")
    await FallbackSettings.tap(self, "confirm")
    var applied: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson")).applied
    if not check(applied.Language == ("zh-CN" if change_locale else "en"), "Apply installs the expected preference"): return false
    # Apply returns to System Menu. The registered X binding is also available for gameplay Back.
    if not await tap(KEY_X): return false
    await frames(4)
    return check(host.get_node_or_null("HostUi/Content/SystemMenuView") == null, "Apply returns through System Menu")

func board_fallback() -> bool:
    var board := view.get_node_or_null("MapViewport/Board") as Control
    if not check(board != null and board.is_visible_in_tree(), "Visible authored board"): return false
    var found := {"chest": 0, "actor": 0}
    var region := (board.get_parent() as Control).get_global_rect().intersection(board.get_global_rect())
    var actors: Array = state().actors
    var numbers := {"champion":"1", "receiver":"2", "reserve":"3"}
    var ink: Array[Rect2] = []
    for label in board.get_children():
        if not label is Label or not label.is_visible_in_tree(): continue
        var chest: bool = str(label.name).begins_with("Chest_")
        var kind: String = "chest" if chest else "actor"
        found[kind] += 1
        var top_left: Vector2 = label.get_global_rect().position
        var cell := Rect2(top_left if chest else top_left - Vector2(2, 4), Vector2(96, 96))
        var receipt := reading_glyphs(label, FallbackSettings.BODY_SIZE, region.intersection(cell))
        receipt.label = str(label.name)
        if not chest:
            var id := str(label.name).trim_prefix("Actor_")
            var row: Array = actors.filter(func(actor): return actor.id == id)
            if not check(row.size() == 1, "Board marker resolves one actor: " + id): return false
            receipt.facing = row[0].facing
            receipt.drawnFacing = row[0].markerDrawnFacing
            receipt.cell = cell
            if not check(receipt.text == numbers[id] and receipt.drawnFacing == receipt.facing,
                    "Stable in-cell number and drawn direction: " + id): return false
        samples.append(receipt)
        if not check(receipt.font == FallbackSettings.BODY_SIZE and receipt.scale == [1.0, 1.0] and receipt.fits,
                "Board text is readable in its cell: " + receipt.label): return false
        if not check(ink.all(func(other): return not other.intersects(receipt.glyphs)),
                "No actor or chest glyph overlaps " + receipt.label): return false
        ink.append(receipt.glyphs)
        if chest and not check(label.text == "宝箱", "Chest updates locale on Apply"): return false
    return check(found.chest > 0 and found.actor > 0, "Actual chest and actor fallback labels were measured")

func board_actor_details(id: String, name_: String, hp: int, max_hp: int, cell: Vector2i) -> bool:
    var cursor: Dictionary = state().inspection
    samples.append({"label":"board-cursor-" + id, "cursor":cursor.cursor, "card":cursor.hover})
    if not check(cursor.page == "Cursor" and cursor.cursor != null
        and Vector2i(int(cursor.cursor.X), int(cursor.cursor.Y)) == cell
        and cursor.hover != null and cursor.hover.actor == id and cursor.hover.name == name_
        and cursor.hover.hp.current == hp and cursor.hover.hp.maximum == max_hp,
        "The numbered cell shows its actor's full identity and vitals in Cursor"): return false
    if not await tap(KEY_ENTER): return false
    var full: Dictionary = state().inspection
    samples.append({"label":"board-full-" + id, "page":full.page, "unit":full.unit})
    if not check(full.page == "Full" and full.unit != null and full.unit.Actor.Value == id and full.full.name == name_
        and full.unit.Hp == hp and full.unit.MaxHp == max_hp, "Full shows the same inspected actor and HP"): return false
    if not await tap(KEY_X): return false
    var back: Dictionary = state().inspection
    return check(back.page == "Cursor" and back.cursor == cursor.cursor, "Back from Full retains the numbered cell")

func field_identity_state(current: Dictionary) -> Array:
    var player: Array = current.entities.filter(func(entity): return entity.id == "entity-0")
    if player.size() != 1: return []
    return [current.sessionId, current.map, player[0].x, player[0].y, current.party, current.gold, current.itemCustody]

func icon_fallback() -> bool:
    var member := view.find_child("MemberLayer", true, false)
    if not check(member != null and member.is_visible_in_tree(), "Field Member owns identity rows"): return false
    var pixels: Array = JSON.parse_string(host.call("ReadIdentityIconPixelsObservationJson"))
    var missing: Array = pixels.filter(func(row): return row.art.identity == "identity-icon.item.113")
    var present: Array = pixels.filter(func(row): return row.art.identity == "identity-icon.item.0")
    if not check(missing.size() == 1 and present.size() == 1, "Field Member has the missing and registered identities"): return false
    var marker := member.find_child("MissingIdentityIcon", true, false)
    for candidate in member.find_children("MissingIdentityIcon", "Label", true, false):
        if candidate.is_visible_in_tree(): marker = candidate; break
    if not check(marker != null and marker.is_visible_in_tree(), "Real missing-art label is mounted"): return false
    var reading := reading_glyphs(marker, FallbackSettings.BODY_SIZE, marker.get_parent().get_global_rect())
    samples.append({"label":"field-identity", "warning":reading, "missing":missing[0].art, "present":present[0].art})
    return check(reading.fits and reading.text == "!" and missing[0].art.error == "identity-icon-binding-required"
        and missing[0].art.texture == null and present[0].art.error == null
        and present[0].art.drawn == present[0].art.resource and present[0].art.texture != null,
        "Missing warning fits its cell and the other identity still draws its registered texture")

func fallback_reading() -> void:
    root.grab_focus()
    await frames(5)
    if not await focus(): return
    var native := native_reading_sample(self, case_name)
    samples.append(native)
    if not check(native.valid and native.display == "Windows" and native.focused, "Native focused window prerequisite"): return
    var input := native_input_sample(self, host, {"confirm":KEY_ENTER, "cancel":KEY_X, "down":KEY_DOWN,
        "equipment":KEY_E, "right":KEY_RIGHT, "up":KEY_UP})
    samples.append(input)
    if not check(input.ready, "Native mapped input is released and uncovered"): return
    var board_case := case_name == "fallback-board"
    view = host.find_child("BattleSessionView" if board_case else "ExplorationSessionView", true, false)
    if not check(view != null, "Authored package mounts the expected presenter"): return
    var before := state()
    if not check(before.failure == null, "Start without a presentation failure"): return
    if board_case:
        if not check(before.stage == "Movement", "Board has ordinary movement"): return
    else:
        if not check(before.canWaitAtInput, "Field has ordinary input"): return
        if not await tap(KEY_E): return
        # The host Menu entry is intentionally disabled while the field Member owns input.
        if not await tap(KEY_X): return
        if not check(state().canWaitAtInput, "Field Back returns before applying preferences"): return
    if not await apply_fallback_settings(board_case): return
    var after := state()
    if board_case:
        if not check(after.revision == before.revision and after.sessionId == before.sessionId and after.failure == null
            and after.stage == "Movement" and after.previewX == before.previewX and after.previewY == before.previewY,
            "Apply retains the live battle revision and legal board location"): return
        if not board_fallback(): return
        if not await tap(KEY_X): return
        if not await board_actor_details("champion", "Champion", 200, 200, Vector2i(1, 2)): return
        if not await tap(KEY_RIGHT): return
        if not await board_actor_details("receiver", "Receiver", 100, 200, Vector2i(2, 2)): return
        if not await tap(KEY_X): return
        if not check(state().stage == "Movement" and not state().inspection.active, "Cursor Back restores movement"): return
        if not await tap(KEY_UP): return
        if not await wait_for(func(s): return s.get("movement") == null and s.get("previewY") == before.previewY - 1,
                "fresh board movement"): return
        samples.append({"label":"board-fresh-movement", "x":state().previewX, "y":state().previewY})
    else:
        var prior := field_identity_state(before)
        var returned := field_identity_state(after)
        samples.append({"label":"field-apply-return", "revisionBefore":before.revision, "revisionAfter":after.revision,
            "map":after.map, "player":returned.slice(2, 4), "sameIdentityState":not prior.is_empty() and prior == returned})
        if not check(not prior.is_empty() and prior == returned and after.failure == null,
                "Apply preserves the same field, player position, party, gold and item custody"): return
        if not await tap(KEY_E): return
        if not icon_fallback(): return
        if not await tap(KEY_X): return
        if not check(state().canWaitAtInput and state().failure == null, "Member Back restores field input"): return
    root.remove_child(host); host.queue_free(); await frames(2)
    finish(true)

func run() -> void:
    if case_name != "roof-occlusion" and not case_name.begins_with("fallback-"): root.size = Vector2i(1920,1080)
    if case_name.begins_with("resize-") and case_name != "resize-paused-private": prepare_resize()
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    if case_name == "roof-occlusion":
        await roof_occlusion()
        return
    if case_name.begins_with("fallback-"):
        await fallback_reading()
        return
    root.grab_focus()
    await frames(5)
    state() # Subscribe to the existing camera draw readback before sampling.
    await frames(5)
    if not await focus(): return
    if case_name.begins_with("resize-paused-"):
        await resize_paused()
        return
    if case_name.begins_with("resize-"):
        await resize_world()
        return
    elif case_name in ["entry", "region"]:
        await entry()
        return
    elif case_name == "far":
        await far_target()
        return
    elif case_name == "scene":
        await scene()
        return
    else:
        if not await wait_for(func(s): return s.get("canWaitAtInput", false), "field input"): return
        await frames(3)
        var initial := sample("field-initial")
        if not geometry(initial): return
        if case_name == "room":
            if not check(initial.worldGeometry.legalScreen == {"x":432.0,"y":60.0,"width":1056.0,"height":960.0}, "Small legal room is centered at fixed scale"): return
            view.call("ObserveLayoutRegion",48,0,8,2)
            await frames(3)
            var boundary: Dictionary = view.call("ReadLayoutRegion",48,0,8,2)
            samples.append({"label":"legal-boundary-draw", "draw":boundary.draw})
            if not check(boundary.draw != null and not boundary.draw.uses.is_empty(), "Boundary actual draw is available"): return
            for use in boundary.draw.uses:
                if not check(use.sourceX >= 51 and use.x >= 432 and use.x + use.width <= 1488, "No adjacent packed room draw beyond legal boundary"): return
            view.call("ObserveLayoutRegion",0,0,1,1)
        if case_name == "warp":
            for step in range(2):
                if not await tap(KEY_LEFT): return
                if not await wait_for(func(s): return s.get("canWaitAtInput", false), "room exit step"): return
            await frames(12)
            var warped := sample("same-map-area-transfer")
            if not geometry(warped): return
            if not check(warped.cameraProjection.actors.any(func(a): return a.entity == "entity-0" and a.visible), "Player is visible immediately after packed-room warp"): return
            if not check(warped.worldGeometry.bounds.x == 0 and warped.worldGeometry.legalScreen.width == 1920, "Warp changes legal area without exposing packed rooms"): return
            finish(true)
            return
        if case_name == "inspect":
            finish(true)
            return
        if not await tap(KEY_RIGHT): return
        if not await wait_for(func(s): return s.get("canWaitAtInput", false), "field step"): return
        await frames(24)
        var moved := sample("field-moved-turned")
        if not geometry(moved): return
        if not await tap(KEY_LEFT): return
        if not await wait_for(func(s): return s.get("canWaitAtInput", false), "return step"): return
        await frames(12)
        sample("field-returned")
    finish(true)

func entry() -> void:
    var skipped := false
    var skip_attempts := 0
    var deadline := Time.get_ticks_msec() + 15000
    while Time.get_ticks_msec() < deadline:
        if not await focus(): return
        var current := state()
        if current.get("failure") != null:
            sample("entry-failure")
            fail("Entry adapter failure")
            return
        if current.has("stage"): break
        if not skipped and skip_attempts < 2 and not current.get("skipRequiresRelease", true) and "Skip battle intro" in str(current.get("help", "")):
            sample("field-before-entry")
            skip_attempts += 1
            await tap(KEY_ESCAPE)
            var after_skip := sample("after-skip-attempt-" + str(skip_attempts))
            skipped = after_skip.get("entrySkip") != null or after_skip.get("battleHandoffPending", false) or after_skip.has("stage")
            if not skipped and skip_attempts == 2:
                fail("Two eligible mapped Cancel attempts did not start entry skip")
                return
        elif current.get("entrySkip") != null or current.get("battleHandoffPending", false):
            await process_frame
        elif current.get("canWaitForText", false) or current.get("wait") == "ChoiceWait" or "Reveal / Continue" in str(current.get("help", "")):
            await tap(KEY_ENTER)
        else: await process_frame
    if not await wait_for(func(s): return s.get("stage") == "Movement", "first battle control"): return
    sample("battle-handoff-first-frame")
    await frames(60)
    var initial := sample("battle-initial")
    if not geometry(initial): return
    if not await tap(KEY_ENTER): return
    await frames(4)
    var menu := sample("battle-menu-overlay")
    if not check(menu.mapViewport == initial.mapViewport and menu.zoom == initial.zoom and menu.previewRect == initial.previewRect, "Opening menu preserves world geometry"): return
    if not await tap(KEY_ESCAPE): return
    if not await tap(KEY_UP): return
    await frames(45)
    var moved := sample("battle-movement-preview")
    if not geometry(moved): return
    if not await tap(KEY_ESCAPE): return # restore the provisional tile
    # Stay only until the already learned Egress user receives ordinary control.
    for turn in range(4):
        var current := state()
        if current.actor == "ally-0": break
        if not await tap(KEY_ENTER): return
        if not await tap(KEY_SPACE): return
        if not await wait_for(func(s): return s.get("stage") == "Movement" and s.get("stopReason") == "PlayerInput" and s.get("movement") == null, "next ordinary ally", 12.0): return
    if not check(state().actor == "ally-0", "Egress user receives normal control"): return
    if not await tap(KEY_ENTER): return
    if not await tap(KEY_H): return
    await frames(3)
    var magic := sample("battle-magic-list")
    if not check(magic.menu.layout.listVisible and not magic.menu.layout.rows.is_empty(), "Actual spell list overlays fixed world"): return
    if case_name == "entry":
        if not check(magic.menu.layout.detail.contains("Unavailable"), "Unsupported historical Egress remains explicit"): return
        if not await tap(KEY_ESCAPE): return
        if not await tap(KEY_I): return
        if not await tap(KEY_DOWN): return
        if not await tap(KEY_ENTER): return
        if not await wait_for(func(s): return s.get("stage") in ["TargetChoice", "CommitReady"], "actual item targeting"): return
        var first_target := sample("item-target-first")
        if not await tap(KEY_TAB): return
        await frames(30)
        var second_target := sample("item-target-next")
        if not check(second_target.zoom == first_target.zoom, "Changing target only pans"): return
        finish(true)
        return
    if not await tap(KEY_ENTER): return
    await frames(3)
    var targeted := sample("battle-target")
    if not check(targeted.stage == "CommitReady", "Existing Egress self target"): return
    if not await tap(KEY_ENTER): return
    if not await wait_for(func(s): return s.get("retreat", {}).get("revealed", false), "actual Egress text"): return
    sample("egress-text")
    if not await tap(KEY_ENTER): return
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "usable field return", 15.0): return
    await frames(12)
    var returned := sample("field-return")
    if not geometry(returned): return
    if not check(returned.sessionId == initial.sessionId, "Same session through entry and return"): return
    if not await tap(KEY_DOWN): return
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "usable returned movement"): return
    sample("field-return-moved")
    finish(true)

func clear_panels(current: Dictionary) -> bool:
    var layout: Dictionary = current.menu.layout
    var panels: Array = [layout.actor, layout.context, layout.description]
    if layout.listVisible: panels.append(layout.list)
    if layout.diamondVisible: panels.append(layout.diamond)
    for i in range(panels.size()):
        var a: Dictionary = panels[i]
        var rect := Rect2(a.x,a.y,a.width,a.height)
        if not check(Rect2(0,0,1920,1080).encloses(rect), "Visible panel stays within viewport"): return false
        for j in range(i):
            var b: Dictionary = panels[j]
            if not check(not rect.intersects(Rect2(b.x,b.y,b.width,b.height)), "Visible panels never overlap"): return false
    return true

func far_target() -> void:
    if not await wait_for(func(s): return s.get("stage") == "Movement", "authored large board"): return
    await frames(30)
    var initial := sample("authored-near")
    if not geometry(initial): return
    if not await tap(KEY_RIGHT): return
    await frames(30)
    var preview := sample("authored-preview")
    if not check(preview.previewX != initial.previewX and preview.zoom == initial.zoom, "Provisional movement retains scale"): return
    if not await tap(KEY_ESCAPE): return
    await frames(30)
    if not await tap(KEY_ENTER): return
    if not await tap(KEY_H): return
    await frames(5)
    var list_open := sample("authored-list-at-near-subject")
    if not clear_panels(list_open): return
    if not await tap(KEY_ENTER): return
    await frames(30)
    var near := sample("authored-self-target")
    if not clear_panels(near): return
    if not await tap(KEY_TAB): return
    await frames(240)
    var far := sample("authored-distant-target")
    if not geometry(far) or not clear_panels(far): return
    if not check(far.target == "guard-a" and far.zoom == near.zoom, "Far target never shrinks world"): return
    var target: Dictionary = far.actors.filter(func(a): return a.id == "guard-a")[0]
    if not check(target.insideMap, "Distant subject pans inside legal view"): return
    var description: Dictionary = far.menu.layout.description
    var target_rect := Rect2(target.globalRect.x,target.globalRect.y,target.globalRect.width,target.globalRect.height)
    if not check(not target_rect.intersects(Rect2(description.x,description.y,description.width,description.height)), "Corner description avoids the edge-clamped subject"): return
    var camera: Dictionary = samples[-1].terrain
    if not await tap(KEY_ESCAPE): return
    if not await tap(KEY_ESCAPE): return
    await frames(240)
    sample("authored-cancelled-to-actor")
    if not check(samples[-1].terrain.cameraX != camera.cameraX, "Cancel restores focus by panning"): return
    finish(true)

func scene() -> void:
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "source zone input"): return
    sample("before-source-zone")
    if not await tap(KEY_DOWN): return
    if not await wait_for(func(s): return s.get("canWaitAtInput", false), "zone approach"): return
    if not await tap(KEY_RIGHT): return
    var last_text := -1
    var deadline := Time.get_ticks_msec() + 45000
    while Time.get_ticks_msec() < deadline:
        if not await focus(): return
        var current := state()
        if current.get("failure") != null:
            sample("scene-failure")
            fail("Scene input failed")
            return
        var text := int(current.textId) if current.get("textId") != null else -1
        if text != last_text and not str(current.get("dialogue", "")).is_empty():
            await frames(3)
            sample("source-text-" + str(text))
            last_text = text
        if text == 525 and current.get("canWaitForText", false):
            await frames(3)
            var wall := sample("teacher-wall-525")
            if not geometry(wall): return
            var occlusions: Array = wall.cameraProjection.occlusionDraws
            if not check(occlusions.any(func(o): return o.subject == "entity-142" and o.overlaps.size() > 0), "Actual source teacher ink receives wall fragments"): return
            finish(true)
            return
        if current.get("canWaitForText", false) or "Reveal / Continue" in str(current.get("help", "")):
            await tap(KEY_ENTER)
        else: await process_frame
    sample("scene-deadline")
    fail("Bounded source scene did not reach wall boundary")

func finish(completed := false) -> void:
    if ended: return
    ended = true
    var output := OS.get_environment("SF2_VIEWPORT_OUTPUT")
    var file := FileAccess.open(output, FileAccess.WRITE)
    if file == null:
        push_error("Missing viewport output destination")
        quit(2)
        return
    file.store_string(JSON.stringify({"passed":completed and failures.is_empty() and unavailable.is_empty(), "failures":failures, "unavailable":unavailable, "elapsedMs":Time.get_ticks_msec()-began, "samples":samples}, "  "))
    file.close()
    quit(0 if completed and failures.is_empty() and unavailable.is_empty() else 1)
