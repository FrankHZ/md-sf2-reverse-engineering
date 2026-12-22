extends SceneTree

# Bounded UI preview geometry, resize, language, Back and real-transaction verification
# for #2716 across Shop, Member, Prepare and Caravan in DesignPreview (and native Main check).

const NativeMainCheck := preload("res://probes/previews/ui_preview_native_main_check.gd")
const CAMPAIGN_LOAD_TIMEOUT_MS := 45_000
const BODY_SIZE := 36
const HINT_SIZE := 29
const SHOP_PHASE_MENU := 0
const SHOP_PHASE_STOCK := 1
const SHOP_PHASE_MEMBER := 2
const SHOP_PHASE_SLOT := 3
const SHOP_PHASE_CONFIRM := 4
const SHOP_PHASE_RESULT := 5
const CARAVAN_PHASE_MENU := 0
const CARAVAN_PHASE_MEMBER := 1
const CARAVAN_PHASE_RESULT := 4
const CARAVAN_PHASE_DEPOT_MENU := 5
const CARAVAN_PHASE_ITEM_MENU := 14
const CANVASES := [
    {"id": "1600x900", "target": Vector2i(1600, 900), "internal": Vector2i(1920, 1080)},
    {"id": "1920x1080", "target": Vector2i(1920, 1080), "internal": Vector2i(1920, 1080)},
    {"id": "3560x2089", "target": Vector2i(3560, 2089), "internal": Vector2i(3560, 2089)},
]

var report_path := OS.get_environment("SF2_UI_PREVIEW_REPORT")
var still_dir := OS.get_environment("SF2_PREVIEW_STILL_DIR")
var mode := OS.get_environment("SF2_UI_PREVIEW_MODE")
var strict_layout := OS.get_environment("SF2_UI_PREVIEW_STRICT_LAYOUT") == "1"
var failures: Array[String] = []
var layout_findings: Array[Dictionary] = []
var samples: Array = []
var save_load_checks: Array[Dictionary] = []
var stills: Array = []
var demo: Control = null
var host: Node = null
var view: Node = null


func _initialize() -> void:
    call_deferred("run")


func check(condition: bool, label: String) -> bool:
    if not condition: failures.append(label)
    return condition

func frames(count: int = 3) -> void:
    for _i in range(count): await process_frame

func box(r: Rect2) -> Dictionary:
    return {"x": snapped(r.position.x, 0.1), "y": snapped(r.position.y, 0.1), "width": snapped(r.size.x, 0.1), "height": snapped(r.size.y, 0.1)}

func dict_rect(d: Dictionary) -> Rect2:
    return Rect2(float(d.x), float(d.y), float(d.width), float(d.height))

func state() -> Dictionary:
    return {} if (view == null or not is_instance_valid(view)) else JSON.parse_string(view.call("ReadObservationJson"))

func preview_meta() -> Dictionary:
    return {} if (demo == null or not is_instance_valid(demo)) else JSON.parse_string(demo.call("ReadPreviewObservationJson"))


func shop_phase(s: Dictionary) -> int:
    var w = s.get("shop", {}).get("wait", null)
    return int(w.Phase) if w is Dictionary and w.has("Phase") else -1


func caravan_phase(s: Dictionary) -> int:
    var w = s.get("caravan", {}).get("wait", null)
    return int(w.Phase) if w is Dictionary and w.has("Phase") else -1


func actor_pack_count(s: Dictionary, index: int) -> int:
    # Read live authoritative Party.Actors SourceLoadout first; partyStatus.projection
    # stays frozen while FieldActions is open and refreshes when returning to Member.
    var party = s.get("party", [])
    if party is Array and index < party.size():
        var loadout = party[index].get("SourceLoadout", null)
        if loadout is Dictionary:
            var count := 0
            for word in loadout.get("Items", []):
                if (int(word) & 127) != 127:
                    count += 1
            return count
    var proj = s.get("partyStatus", {}).get("projection", null)
    if proj is Array and index < proj.size():
        var count := 0
        for slot in proj[index].get("Inventory", []):
            if slot is Dictionary and slot.get("Empty", true) == false:
                count += 1
        return count
    var admitted = s.get("admittedParty", null)
    if admitted is Dictionary:
        var encs = admitted.get("encounters", [])
        if encs is Array and encs.size() > 0:
            var deps = encs[0].get("deployments", [])
            if deps is Array and index < deps.size():
                var def_loadout = deps[index].get("definition", {}).get("sourceLoadout", null)
                if def_loadout is Dictionary:
                    var count := 0
                    for word in def_loadout.get("Items", []):
                        if (int(word) & 127) != 127:
                            count += 1
                    return count
    return -1


func press_key(code: Key, wait_frames: int = 4) -> void:
    for pressed in [true, false]:
        var e := InputEventKey.new()
        e.keycode = code
        e.physical_keycode = code
        e.pressed = pressed
        Input.parse_input_event(e)
        await frames(2)
    await frames(wait_frames)


func preview_window_point(ui_point: Vector2) -> Vector2:
    var picture := demo.get_node("ProductionPicture") as Control
    var meta := preview_meta()
    var ui_size := dict_rect(meta.uiViewport).size
    return root.get_stretch_transform() * picture.get_global_transform_with_canvas() * (ui_point * picture.size / ui_size)


func move_preview_point(ui_point: Vector2, ui_relative: Vector2 = Vector2.ZERO, wait_frames: int = 2) -> void:
    var at := preview_window_point(ui_point)
    var rel := at - preview_window_point(ui_point - ui_relative) if ui_relative != Vector2.ZERO else Vector2.ZERO
    var motion := InputEventMouseMotion.new()
    motion.position = at
    motion.global_position = at
    motion.relative = rel
    Input.parse_input_event(motion)
    await frames(wait_frames)


func click_preview_point(ui_point: Vector2) -> void:
    var at := preview_window_point(ui_point)
    var motion := InputEventMouseMotion.new()
    motion.position = at
    motion.global_position = at
    Input.parse_input_event(motion)
    await frames(2)
    for pressed in [true, false]:
        var b := InputEventMouseButton.new()
        b.button_index = MOUSE_BUTTON_LEFT
        b.position = at
        b.global_position = at
        b.pressed = pressed
        Input.parse_input_event(b)
        await frames(2)
    await frames(4)


# Keep the shared probe's original 60 Hz interaction budgets independent of render rate.
func wait_until(pred: Callable, label: String, ticks_at_60_hz: int = 360) -> bool:
    var deadline := Time.get_ticks_msec() + roundi(ticks_at_60_hz * 1000.0 / 60.0)
    while Time.get_ticks_msec() < deadline:
        if pred.call():
            return true
        await process_frame
    return check(false, "timeout waiting for " + label)


