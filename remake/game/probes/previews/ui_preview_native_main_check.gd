extends RefCounted

# Native Main window canvas, logical UI scale, and centered MenuArea verification (#2434).
static func run(probe: SceneTree) -> void:
    var host: Node = load("res://Main.tscn").instantiate()
    probe.host = host
    probe.root.add_child(host)
    await probe.frames(10)
    probe.root.grab_focus()
    if not await probe.wait_until(func():
        var found := host.find_child("ExplorationSessionView", true, false)
        return found != null and found.is_visible_in_tree(), "Native Main ExplorationSessionView", 600):
        return
    probe.view = host.find_child("ExplorationSessionView", true, false)
    DisplayServer.window_move_to_foreground()
    probe.root.grab_focus()
    if not await probe.wait_until(func():
        var s: Dictionary = probe.state()
        return s.get("canWaitAtInput", false) and s.get("settledFieldEntry", false) and s.get("focused", false),
        "Native Main settled focused Map26", 480):
        return
    await probe.frames(6)
    for attempt in range(60):
        var s: Dictionary = probe.state()
        if s.get("caravan", {}).get("visible", false):
            break
        if s.get("canWaitForText", false) or s.get("wait") == "FieldTextWait" or (s.get("canWaitAtInput", false) and attempt % 5 == 0):
            await probe.press_key(KEY_ENTER, 4)
        else:
            await probe.frames(3)
    var after_open: Dictionary = probe.state()
    probe.check(after_open.get("caravan", {}).get("visible", false),
        "Native Main opened Caravan via Map26 start (map=%s focused=%s wait=%s failure=%s)" % [
            str(after_open.get("map")), str(after_open.get("focused")), str(after_open.get("wait")), str(after_open.get("failure"))])
    for target in [Vector2i(1600, 900), Vector2i(1920, 1080), Vector2i(2560, 1440)]:
        probe.root.size = target
        await probe.frames(8)
        var actual_client := DisplayServer.window_get_size(probe.root.get_window_id())
        var vp: Rect2 = probe.root.get_visible_rect()
        var expected_vp := Vector2(1920, 1080) if actual_client.x < 1920 or actual_client.y < 1080 else Vector2(actual_client)
        var expected_scale := minf(vp.size.x / 1920.0, vp.size.y / 1080.0) if (vp.size.x > 1920.0 and vp.size.y > 1080.0) else 1.0
        var ui_vp := Rect2(Vector2.ZERO, vp.size / expected_scale)
        var area_width := minf(1920.0, ui_vp.size.x)
        var expected_area := Rect2((ui_vp.size.x - area_width) / 2.0, 0.0, area_width, ui_vp.size.y)
        var host_layer := host.get_node("HostUi") as CanvasLayer
        probe.check(host_layer != null and host_layer.scale.is_equal_approx(Vector2(expected_scale, expected_scale)),
            "Native Main HostUi CanvasLayer scale %s matches %.4f" % [str(host_layer.scale), expected_scale])
        var expected_oversampling := expected_scale if expected_scale > 1.001 else 0.0
        probe.check(is_equal_approx(probe.root.oversampling_override, expected_oversampling),
            "Native Main oversampling_override %.4f matches %.4f" % [probe.root.oversampling_override, expected_oversampling])
        var action_bar := host.find_child("ActionHintBar", true, false) as Control
        var menu_btn := host.find_child("SystemMenuEntry", true, false) as Control
        probe.check(vp.size.is_equal_approx(expected_vp), "Native Main world viewport %s matches %s" % [str(vp.size), str(expected_vp)])
        var reservation := Rect2()
        if action_bar != null and action_bar.is_visible_in_tree():
            reservation = action_bar.get_global_rect()
            probe.check(is_equal_approx(reservation.end.y, expected_area.end.y - 26.0),
                "Native Main ActionHintBar bottom %.1f == %.1f" % [reservation.end.y, expected_area.end.y - 26.0])
        if menu_btn != null and menu_btn.is_visible_in_tree():
            probe.check(reservation.grow(1.0).encloses(menu_btn.get_global_rect()),
                "Native Main bottom SystemMenuEntry inside ActionHintBar")
            probe.check(menu_btn.get_theme_stylebox("hover") != menu_btn.get_theme_stylebox("normal"),
                "Bottom-bar SystemMenuEntry retains hover highlight")
        var s: Dictionary = probe.state()
        var world_geom: Dictionary = s.worldGeometry
        probe.check(int(world_geom.cellSize) == 96 and Vector2(world_geom.cachedViewport.width, world_geom.cachedViewport.height).is_equal_approx(vp.size),
            "Native Main world retains 96px cells and full native viewport at " + str(actual_client))
        var page_rect: Rect2 = probe.dict_rect(s.caravan.menu.rect)
        probe.check(s.caravan.menu.commands.size() == 4 and s.caravan.menu.commands.all(func(c): return c.art.mounted),
            "Native Main Caravan root mounts all 4 original icons at " + str(actual_client))
        probe.check(page_rect.has_area() and ui_vp.grow(1.0).encloses(page_rect), "Native Main Caravan panel inside logical UI viewport at " + str(actual_client))
        if reservation.has_area() and page_rect.intersects(reservation):
            probe.layout_findings.append({
                "tag": "native-main-caravan-%dx%d" % [target.x, target.y],
                "panel": "CaravanRootPage",
                "panelRect": probe.box(page_rect),
                "menuReservation": probe.box(reservation),
                "intersection": probe.box(page_rect.intersection(reservation)),
                "owner": "accepted-contract",
            })
            if probe.strict_layout:
                probe.check(false, "Native Main Caravan panel clears Menu reservation at %s: %s vs %s" % [str(actual_client), str(page_rect), str(reservation)])
        probe.samples.append({
            "tag": "native-main-caravan-%dx%d" % [target.x, target.y],
            "requestedClient": [target.x, target.y],
            "actualClient": [actual_client.x, actual_client.y],
            "dpi": DisplayServer.screen_get_dpi(probe.root.current_screen),
            "windowPosition": [probe.root.position.x, probe.root.position.y],
            "viewport": probe.box(vp),
            "uiScale": snapped(expected_scale, 0.0001),
            "uiViewport": probe.box(ui_vp),
            "menuArea": probe.box(expected_area),
            "menuButton": probe.box(menu_btn.get_global_rect()) if menu_btn != null else null,
            "caravanPanel": probe.box(page_rect),
            "finalTransform": str(probe.root.get_final_transform()),
        })
    host.queue_free()
    await probe.frames(4)