func select_campaign_scene(id: String, surface := "ExplorationSessionView") -> bool:
    var started := Time.get_ticks_msec()
    demo.call("SelectSceneById", id)
    # The previous host stays mounted during the asynchronous campaign read.
    var meta := preview_meta()
    var deadline := started + CAMPAIGN_LOAD_TIMEOUT_MS
    while meta.sceneLoading and Time.get_ticks_msec() < deadline:
        await process_frame
        meta = preview_meta()
    host = demo.get_node_or_null("ProductionViewport/GameRoot")
    var status := "%s after %d ms (scene=%s loading=%s ready=%s reads=%d assets=%s host=%s)" % [
        id, Time.get_ticks_msec() - started, meta.underlyingSceneId, meta.sceneLoading,
        meta.campaignPreloadReady, int(meta.campaignReadCount), meta.assetMode, host != null]
    if Time.get_ticks_msec() >= deadline:
        return check(false, "timeout loading " + status)
    if not meta.campaignPreloadReady or meta.underlyingSceneId != id or meta.assetMode != "campaign" or host == null:
        return check(false, "campaign load failed for " + status)
    print("Campaign scene mounted: ", status)
    var entry := host.find_child("SessionEntryView", true, false)
    if entry != null:
        var result: Dictionary = JSON.parse_string(entry.call("ReadEntryObservationJson"))
        if result.failure != null:
            return check(false, "session start failed (%s) for %s" % [result.failure.Code, status])
    return await wait_until(func():
        view = host.find_child(surface, true, false)
        return view != null and view.is_node_ready() and view.is_visible_in_tree(),
        "%s in %s" % [surface, id], 720)


func check_labels(surface: Node, label_prefix: String) -> Dictionary:
    var checked := 0
    var sizes: Array[int] = []
    var clipped: Array[String] = []
    for node in surface.find_children("*", "Label", true, false):
        var lbl := node as Label
        if not lbl.is_visible_in_tree() or lbl.text.strip_edges().is_empty():
            continue
        if lbl.text == "!" and not lbl.tooltip_text.is_empty():
            continue
        var font_size := lbl.get_theme_font_size("font_size")
        if not sizes.has(font_size):
            sizes.append(font_size)
        var hint := lbl.theme_type_variation == &"ReadingHint" or String(lbl.name) in ["Hint", "PartyHint", "ReadHint", "Instructions"]
        check(font_size == (HINT_SIZE if hint else BODY_SIZE),
            "%s role %s font=%d" % [label_prefix, String(lbl.name), font_size])
        var glyphs := Rect2()
        var glyph_count := 0
        for idx in lbl.text.length():
            var ch := lbl.get_character_bounds(idx)
            if ch.has_area():
                glyphs = ch if glyph_count == 0 else glyphs.merge(ch)
                glyph_count += 1
        var local_bounds := Rect2(Vector2.ZERO, lbl.size).grow(1.5)
        if glyph_count == 0 or not local_bounds.encloses(glyphs) or lbl.get_line_count() != lbl.get_visible_line_count():
            clipped.append("%s(%s in %s)" % [String(lbl.name), str(glyphs), str(lbl.size)])
        checked += 1
    check(checked >= 1, label_prefix + " sampled visible labels")
    check(clipped.is_empty(), label_prefix + " unclipped glyphs: " + ", ".join(clipped))
    return {"checked": checked, "sizes": sizes, "clipped": clipped}


func check_menu_area(meta: Dictionary, expected_internal: Vector2i, label: String) -> Rect2:
    var vp := dict_rect(meta.internalViewport)
    check(Vector2i(int(vp.size.x), int(vp.size.y)) == expected_internal,
        "%s internal viewport %s == %s" % [label, str(vp.size), str(expected_internal)])
    var expected_scale := minf(vp.size.x / 1920.0, vp.size.y / 1080.0) if (vp.size.x > 1920.0 and vp.size.y > 1080.0) else 1.0
    var actual_scale := float(meta.uiScale)
    check(is_equal_approx(actual_scale, expected_scale),
        "%s decoupled uiScale %.4f == %.4f" % [label, actual_scale, expected_scale])
    var ui_vp := dict_rect(meta.uiViewport)
    check(ui_vp.size.is_equal_approx(vp.size / expected_scale),
        "%s logical uiViewport %s == %s" % [label, str(ui_vp.size), str(vp.size / expected_scale)])
    var expected_area_width := minf(1920.0, ui_vp.size.x)
    var expected_area := Rect2((ui_vp.size.x - expected_area_width) / 2.0, 0.0, expected_area_width, ui_vp.size.y)
    var actual_area := dict_rect(meta.menuArea)
    check(actual_area.is_equal_approx(expected_area), label + " horizontal-capped logical MenuArea contract")
    var expected_oversampling := expected_scale if expected_scale > 1.001 else 0.0
    var sub_vp := host.get_viewport()
    check(is_equal_approx(sub_vp.oversampling_override, expected_oversampling),
        "%s font oversampling_override %.4f == %.4f" % [label, sub_vp.oversampling_override, expected_oversampling])
    var toolbar := demo.get_node_or_null("PreviewToolbar") as Control
    if toolbar != null:
        check(is_equal_approx(toolbar.size.y, 88.0), "%s PreviewToolbar height %.1f == 88.0" % [label, toolbar.size.y])
    var action_bar := host.find_child("ActionHintBar", true, false) as Control
    var menu_btn := host.find_child("SystemMenuEntry", true, false) as Control
    if action_bar != null and action_bar.is_visible_in_tree():
        var bar_rect := action_bar.get_global_rect()
        check(is_equal_approx(bar_rect.end.y, ui_vp.size.y - 26.0),
            "%s ActionHintBar bottom %.1f == %.1f" % [label, bar_rect.end.y, ui_vp.size.y - 26.0])
        if menu_btn != null and menu_btn.is_visible_in_tree():
            var expected_btn := dict_rect(meta.menuButton)
            check(menu_btn.get_global_rect().is_equal_approx(expected_btn) and bar_rect.grow(1.0).encloses(expected_btn),
                "%s bottom Menu entry %s inside ActionHintBar %s" % [label, str(menu_btn.get_global_rect()), str(bar_rect)])
        return bar_rect
    return dict_rect(meta.menuReservation)


func capture_still(name_tag: String) -> void:
    if still_dir.is_empty():
        return
    DirAccess.make_dir_recursive_absolute(still_dir)
    var path := still_dir.path_join(name_tag + ".png")
    var result: String = demo.call("CapturePreviewStill", path)
    if check(result == "ok", "capture preview still " + name_tag + ": " + result):
        stills.append(path)


func measure_surface(tag: String, surface_name: String, expected_internal: Vector2i, panel_rects: Array, avoid_menu := true) -> void:
    var meta := preview_meta()
    var ui_vp := dict_rect(meta.uiViewport)
    var reservation := check_menu_area(meta, expected_internal, tag)
    var surface := view.find_child(surface_name, true, false)
    check(surface != null and surface.is_visible_in_tree(), tag + " visible " + surface_name)
    if surface == null:
        return
    var label_stats := check_labels(surface, tag)
    var measured_boxes: Array = []
    for item in panel_rects:
        var r: Rect2 = item.rect
        measured_boxes.append({"name": item.name, "rect": box(r)})
        check(ui_vp.grow(1.0).encloses(r), "%s %s inside logical uiViewport %s" % [tag, item.name, str(r)])
        if avoid_menu and item.get("clearMenu", true):
            var overlaps_menu := r.intersects(reservation)
            if overlaps_menu:
                var finding := {
                    "tag": tag,
                    "panel": item.name,
                    "panelRect": box(r),
                    "menuReservation": box(reservation),
                    "intersection": box(r.intersection(reservation)),
                    "owner": item.get("overlapOwner", "accepted-contract"),
                }
                layout_findings.append(finding)
                if item.get("strictClearMenu", true) or strict_layout:
                    check(false, "%s %s clears Menu reservation %s vs %s" % [tag, item.name, str(r), str(reservation)])
    samples.append({
        "tag": tag,
        "targetClient": meta.targetClient,
        "hostClient": meta.hostClient,
        "internalViewport": meta.internalViewport,
        "uiScale": snapped(float(meta.uiScale), 0.0001),
        "uiViewport": meta.uiViewport,
        "pictureBounds": meta.pictureBounds,
        "displayScale": snapped(float(meta.displayScale), 0.0001),
        "menuArea": meta.menuArea,
        "menuReservation": meta.menuReservation,
        "language": meta.language,
        "caravanMode": meta.caravanMode,
        "panels": measured_boxes,
        "labels": label_stats,
    })


func set_language(lang: String) -> void:
    if preview_meta().language != lang:
        await press_key(KEY_L, 6)
        await wait_until(func(): return preview_meta().language == lang, "switch language to " + lang, 120)


func switch_canvas(preset: Dictionary) -> void:
    demo.call("SetPreviewCanvas", preset.target.x, preset.target.y)
    await frames(8)


func check_save_load(shop_open: bool) -> void:
    var menu := host.find_child("SystemMenuView", true, false)
    if not check(menu != null and menu.is_visible_in_tree(), "System Menu visible during Save/Load check"):
        return
    var save := menu.find_child("SystemSave", true, false) as Button
    var load_button := menu.find_child("SystemLoad", true, false) as Button
    var notice := menu.find_child("SystemMenuNotice", true, false) as Label
    var reading := menu.find_child("SystemMenuReading", true, false) as ScrollContainer
    if not check(reading != null, "System Menu reading area mounted"):
        return
    # The English busy reason wraps below the initial scroll viewport.
    if shop_open and reading.get_v_scroll_bar().visible:
        await press_key(KEY_RIGHT)
        await press_key(KEY_RIGHT)
    var persistence: Dictionary = JSON.parse_string(host.call("ReadPersistenceObservationJson"))
    var context := "Shop F10" if shop_open else "settled field"
    var expected_error = "field-snapshot-busy" if shop_open else null
    check(persistence.availability.Allowed == (not shop_open) and persistence.availability.Error == expected_error,
        "%s save offer expected %s, got %s" % [context, expected_error, persistence.availability.Error])
    if not check(save != null and load_button != null and notice != null, context + " Save/Load controls mounted"):
        return
    check(save.is_visible_in_tree() and load_button.is_visible_in_tree() and
        save.disabled == shop_open and load_button.disabled == shop_open,
        "%s Save/Load disabled=%s/%s" % [context, save.disabled, load_button.disabled])
    var busy := tr("save.error.busy")
    var expected := tr("system.save-load-notice").format([busy])
    var other := [tr("system.settings-reason"), tr("system.new-reason"), tr("system.settings-new-reason"), tr("system.no-pad")]
    var reasons: Array[String] = []
    for line in notice.text.split("\n", false):
        if not other.has(line):
            reasons.append(line)
    check(not busy in save.text and not busy in load_button.text and
        notice.is_visible_in_tree() == (not notice.text.is_empty()) and
        (reasons == [expected] if shop_open else reasons.is_empty()),
        "%s expected %d Save/Load refusals, got %s" % [context, int(shop_open), reasons])
    if notice.is_visible_in_tree():
        check(reading.get_global_rect().grow(1).encloses(notice.get_global_rect()) and
            notice.get_line_count() == notice.get_visible_line_count() and (shop_open or notice.get_line_count() <= 2),
            context + " System Menu notice fits")
    save_load_checks.append({"caller": context, "language": preview_meta().language,
        "error": persistence.availability.Error, "saveDisabled": save.disabled,
        "loadDisabled": load_button.disabled, "noticeVisible": notice.is_visible_in_tree(), "reasons": reasons.size()})


func test_shop_preview() -> void:
    if not await wait_until(func(): return state().get("shop", {}).get("visible", false), "Shop menu open", 600):
        return
    var meta := preview_meta()
    check(int(meta.sceneCount) == 29 and meta.assetMode == "campaign",
        "Shop runs on 29-scene dropdown with campaign assets (count=%s mode=%s)" % [str(meta.sceneCount), str(meta.assetMode)])
    for lang in ["zh-CN", "en"]:
        await set_language(lang)
        for preset in CANVASES:
            await switch_canvas(preset)
            var s := state()
            var shop_rect := dict_rect(s.shop.services.rect)
            check(s.shop.services.get("centered", false) == false, "Shop root stays corner-docked (%s-%s)" % [lang, preset.id])
            measure_surface("shop-root-%s-%s" % [lang, preset.id], "ShopService", preset.internal,
                [{"name": "ShopRootMenu", "rect": shop_rect}])
            if lang == "zh-CN" and preset.id in ["1920x1080", "3560x2089"]:
                capture_still("shop-root-%s-%s" % [lang, preset.id])

    # Open Buy stock, test live resize while open, test Back preserving focus, then perform one real Buy!
    await set_language("zh-CN")
    await switch_canvas(CANVASES[1])
    var before_state := state()
    var gold_before := int(before_state.gold)
    var pack_before := actor_pack_count(before_state, 0)
    await press_key(KEY_ENTER, 6)
    if not await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_STOCK, "Shop Buy stock open"):
        return
    var stock_first: Dictionary = state().shop
    check(stock_first.page.get("centered", false) == true and not stock_first.pack.visible and stock_first.page.detailRect != null,
        "Shop Stock uses centered workspace with item showcase and no duplicate pack")
    measure_surface("shop-stock-1920x1080", "ShopService", CANVASES[1].internal,
        [{"name": "ShopStockPage", "rect": dict_rect(stock_first.page.rect)}])
    await switch_canvas(CANVASES[2])
    var stock_4k: Dictionary = state().shop
    check(shop_phase(state()) == SHOP_PHASE_STOCK and int(stock_4k.index) == int(stock_first.index),
        "Shop Stock preserves phase/selection across live resize")
    measure_surface("shop-stock-3560x2089", "ShopService", CANVASES[2].internal,
        [{"name": "ShopStockPage", "rect": dict_rect(stock_4k.page.rect)}])
    capture_still("shop-stock-zh-3560x2089")
    # Test pointer hit inside DesignPreview dynamic transform on first visible stock row
    var first_row := dict_rect(stock_4k.page.rows[0].rect)
    await click_preview_point(first_row.get_center())
    if await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_MEMBER, "Pointer click advances Shop Stock to Member"):
        await press_key(KEY_ESCAPE, 6)
        check(shop_phase(state()) == SHOP_PHASE_STOCK, "Back from Shop Member returns to Stock")
    await press_key(KEY_ESCAPE, 6)
    check(shop_phase(state()) == SHOP_PHASE_MENU and int(state().shop.index) == 0,
        "Back from Shop Stock restores Buy focus on Shop Menu")
    # Real transactions: when starting at 0 gold (New Game Granseal), Sell Bowie's Wooden Sword (+15G) first,
    # then Buy Medical Herb (-10G) to verify both real Sell and real Buy mutations end-to-end!
    await switch_canvas(CANVASES[1])
    if gold_before < 10:
        await press_key(KEY_DOWN, 4) # Sell (index 1)
        await press_key(KEY_ENTER, 6) # Sell -> Member
        await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_MEMBER, "Shop Member for Sell")
        await press_key(KEY_ENTER, 6) # Member[0] -> Slot
        await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_SLOT, "Shop Slot for Sell")
        var sell_slot: Dictionary = state().shop
        check(sell_slot.page.get("centered", false) == true and not sell_slot.pack.visible and sell_slot.page.description.visible,
            "Shop Sell Slot hides duplicate pack and shows centered item showcase")
        await press_key(KEY_ENTER, 6) # Slot[0] -> Confirm
        if await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_CONFIRM, "Shop Sell Confirm reached"):
            await press_key(KEY_ENTER, 6) # Confirm sale
            await wait_until(func(): return int(state().gold) > gold_before, "Shop Sell increased gold")
            var after_sell := state()
            check(int(after_sell.gold) > gold_before and actor_pack_count(after_sell, 0) == pack_before - 1,
                "Real Shop Sell updated gold (%d->%d) and inventory (%d->%d)" % [gold_before, int(after_sell.gold), pack_before, actor_pack_count(after_sell, 0)])
            if shop_phase(after_sell) == SHOP_PHASE_RESULT:
                await press_key(KEY_ENTER, 6)
            # Return from Sell back to Shop Menu and move cursor to Buy (index 0)
            for _step in range(4):
                if shop_phase(state()) == SHOP_PHASE_MENU:
                    break
                await press_key(KEY_ESCAPE, 6)
            await press_key(KEY_UP, 4) # Buy (index 0)
        gold_before = int(state().gold)
        pack_before = actor_pack_count(state(), 0)

    await press_key(KEY_ENTER, 6) # Buy -> Stock
    await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_STOCK, "Shop Stock for Buy")
    await press_key(KEY_ENTER, 6) # Stock[0] -> Member
    await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_MEMBER, "Shop Member for Buy")
    await press_key(KEY_ENTER, 6) # Member[0] -> Confirm
    if await wait_until(func(): return shop_phase(state()) == SHOP_PHASE_CONFIRM, "Shop Buy Confirm reached"):
        await press_key(KEY_ENTER, 6) # Confirm purchase
        await wait_until(func(): return int(state().gold) < gold_before, "Shop Buy decreased gold")
        var after_buy := state()
        var gold_after_buy := int(after_buy.gold)
        var pack_after := actor_pack_count(after_buy, 0)
        check(gold_after_buy < gold_before and pack_after > pack_before,
            "Real Shop Buy updated gold (%d->%d) and inventory (%d->%d)" % [gold_before, gold_after_buy, pack_before, pack_after])
        # Acknowledge Result so Shop stays active in Stock/Menu, then test F10 overlay + Esc restore
        if shop_phase(after_buy) == SHOP_PHASE_RESULT:
            await press_key(KEY_ENTER, 6)
        await press_key(KEY_F10, 6)
        if await wait_until(func():
            var g := demo.get_node_or_null("ProductionViewport/GameRoot")
            if g == null or not is_instance_valid(g): return false
            var sm := g.find_child("SystemMenuView", true, false)
            return sm != null and is_instance_valid(sm) and sm.is_visible_in_tree(), "F10 System Menu overlay over Shop", 240):
            var overlay_meta := preview_meta()
            check(overlay_meta.sceneId == "system" and overlay_meta.underlyingSceneId == "shop",
                "F10 overlay displays system while preserving underlying shop (%s / %s)" % [
                    str(overlay_meta.sceneId), str(overlay_meta.underlyingSceneId)])
            await check_save_load(true)
            await set_language("en")
            await check_save_load(true)
            await set_language("zh-CN")
            await press_key(KEY_ESCAPE, 6)
            await wait_until(func(): return not preview_meta().get("systemMenuVisible", false), "Esc closes F10 overlay", 240)
            check(preview_meta().sceneId == "shop",
                "Esc restores Shop selector after closing F10 overlay (got: %s)" % str(preview_meta().sceneId))

        # Shared-session switch directly from open Shop (with Granseal shopkeeper farewell) -> Members -> Field
        var shop_host_id := host.get_instance_id()
        demo.call("SelectSceneById", "members")
        if await wait_until(func(): return state().get("partyStatus", {}).get("visible", false),
            "Shop -> Members shared-session switch clears farewell and opens PartyStatus", 480):
            var shared_members := state()
            check(demo.get_node("ProductionViewport/GameRoot").get_instance_id() == shop_host_id,
                "Shop -> Members reused the live GameRoot session")
            check(int(shared_members.gold) == gold_after_buy and actor_pack_count(shared_members, 0) == pack_after,
                "Shop purchase persisted in shared Members view (gold=%d/%d pack=%d/%d)" % [
                    int(shared_members.gold), gold_after_buy, actor_pack_count(shared_members, 0), pack_after])
            demo.call("SelectSceneById", "field")
            if await wait_until(func(): return state().get("fieldMenu", {}).get("visible", false),
                "Members -> Field shared-session switch opens FieldMenu", 360):
                check(demo.get_node("ProductionViewport/GameRoot").get_instance_id() == shop_host_id,
                    "Members -> Field reused the same live GameRoot session")
                var field_cmds: Array = state().fieldMenu.menu.commands
                check(field_cmds.size() == 5 and field_cmds[4].id == "Depot" and field_cmds[4].art.mounted and str(field_cmds[4].art.resource).begins_with("caravan-menu.depot.") and field_cmds[4].art.width == 24 and field_cmds[4].art.height == 24 and field_cmds[4].art.scale == 3,
                    "Adventure menu mounts real 24x24 original ROM icon on Depot row")
                capture_still("field-menu-zh-1920x1080")
            # Switching from PartyMenuOpen (FieldMenu / Members) -> System Menu must show SystemMenuView
            if await select_campaign_scene("system", "SystemMenuView"):
                check(preview_meta().sceneId == "system" and preview_meta().sample == "Default",
                    "FieldMenu -> System Menu synced toolbar state (%s / %s)" % [
                        str(preview_meta().sceneId), str(preview_meta().sample)])
                var sm_window := host.find_child("SystemMenuWindow", true, false) as Control
                var sm_reading := host.find_child("SystemMenuReading", true, false) as ScrollContainer
                var sm_bar := host.find_child("ActionHintBar", true, false) as Control
                check(host.find_child("SystemMenuHint", true, false) == null,
                    "System Menu retired internal SystemMenuHint")
                check(sm_window != null and is_equal_approx(sm_window.size.x, 960.0) and sm_window.size.y <= 880.0,
                    "SystemMenuWindow uses 960px width and content-fitted height (got %s)" % str(sm_window.size if sm_window != null else Vector2.ZERO))
                check(sm_reading != null and not sm_reading.get_v_scroll_bar().visible,
                    "Normal System Menu fits without a scrollbar")
                check(sm_bar != null and sm_bar.is_visible_in_tree() and sm_window != null and not sm_window.get_global_rect().intersects(sm_bar.get_global_rect()),
                    "System Menu takes over ActionHintBar without overlapping modal window")
                await check_save_load(false)
                capture_still("system-menu-zh-1920x1080")
                await set_language("en")
                await check_save_load(false)
                await set_language("zh-CN")


func test_member_and_prepare_preview() -> void:
    # Prepare scene auto-opens FieldActions directly; Esc returns cleanly to Member.
    if not await select_campaign_scene("prepare"):
        return
    if not await wait_until(func(): return state().get("partyStatus", {}).get("preparation", {}).get("visible", false), "Prepare auto-opened", 600):
        return
    check(preview_meta().assetMode == "campaign", "Prepare uses real campaign assets")
    await set_language("zh-CN")
    await switch_canvas(CANVASES[2])
    var prep_state: Dictionary = state().partyStatus.preparation
    check(prep_state.stage == "actions" and prep_state.commands.get("centered", false) == true and prep_state.pack.get("centered", false) == true,
        "Prepare uses centered two-column workspace across live resize (stage=%s)" % str(prep_state.stage))
    var panels: Array = [{"name": "PrepareCommands", "rect": dict_rect(prep_state.commands.rect)}]
    if prep_state.pack.visible:
        panels.append({"name": "PreparePack", "rect": dict_rect(prep_state.pack.rect)})
        check(not dict_rect(prep_state.commands.rect).intersects(dict_rect(prep_state.pack.rect)), "Prepare commands and pack do not overlap")
    measure_surface("prepare-3560x2089", "FieldActions", CANVASES[2].internal, panels)
    capture_still("prepare-zh-3560x2089")
    # Back returns to Member with same member index
    await press_key(KEY_ESCAPE, 6)
    var after_back := state()
    check(not after_back.partyStatus.preparation.visible and after_back.partyStatus.visible and int(after_back.partyStatus.index) == 0,
        "Back from Prepare restores Member focus")

    for lang in ["zh-CN", "en"]:
        await set_language(lang)
        for preset in CANVASES:
            await switch_canvas(preset)
            var sheet := view.find_child("MemberLayer", true, false) as Control
            var footer := sheet.find_child("PartyFooter", true, false) as Control
            var hint := sheet.find_child("PartyHint", true, false) as Control
            var prepare_btn := sheet.find_child("Prepare", true, false) as Control
            var close_btn := sheet.find_child("Close", true, false) as Control
            check(footer.get_global_rect().encloses(prepare_btn.get_global_rect())
                and footer.get_global_rect().encloses(close_btn.get_global_rect())
                and not hint.get_global_rect().intersects(prepare_btn.get_global_rect())
                and not prepare_btn.get_global_rect().intersects(close_btn.get_global_rect()),
                "member-%s-%s footer non-overlap and containment" % [lang, preset.id])
            measure_surface("member-%s-%s" % [lang, preset.id], "PartyStatus", preset.internal,
                [{"name": "PartyFooter", "rect": footer.get_global_rect(), "clearMenu": false}], false)
            if lang == "zh-CN" and preset.id in ["1920x1080", "3560x2089"]:
                capture_still("member-%s-%s" % [lang, preset.id])

    # #2786: Member roster stays click-to-select while highlighting the hovered portrait/row.
    var mstate: Dictionary = state().partyStatus
    if mstate.rows.size() > 1:
        var row0_pt := dict_rect(mstate.rows[0].rect).get_center()
        var row1_pt := dict_rect(mstate.rows[1].rect).get_center()
        await move_preview_point(row1_pt, Vector2(1, 0))
        var hovered_state: Dictionary = state().partyStatus
        var row1_node := view.find_child("Member1", true, false) as Control
        var hover_surf := row1_node.find_child("HoverSurface", true, false) as Control if row1_node != null else null
        var portrait_hov := row1_node.find_child("PortraitHover", true, false) as Control if row1_node != null else null
        check(int(hovered_state.index) == 0 and hovered_state.rows[1].hovered == true and hovered_state.rows[0].hovered == false
            and hover_surf != null and hover_surf.visible and portrait_hov != null and portrait_hov.visible,
            "Member roster highlights hovered portrait/row without changing selection")
        await move_preview_point(Vector2(20, 20), Vector2(-10, -10))
        var cleared_state: Dictionary = state().partyStatus
        check(cleared_state.rows[1].hovered == false and hover_surf != null and not hover_surf.visible
            and portrait_hov != null and not portrait_hov.visible,
            "Member roster clears portrait hover highlight when pointer leaves")
        await click_preview_point(row1_pt)
        check(int(state().partyStatus.index) == 1, "Clicking hovered member portrait switches selection")
        await click_preview_point(row0_pt)
        check(int(state().partyStatus.index) == 0, "Clicking Member0 restores initial member selection")

    # Re-open Prepare -> Give (index 1) -> Slot 0 -> Target 1 (second member) -> Confirm
    await set_language("zh-CN")
    await switch_canvas(CANVASES[1])
    var before_prepare := state()
    var donor_before := actor_pack_count(before_prepare, 0)
    var recipient_before := actor_pack_count(before_prepare, 1)
    await press_key(KEY_ENTER, 6) # Prepare (actions)
    await wait_until(func(): return state().partyStatus.preparation.stage == "actions", "Prepare actions stage")
    await press_key(KEY_DOWN, 4)  # Give (index 1)
    await press_key(KEY_ENTER, 6) # give-item
    await wait_until(func(): return state().partyStatus.preparation.stage == "give-item", "Prepare give-item stage")
    var prep_give: Dictionary = state().partyStatus.preparation
    check(prep_give.page.get("centered", false) == true and not prep_give.pack.visible and prep_give.page.description.visible,
        "Prepare give-item hides duplicate pack and shows centered item showcase")
    await press_key(KEY_ENTER, 6) # Slot 0 -> give-target
    await wait_until(func(): return state().partyStatus.preparation.stage == "give-target", "Prepare give-target stage")
    await press_key(KEY_DOWN, 4)  # Second member (index 1)
    await press_key(KEY_ENTER, 6) # confirm
    await wait_until(func(): return state().partyStatus.preparation.stage == "confirm", "Prepare confirm stage")
    await press_key(KEY_ENTER, 6) # execute FieldGive -> result
    await wait_until(func(): return state().partyStatus.preparation.stage == "result", "Prepare result stage")
    var after_give := state()
    var donor_after := actor_pack_count(after_give, 0)
    var recipient_after := actor_pack_count(after_give, 1)
    check(donor_after == donor_before - 1 and recipient_after == recipient_before + 1,
        "Real Prepare Give transferred item (%d->%d, %d->%d)" % [donor_before, donor_after, recipient_before, recipient_after])
    # Dismiss result and return to Member; transfer must persist after closing Prepare
    await press_key(KEY_ENTER, 6)
    await press_key(KEY_ESCAPE, 6)
    var after_close := state()
    check(after_close.partyStatus.visible and not after_close.partyStatus.preparation.visible
        and actor_pack_count(after_close, 0) == donor_after and actor_pack_count(after_close, 1) == recipient_after,
        "Prepare Give persists after returning to Member")


func test_caravan_preview() -> void:
    # Caravan scene auto-enters CaravanServiceView directly on Map26!
    if not await select_campaign_scene("caravan"):
        return
    if not await wait_until(func(): return state().get("caravan", {}).get("visible", false), "CaravanService auto-opened", 600):
        return
    var meta := preview_meta()
    check(meta.caravanMode == "campaign-selection" and meta.assetMode == "campaign",
        "Caravan uses registered campaign selection (got: %s / %s)" % [str(meta.caravanMode), str(meta.assetMode)])
    check(state().map == "map-26", "Caravan settled on Map26 (got: %s)" % str(state().map))

    for lang in ["zh-CN", "en"]:
        await set_language(lang)
        for preset in CANVASES:
            await switch_canvas(preset)
            var s := state()
            var root_menu: Dictionary = s.caravan.menu
            var menu_rect := dict_rect(root_menu.rect)
            check(root_menu.visible and root_menu.get("centered", false) == false,
                "Caravan root stays corner-docked FieldServiceMenu (%s-%s)" % [lang, preset.id])
            var root_cmds: Array = root_menu.commands
            var root_icons_ok := root_cmds.size() == 4
            for c in root_cmds:
                if not (c.art.mounted and str(c.art.resource).begins_with("caravan-menu.") and c.art.width == 24 and c.art.height == 24 and c.art.scale == 3):
                    root_icons_ok = false
            check(root_icons_ok,
                "Caravan root mounts all 4 original 24x24 ROM icons (%s-%s)" % [lang, preset.id])
            measure_surface("caravan-root-%s-%s" % [lang, preset.id], "CaravanService", preset.internal,
                [{"name": "CaravanRootMenu", "rect": menu_rect}])
            if lang == "zh-CN" and preset.id in ["1920x1080", "3560x2089"]:
                capture_still("caravan-root-%s-%s" % [lang, preset.id])

    # Capture full window still (including new SceneSelect + CanvasSize toolbar) for visual check
    if not still_dir.is_empty():
        await set_language("zh-CN")
        await switch_canvas(CANVASES[1])
        await frames(4)
        var win_img := root.get_texture().get_image()
        if win_img != null and not win_img.is_empty():
            var bar_path := still_dir.path_join("toolbar-caravan-1600x900.png")
            if win_img.save_png(bar_path) == OK:
                stills.append(bar_path)

    # Verify Depot submenu mounts all 4 original 24x24 ROM icons in centered single-column FieldServiceMenu,
    # then verify nested Back (Item -> root restores focus index 2) and real Join transfer (Peter from reserve -> active!)
    await set_language("zh-CN")
    await switch_canvas(CANVASES[1])
    var before_join := state()
    var flags_before: Array = before_join.flags.duplicate()
    var active_before: int = before_join.partyLists.Active.size()
    await press_key(KEY_DOWN, 4) # Depot (1)
    await press_key(KEY_ENTER, 6) # Open Depot submenu
    check(caravan_phase(state()) == CARAVAN_PHASE_DEPOT_MENU, "Caravan Depot submenu opened at 1920x1080")
    var depot_menu: Dictionary = state().caravan.menu
    check(depot_menu.visible and depot_menu.get("centered", false) == true and depot_menu.get("singleColumn", false) == true,
        "Caravan Depot submenu uses centered single-column FieldServiceMenu")
    var depot_icons_ok: bool = depot_menu.commands.size() == 4
    for c in depot_menu.commands:
        if not (c.art.mounted and str(c.art.resource).begins_with("depot-menu.") and c.art.width == 24 and c.art.height == 24 and c.art.scale == 3):
            depot_icons_ok = false
    check(depot_icons_ok, "Caravan Depot submenu mounts all 4 original 24x24 ROM icons")
    measure_surface("caravan-depot-1920x1080", "CaravanService", CANVASES[1].internal,
        [{"name": "CaravanDepotMenu", "rect": dict_rect(depot_menu.rect)}])
    capture_still("caravan-depot-zh-1920x1080")
    await press_key(KEY_ESCAPE, 6)
    check(caravan_phase(state()) == CARAVAN_PHASE_MENU and int(state().caravan.index) == 1,
        "Back from Depot restores Caravan root focus on Depot (index 1)")
    await switch_canvas(CANVASES[2])
    await press_key(KEY_DOWN, 4) # Item (2)
    await press_key(KEY_ENTER, 6) # Open Item submenu
    check(caravan_phase(state()) == CARAVAN_PHASE_ITEM_MENU, "Caravan Item submenu opened at 3560x2089")
    await switch_canvas(CANVASES[1])
    check(caravan_phase(state()) == CARAVAN_PHASE_ITEM_MENU, "Caravan Item submenu preserved across live resize to 1920x1080")
    var item_menu: Dictionary = state().caravan.menu
    var item_icons_ok: bool = item_menu.commands.size() == 4
    for c in item_menu.commands:
        if not (c.art.mounted and str(c.art.resource).begins_with("item-menu.")):
            item_icons_ok = false
    check(item_menu.visible and item_menu.get("centered", false) == true and item_menu.get("singleColumn", false) == true and item_icons_ok,
        "Caravan Item submenu mounts all 4 item-menu icons in centered single-column FieldServiceMenu")
    measure_surface("caravan-item-1920x1080", "CaravanService", CANVASES[1].internal,
        [{"name": "CaravanItemMenu", "rect": dict_rect(item_menu.rect)}])
    capture_still("caravan-item-zh-1920x1080")
    await press_key(KEY_ESCAPE, 6)
    check(caravan_phase(state()) == CARAVAN_PHASE_MENU and int(state().caravan.index) == 2,
        "Nested Back restores Caravan root focus on Item (index 2)")
    # Move back to Join (index 0) and recruit reserve member Peter (flag 7 -> active flag 39)
    await press_key(KEY_UP, 4)
    await press_key(KEY_UP, 4)
    await press_key(KEY_ENTER, 6) # Join member list
    if await wait_until(func(): return caravan_phase(state()) == CARAVAN_PHASE_MEMBER, "Caravan Join member list"):
        var join_c: Dictionary = state().caravan
        check(join_c.page.get("centered", false) == true and join_c.pack.visible and join_c.pack.get("centered", false) == true,
            "Caravan Join uses centered two-column workspace with member pack")
        measure_surface("caravan-join-1920x1080", "CaravanService", CANVASES[1].internal,
            [{"name": "CaravanJoinPage", "rect": dict_rect(join_c.page.rect)}, {"name": "CaravanJoinPack", "rect": dict_rect(join_c.pack.rect)}])
        capture_still("caravan-join-zh-1920x1080")
        await press_key(KEY_ENTER, 6) # Recruit reserve member
        await wait_until(func(): return state().flags != flags_before, "Caravan Join updated live active party flags")
        var after_join := state()
        var active_after: int = after_join.partyLists.Active.size()
        check(after_join.flags != flags_before and active_after == active_before + 1,
            "Real Caravan Join transferred reserve member into active party (%d->%d)" % [active_before, active_after])
    # Exit Caravan back to settled Map26 field
    for _i in range(40):
        var s := state()
        if s.get("canWaitAtInput", false) and not s.get("caravan", {}).get("visible", false):
            break
        if s.get("canWaitForText", false) or s.get("wait") == "FieldTextWait":
            await press_key(KEY_ENTER, 4)
        elif s.get("caravan", {}).get("visible", false):
            await press_key(KEY_ESCAPE, 4)
        else:
            await frames(2)
    check(state().get("canWaitAtInput", false) and not state().get("caravan", {}).get("visible", false),
        "Caravan exit restores settled Map26 exploration")

    # Verify ActionHintBar stays fixed near the bottom (~90% top edge) at 3560x2089 during idle, movement, and 3 paradigms.
    await switch_canvas(CANVASES[2])
    var field_meta := preview_meta()
    var ui_h := dict_rect(field_meta.uiViewport).size.y
    var action_bar := host.find_child("ActionHintBar", true, false) as Control
    check(action_bar != null and action_bar.is_visible_in_tree(), "Map26 field ActionHintBar visible at 3560x2089")
    if action_bar != null:
        var idle_rect := action_bar.get_global_rect()
        check(is_equal_approx(idle_rect.end.y, ui_h - 26.0),
            "ActionHintBar idle bottom anchored to logical UI bottom (%.1f == %.1f)" % [idle_rect.end.y, ui_h - 26.0])
        var top_ratio := idle_rect.position.y / ui_h
        check(top_ratio >= 0.85 and top_ratio <= 0.94,
            "ActionHintBar top edge preserves ~9/10 proportion at near-4K (ratio=%.3f)" % top_ratio)
        for pair in [["keyboard-mouse", "WASD"], ["keyboard-only", "方向键"], ["pad", "摇杆/十字键"]]:
            demo.call("SetPreviewInputParadigm", pair[0]); await frames(4)
            var obs: Dictionary = JSON.parse_string(host.call("ReadSettingsHostObservationJson"))
            check(obs.hints.paradigm == pair[0] and pair[1] in str(obs.actionBar.summary),
                "ActionHintBar updates for paradigm %s (%s)" % [pair[0], str(obs.actionBar.summary)])
        demo.call("SetPreviewInputParadigm", "auto"); await frames(4)
        var down_press := InputEventKey.new()
        down_press.keycode = KEY_DOWN; down_press.physical_keycode = KEY_DOWN; down_press.pressed = true
        Input.parse_input_event(down_press)
        var max_bottom_drift := 0.0
        for _step_frame in range(18):
            await process_frame
            if action_bar.is_visible_in_tree():
                max_bottom_drift = maxf(max_bottom_drift, absf(action_bar.get_global_rect().end.y - idle_rect.end.y))
        var down_release := InputEventKey.new()
        down_release.keycode = KEY_DOWN; down_release.physical_keycode = KEY_DOWN; down_release.pressed = false
        Input.parse_input_event(down_release)
        await frames(6)
        check(max_bottom_drift <= 0.5,
            "ActionHintBar stays fixed vertically during near-4K movement (max drift=%.2f)" % max_bottom_drift)


func test_other_campaign_scenes() -> void:
    # Verify remaining real-asset scenes mount cleanly from the unified dropdown
    await set_language("zh-CN")
    await switch_canvas(CANVASES[1])

    # Real Map19 castle portrait Yes/No choice
    if await select_campaign_scene("dialogue-choice"):
        if await wait_until(func(): return state().get("wait") == "ChoiceWait", "Real Map19 dialogue ChoiceWait", 600):
            var s := state()
            check(preview_meta().assetMode == "campaign" and s.get("portraitWindow") == "OpenPortraitWindow",
                "Dialogue Yes/No mounts real castle portrait on Map19")
            capture_still("dialogue-choice-zh-1920x1080")

    # Real Map26 HQ Church auto-opened (also verify 21:9 ultrawide horizontal safe-zone capping!)
    if await select_campaign_scene("church"):
        if await wait_until(func(): return state().get("church", {}).get("visible", false), "Real Map26 Church auto-opened", 600):
            check(preview_meta().assetMode == "campaign" and state().map == "map-26", "Church mounts real Map26 HQ priest")
            capture_still("church-zh-1920x1080")
            demo.call("SetPreviewCanvas", 3440, 1440)
            await frames(6)
            var uw_meta := preview_meta()
            check_menu_area(uw_meta, Vector2i(3440, 1440), "church-ultrawide-3440x1440")
            await switch_canvas(CANVASES[1])

    # Real Battle01 Granseal Tower (via map-57, auto-skips opening pan to Turn 1 Movement)
    if not await select_campaign_scene("battle", "BattleSessionView"):
        return
    if await wait_until(func(): return state().get("menu", {}).get("visible", false),
        "Real Battle01 Turn 1 Movement ready", 720):
        await frames(8)
        var bv := view
        var bstate: Dictionary = JSON.parse_string(bv.call("ReadObservationJson"))
        check(preview_meta().assetMode == "campaign" and bstate.get("failure") == null,
            "Battle mounts real Battle01 Turn 1 cleanly (failure=%s)" % str(bstate.get("failure")))
        capture_still("battle01-zh-1920x1080")
        # #2786: verify Battle Main command menu slow 1-unit hover-to-select & no split hover highlight at 3560x2089.
        await press_key(KEY_ENTER, 6)
        await switch_canvas(CANVASES[2])
        var bmain: Dictionary = JSON.parse_string(bv.call("ReadObservationJson"))
        if check(bmain.get("menu", {}).get("page") == "Main", "Battle01 opens Main command menu for #2786 hover check"):
            var initial_cmd := int(bmain.menu.command)
            var target_cmd := 2 if initial_cmd != 2 else 3
            var row_pt := dict_rect(bmain.menu.layout.commands[target_cmd].rect).get_center()
            await move_preview_point(row_pt, Vector2.ZERO)
            var after_warp: Dictionary = JSON.parse_string(bv.call("ReadObservationJson"))
            check(int(after_warp.menu.command) == initial_cmd,
                "Battle Main zero-relative warp keeps initial command")
            for step in range(1, 7):
                await move_preview_point(row_pt + Vector2(step, 0), Vector2(1, 0), 1)
            await frames(2)
            var after_glide: Dictionary = JSON.parse_string(bv.call("ReadObservationJson"))
            var cmd_row: Dictionary = after_glide.menu.layout.commands[target_cmd]
            check(int(after_glide.menu.command) == target_cmd and cmd_row.selected == true and cmd_row.surfaceColor == null,
                "Battle Main slow 1-unit glide selects directly without split hover highlight (cmd=%s sel=%s color=%s)" % [
                    str(after_glide.menu.command), str(cmd_row.selected), str(cmd_row.surfaceColor)])
            var press_at := preview_window_point(row_pt + Vector2(6, 0))
            var down_btn := InputEventMouseButton.new()
            down_btn.button_index = MOUSE_BUTTON_LEFT; down_btn.pressed = true
            down_btn.position = press_at; down_btn.global_position = press_at
            Input.parse_input_event(down_btn); await frames(3)
            var after_press: Dictionary = JSON.parse_string(bv.call("ReadObservationJson"))
            check(after_press.menu.layout.commands[target_cmd].surfaceColor == "224ea0",
                "Battle Main retains 224ea0 press fill on captured row")
            await move_preview_point(Vector2(20, 20), Vector2(-10, -10), 2)
            var up_btn := InputEventMouseButton.new()
            up_btn.button_index = MOUSE_BUTTON_LEFT; up_btn.pressed = false
            var off_at := preview_window_point(Vector2(20, 20))
            up_btn.position = off_at; up_btn.global_position = off_at
            Input.parse_input_event(up_btn); await frames(3)
            await press_key(KEY_DOWN, 4)
            var after_key: Dictionary = JSON.parse_string(bv.call("ReadObservationJson"))
            var key_cmd := int(after_key.menu.command)
            check(after_key.menu.page == "Main" and key_cmd != target_cmd,
                "Battle Main drag-out cancels press and keyboard Down moves selection")
            await move_preview_point(row_pt, Vector2.ZERO)
            await move_preview_point(row_pt + Vector2(1, 0), Vector2(1, 0))
            var after_jitter: Dictionary = JSON.parse_string(bv.call("ReadObservationJson"))
            check(int(after_jitter.menu.command) == key_cmd,
                "Battle Main 1-unit jitter after keyboard move does not steal selection")
        await switch_canvas(CANVASES[1])

    # Settings auto-opened from System Menu, then return via System Menu (same path as ‹ / dropdown)
    if await select_campaign_scene("settings", "SettingsView"):
        var settings_meta := preview_meta()
        check(settings_meta.sceneId == "settings", "Settings scene reachable directly from dropdown")
        # #2786: verify unified hover-to-select (slow 1px-step glide at 3560x2089, no split hover highlight,
        # and keyboard navigation anti-jitter) on SettingsView and SystemMenuView.
        await switch_canvas(CANVASES[2])
        var g_settings := demo.get_node("ProductionViewport/GameRoot")
        var sv := g_settings.find_child("SettingsView", true, false) as Control
        var s_display := sv.find_child("Setting_display", true, false) as Button
        var s_assist := sv.find_child("Setting_assist", true, false) as Button
        var s_input := sv.find_child("Setting_input", true, false) as Button
        check(s_display != null and s_assist != null and s_input != null, "Settings buttons present for #2786 hover check")
        if s_display != null and s_assist != null and s_input != null:
            check(s_assist.get_theme_stylebox("hover") == s_assist.get_theme_stylebox("normal") and
                s_assist.get_theme_color("font_hover_color") == s_assist.get_theme_color("font_color"),
                "Settings list button removes split hover-only highlight")
            var assist_pt := s_assist.get_global_rect().get_center()
            await move_preview_point(assist_pt, Vector2.ZERO)
            check(s_display.theme_type_variation == "EntrySelectedButton" and s_assist.theme_type_variation == "",
                "Settings zero-relative warp does not steal initial selection")
            await move_preview_point(assist_pt + Vector2(1, 0), Vector2(1, 0))
            check(s_display.theme_type_variation == "EntrySelectedButton" and s_assist.theme_type_variation == "",
                "Settings 1-unit micro-jitter stays below activation threshold")
            for step in range(2, 7):
                await move_preview_point(assist_pt + Vector2(step, 0), Vector2(1, 0), 1)
            await frames(2)
            check(s_assist.theme_type_variation == "EntrySelectedButton" and s_display.theme_type_variation == "",
                "Settings slow 1-unit glide switches gold selection directly at 3560x2089")
            var input_pt := s_input.get_global_rect().get_center()
            await move_preview_point(input_pt, Vector2(1, 0))
            check(s_input.theme_type_variation == "EntrySelectedButton" and s_assist.theme_type_variation == "",
                "Settings active hover tracks immediately onto next row")
            await press_key(KEY_UP, 4)
            check(s_assist.theme_type_variation == "EntrySelectedButton",
                "Settings keyboard Up returns selection to Assist")
            await move_preview_point(input_pt + Vector2(1, 0), Vector2(1, 0))
            check(s_assist.theme_type_variation == "EntrySelectedButton" and s_input.theme_type_variation == "",
                "Settings 1-unit jitter after keyboard move does not steal selection")
        demo.call("SelectSceneById", "system")
        if await wait_until(func():
            var g := demo.get_node_or_null("ProductionViewport/GameRoot")
            if g == null or not is_instance_valid(g): return false
            var sv2 := g.find_child("SettingsView", true, false)
            var sm := g.find_child("SystemMenuView", true, false)
            return sv2 == null and sm != null and is_instance_valid(sm) and sm.is_visible_in_tree(),
            "Settings -> System Menu closes SettingsView and restores visible SystemMenuView", 240):
            await frames(2)
            var g_sys := demo.get_node("ProductionViewport/GameRoot")
            var sm := g_sys.find_child("SystemMenuView", true, false) as Control
            var sys_settings := sm.find_child("SystemSettings", true, false) as Button
            var sys_quit := sm.find_child("SystemQuit", true, false) as Button
            if sys_settings != null and sys_quit != null:
                check(sys_quit.get_theme_stylebox("hover") == sys_quit.get_theme_stylebox("normal") and
                    sys_quit.get_theme_color("font_hover_color") == sys_quit.get_theme_color("font_color"),
                    "SystemMenu list button removes split hover-only highlight")
                var quit_pt := sys_quit.get_global_rect().get_center()
                await move_preview_point(quit_pt, Vector2.ZERO)
                check(sys_quit.theme_type_variation == "",
                    "SystemMenu zero-relative warp does not steal initial selection")
                await move_preview_point(quit_pt + Vector2(1, 0), Vector2(1, 0))
                check(sys_quit.theme_type_variation == "",
                    "SystemMenu 1-unit micro-jitter stays below activation threshold")
                for step in range(2, 7):
                    await move_preview_point(quit_pt + Vector2(step, 0), Vector2(1, 0), 1)
                await frames(2)
                check(sys_quit.theme_type_variation == "EntrySelectedButton",
                    "SystemMenu slow 1-unit glide switches gold selection directly at 3560x2089")
                await press_key(KEY_UP, 4)
                check(sys_quit.theme_type_variation == "",
                    "SystemMenu keyboard Up moves selection off Quit")
                await move_preview_point(quit_pt + Vector2(2, 0), Vector2(1, 0))
                check(sys_quit.theme_type_variation == "",
                    "SystemMenu 1-unit jitter after keyboard move does not steal selection")
            await switch_canvas(CANVASES[1])
            var final_meta := preview_meta()
            check(final_meta.sceneId == "system" and final_meta.sample == "Default",
                "Settings -> System Menu synced sceneId/sample (%s / %s)" % [
                    str(final_meta.sceneId), str(final_meta.sample)])
            check(final_meta.campaignPreloadReady == true and int(final_meta.campaignReadCount) == 1,
                "Campaign assets preloaded and read exactly once across all switches (ready=%s reads=%s)" % [
                    str(final_meta.campaignPreloadReady), str(final_meta.campaignReadCount)])


func run() -> void:
    if mode == "native-main":
        await NativeMainCheck.run(self)
    else:
        root.size = Vector2i(1600, 900)
        demo = load("res://probes/previews/DesignPreview.tscn").instantiate()
        root.add_child(demo)
        root.grab_focus()
        if await select_campaign_scene("shop"):
            await test_shop_preview()
            await test_member_and_prepare_preview()
            await test_caravan_preview()
            await test_other_campaign_scenes()
        demo.queue_free()
        await frames(4)

    var payload := {
        "mode": mode if not mode.is_empty() else "preview",
        "strictLayout": strict_layout,
        "pass": failures.is_empty(),
        "failureCount": failures.size(),
        "failures": failures,
        "layoutFindingCount": layout_findings.size(),
        "layoutFindings": layout_findings,
        "saveLoadChecks": save_load_checks,
        "sampleCount": samples.size(),
        "samples": samples,
        "stills": stills,
    }
    if not report_path.is_empty():
        var file := FileAccess.open(report_path, FileAccess.WRITE)
        if file != null:
            file.store_string(JSON.stringify(payload, "  ") + "\n")
            file.close()
    print("UI_PREVIEW_GEOMETRY_PASS=", failures.is_empty(), " FAILURES=", failures.size(),
        " LAYOUT_FINDINGS=", layout_findings.size(), " SAMPLES=", samples.size())
    for finding in layout_findings:
        print("LAYOUT_FINDING: ", JSON.stringify(finding))
    for item in failures:
        printerr("FAILURE: ", item)
    quit(0 if failures.is_empty() else 1)
