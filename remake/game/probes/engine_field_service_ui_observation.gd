extends "res://probes/engine_field_menu_observation.gd"

# Production field/service views: mapped input, finite layout samples and no gameplay setters.
var typography := OS.get_environment("SF2_FIELD_UI_TYPE") == "1"
const SETTINGS := preload("res://probes/settings_navigation.gd")

func type_sample(owner: String, page: String) -> void:
    if not typography: return
    var surface := view.find_child(owner, true, false)
    check(surface != null, page + " mounted " + owner)
    if surface == null: return
    var sizes: Array[int] = []
    var reading: Array = []
    for node in surface.find_children("*", "Label", true, false):
        var label := node as Label
        if not label.is_visible_in_tree() or label.text.strip_edges().is_empty(): continue
        if label.text == "!" and not label.tooltip_text.is_empty(): continue # Missing-art marker.
        var font_size := label.get_theme_font_size("font_size")
        var hint := label.theme_type_variation == &"ReadingHint" or String(label.name) in ["Hint", "PartyHint", "ReadHint"]
        check(font_size == (SETTINGS.HINT_SIZE if hint else SETTINGS.BODY_SIZE),
            page + " role " + String(label.name) + " " + str(font_size))
        if not sizes.has(font_size): sizes.append(font_size)
        var visible_glyphs := 0
        var bounds := Rect2()
        for i in label.text.length():
            var character := label.get_character_bounds(i)
            if not character.has_area(): continue
            bounds = character if visible_glyphs == 0 else bounds.merge(character)
            visible_glyphs += 1
        check(visible_glyphs > 0 and Rect2(Vector2.ZERO, label.size).grow(1).encloses(bounds)
            and label.get_line_count() == label.get_visible_line_count(),
            page + " complete glyph bounds for " + String(label.name) + " " + str(bounds) + " in " + str(label.size))
        reading.append({"control":str(label.name),"size":font_size,"lines":label.get_line_count(),
            "glyphs":visible_glyphs,"glyphBounds":str(bounds),"layout":str(label.get_global_rect())})
    check(reading.size() >= 2, page + " sampled real labels")
    samples.append({"label":page,"sizes":sizes,"client":str(root.size),
        "canvas":str(view.get_viewport().get_visible_rect().size),"reading":reading})

func state(label: String = "") -> Dictionary:
    var s: Dictionary = JSON.parse_string(view.call("ReadObservationJson"))
    if not label.is_empty():
        samples.append({"label":label,"fieldMenu":s.fieldMenu,"partyStatus":s.partyStatus,"shop":s.shop,
            "revision":s.revision,"party":s.party,"gold":s.gold,"mainSeed":s.get("mainSeed"),"thinkingSeed":s.get("thinkingSeed"),"flags":s.flags,"tick":s.simulationTick,"wait":s.wait,"failure":s.failure,"canWaitAtInput":s.canWaitAtInput})
    return s

func key(code: Key, pressed: bool) -> void:
    if OS.get_environment("SF2_FIELD_UI_REMAP") == "1":
        var action: String = {KEY_ENTER:"confirm",KEY_ESCAPE:"cancel",KEY_DOWN:"down"}.get(code,"")
        if not action.is_empty(): code = InputMap.action_get_events("sf2_" + action).filter(func(e):return e is InputEventKey)[0].keycode
    var e := InputEventKey.new()
    e.keycode = code; e.pressed = pressed; Input.parse_input_event(e)
    await frames(2)

func inside(rect: Dictionary, label: String) -> void:
    var vp := view.get_viewport().get_visible_rect()
    var ui_size := vp.size / ui_scale_for(vp)
    check(rect.x >= 31 and rect.y >= 31 and rect.x + rect.width <= ui_size.x - 31
        and rect.y + rect.height <= ui_size.y - 31, label + " safe bounds")

func action_bar_obs() -> Dictionary:
    return JSON.parse_string(host.call("ReadSettingsHostObservationJson")).actionBar

func choices(page: Dictionary, label: String) -> void:
    inside(page.rect, label)
    var bar := action_bar_obs()
    check(bar.visible and not bar.summary.is_empty() and not page.has("backRect") and not page.has("hintRect"),
        label + " uses ActionHintBar without internal footer or navigation row")
    var page_rect := Rect2(page.rect.x, page.rect.y, page.rect.width, page.rect.height)
    var bar_rect := Rect2(bar.rect.x, bar.rect.y, bar.rect.width, bar.rect.height)
    check(not page_rect.intersects(bar_rect), label + " clears ActionHintBar")
    var text_offset: float = -1.0
    for row in page.rows:
        check(row.minimumHeight <= row.rect.height + 1, label + " full row reading")
        var offset: float = float(row.textRect.x) - float(row.rect.x)
        if text_offset < 0.0: text_offset = offset
        check(offset >= 36.0 and is_equal_approx(offset, text_offset), label + " fixed marker/icon columns")

func commands(menu: Dictionary, label: String, centered := true) -> void:
    inside(menu.rect, label)
    var viewport := view.get_viewport().get_visible_rect()
    var ui_size := viewport.size / ui_scale_for(viewport)
    var area_w := minf(1920.0, ui_size.x) if centered else ui_size.x
    var inset_x := (ui_size.x - area_w) / 2.0
    if menu.get("centered", false):
        var bar := action_bar_obs()
        var bar_rect := Rect2(bar.rect.x, bar.rect.y, bar.rect.width, bar.rect.height)
        var menu_rect := Rect2(menu.rect.x, menu.rect.y, menu.rect.width, menu.rect.height)
        var max_w := 840.0 if menu.get("singleColumn", false) else 1440.0
        var expected_x := floorf(inset_x + area_w / 2.0 - minf(max_w, area_w - 64.0) / 2.0)
        check(is_equal_approx(float(menu.rect.x), expected_x) and not menu_rect.intersects(bar_rect),
            label + " centered workspace region")
    else:
        check(is_equal_approx(float(menu.rect.x), ui_size.x - inset_x - 32.0 - float(menu.rect.width))
            and is_equal_approx(float(menu.rect.y), 32.0), label + " right service region")
    var y: float = -1
    for index in range(menu.list.rows.size()):
        var row: Dictionary = menu.list.rows[index]
        check(row.rect.y > y and row.rect.height >= 80, label + " ordered tall rows")
        y = row.rect.y
        check(row.labelRect.x - row.rect.x == 108, label + " fixed caption column")
        if menu.commands[index].id == "Depot":
            if row.art.mounted:
                check(str(row.art.resource).begins_with("caravan-menu.depot."), label + " mounted Depot caravan art")
        elif OS.get_environment("SF2_FIELD_UI_ART") == "1": check(row.art.mounted, label + " required original command art")
        if row.art.mounted: check(row.art.scale == 3 and row.art.width == 24 and row.art.height == 24, label + " original source art at3x")

func signature(s: Dictionary) -> Array:
    return [s.party, s.gold, s.get("mainSeed"), s.get("thinkingSeed"), s.flags]

func preparation() -> Dictionary:
    return state().partyStatus.preparation

func root_focus(index: int) -> void:
    for i in range(5):
        if state().fieldMenu.index == index: break
        await press(KEY_DOWN)

func action_focus(index: int) -> void:
    for i in range(8):
        if int(preparation().index) == index: break
        await press(KEY_DOWN)

func field_flow() -> void:
    var initial := state()
    await press(back_key)
    commands(state().fieldMenu.menu, "field root")
    type_sample("FieldMenu", "Field root")
    var tick = state().simulationTick
    await frames(15)
    check(state().simulationTick == tick, "field command list pauses ordinary time")
    await root_focus(1); await press(confirm_key)
    var party: Dictionary = state("magic-member").partyStatus
    type_sample("PartyStatus", "Field member")
    check(party.visible and party.selectorOpen and party.focusPane == 1, "persistent member column and magic pane")
    inside(party.card.rect, "member detail")
    inside(party.hintRect, "member footer")
    check(party.hintMinimumHeight <= party.hintRect.height + 1, "complete member hint")
    var gold_frame := view.find_child("GoldFrame", true, false) as PanelContainer
    var gold := gold_frame.find_child("Gold", true, false) as Label
    check(gold.is_visible_in_tree() and gold.get_visible_line_count() == gold.get_line_count()
        and gold_frame.get_global_rect().grow(-4).encloses(gold.get_global_rect()), "complete member gold inside its frame")
    check(party.layout.items.entries.size() == 4, "four real slots in member sheet")
    await press(confirm_key)
    check(preparation().stage == "magic", "actual learned spell page")
    choices(preparation().page, "spells")
    await press(back_key); await press(back_key)
    check(state().fieldMenu.index == 1, "Magic returns initiating selection")
    await root_focus(2); await press(confirm_key); await press(confirm_key)
    check(preparation().stage == "item-actions", "owner before operations")
    commands(preparation().operations, "item commands")
    await press(confirm_key)
    var page: Dictionary = preparation().page
    check(preparation().stage == "use-item" and page.rows.size() == 4, "Use keeps numbered empty positions")
    choices(page, "item slots")
    type_sample("PartyStatus", "Four Prepare slots")
    var slots: Array = page.rows.map(func(r): return r.rect)
    var long_text := OS.get_environment("SF2_FIELD_UI_LONG") == "1"
    await pad(JOY_BUTTON_DPAD_DOWN)
    if not long_text: check(preparation().page.rows.map(func(r): return r.rect) == slots, "pad focus leaves every item hit area still")
    await action_focus(3); await press(confirm_key)
    check(preparation().stage == "result", "empty slot is inspectable refusal")
    check(signature(state()) == signature(initial), "empty slot cannot use previous valid item")
    await press(back_key)
    check(preparation().stage == "use-item" and preparation().index == 3, "refusal Back restores actual empty slot")
    await press(back_key)
    await action_focus(1); await press(confirm_key)
    await action_focus(1); await press(confirm_key)
    check(preparation().stage == "give-target", "duplicate item selected by slot")
    check(preparation().pack.rows.size() == 4, "recipient pack preview")
    await action_focus(1); await press(confirm_key)
    var full: bool = preparation().stage == "exchange"
    if OS.get_environment("SF2_FIELD_UI_FULL") == "1": check(full, "full pack enters actual exchange")
    if full:
        choices(preparation().page, "exchange return slots")
        type_sample("PartyStatus", "Full pack exchange")
        await action_focus(2); await press(confirm_key)
    check(preparation().stage == "confirm", "explicit Give/exchange confirmation")
    if long_text:
        inside(preparation().pack.rect, "long recipient pack")
        var reading_before = preparation().page.scroll
        for i in range(12): await press(KEY_LEFT)
        check(preparation().page.scroll == 0, "mapped reading reaches whole quote start")
        for i in range(12): await press(KEY_RIGHT)
        check(preparation().page.scroll > 0, "mapped reading reaches whole quote end")
        check(preparation().pack.scroll > 0, "mapped reading reaches full long pack")
        state("long-quote-reading")
    var before := state()
    await press(back_key)
    check(preparation().stage == ("exchange" if full else "give-target") and signature(state()) == signature(before), "cancel retains resources and immediate parent")
    await press(confirm_key)
    choices(preparation().page, "transaction quote")
    type_sample("PartyStatus", "Give quote after Back")
    await key(confirm_key, true); await frames(15)
    check(preparation().stage == "result" and state().revision == before.revision + 1, "held Give commits exactly once")
    var committed := state("give-committed")
    await frames(15)
    check(state().revision == committed.revision and signature(state()) == signature(committed), "held result input cannot repeat Give")
    await key(confirm_key, false); await press(confirm_key)
    await action_focus(2); await press(confirm_key)
    check(preparation().stage == "equipment", "equipment preview uses fixed source slots")
    var equipment_before := state(); await press(back_key)
    check(signature(state()) == signature(equipment_before),"equipment preview cancellation is free")
    await action_focus(3); await press(confirm_key); await action_focus(0); await press(confirm_key)
    check(preparation().stage == "confirm","Drop keeps explicit final confirmation")
    var drop_before := state(); await press(back_key)
    check(preparation().stage == "drop-item" and preparation().index == 0 and signature(state()) == signature(drop_before),"Drop Back retains exact slot and resources")
    await press(confirm_key); await press(confirm_key)
    check(preparation().stage == "result" and state().party != drop_before.party and state().gold == drop_before.gold,"Drop removes only after real confirmation")
    state("drop-committed"); await press(confirm_key)
    await press(back_key); await press(back_key)
    check(state().fieldMenu.visible and state().fieldMenu.index == 2, "committed action unwinds to Item")
    var sizes := [Vector2i(1600,900), Vector2i(3800,2100), Vector2i(1920,1080)] if typography else [Vector2i(2560,1440), Vector2i(3840,2160), Vector2i(1920,1080)]
    for size in sizes:
        root.size = size; await frames(5); commands(state().fieldMenu.menu, "resize " + str(size))
        if typography:
            check(root.size == size, "accepted requested field client " + str(size))
            type_sample("FieldMenu", "Field root at " + str(size))
    # Completed pointer gesture and right-click return; no click-through from held opening input.
    await click(state().fieldMenu.menu.commands[0].rect)
    check(state().partyStatus.visible and not preparation().visible, "pointer row opens only Member")
    await mouse(Vector2(80,80), true, MOUSE_BUTTON_RIGHT); await mouse(Vector2(80,80), false, MOUSE_BUTTON_RIGHT)
    check(state().fieldMenu.visible, "right click returns to same field list")
    await root_focus(3)
    if state().fieldMenu.menu.commands[3].enabled:
        await press(confirm_key)
        check(state().wait == "FieldSearchWait" and not state().fieldMenu.visible, "Search submits the real faced consumer")
        await press(back_key); await frames(8)
        check(not state().fieldMenu.visible and state().canWaitAtInput, "Search result Back returns usable field")
    else:
        var declined := state(); await press(confirm_key)
        check(state().fieldMenu.visible and state().revision == declined.revision, "unavailable Search submits nothing")
        await press(back_key)
    state("field-final")

func shop_focus(index: int) -> void:
    for i in range(12):
        if int(state().shop.index) == index: break
        await press(KEY_DOWN)

func shop_hint(label: String) -> void:
    var shop := host.find_child("ShopService", true, false)
    check(shop.find_children("Hint", "Label", true, false).is_empty(), label + " retired internal Hint label")
    var bar := action_bar_obs()
    check(bar.visible and not bar.summary.is_empty(), label + " projects visible ActionHintBar cues")
    check(int(bar.hintFontSize) == SETTINGS.HINT_SIZE,
        label + " active mapped keys use the operation hint size")
    check((not "未翻译" in bar.summary) and (not "untranslated" in bar.summary.to_lower()),
        label + " controls contain no translation notice")
    samples.append({"label":label + "-hint", "text":bar.summary, "size":int(bar.hintFontSize),
        "rect":str(bar.rect)})

func phase(value: int, label: String) -> void:
    shop_hint(label)
    check(int(state().shop.wait.Phase) == value, label)
    if value != 0: choices(state().shop.page, label)
    if value in [1, 2, 3, 4]: type_sample("ShopService", label)

func shop_flow() -> void:
    await press(confirm_key)
    for i in range(600):
        if state().wait == "ShopWait": break
        await frames(1)
    if not state().shop.visible:
        state("shop-start-failed"); check(false,"ordinary merchant caller opened"); return
    commands(state().shop.services, "shop services")
    var baseline := state()
    await shop_focus(2); await press(confirm_key)
    check(int(state().shop.wait.Phase) == 0 and signature(state()) == signature(baseline), "Repair preserves real unavailable boundary")
    commands(state().shop.services, "shop refusal")
    shop_hint("Repair refusal")
    await click(state().shop.services.commands[0].rect); phase(1,"pointer Buy stock")
    await click(state().shop.page.rows[1].rect); phase(2,"pointer stock recipient")
    check(state().shop.pack.visible and state().shop.pack.rows.size() == 4, "focused recipient's four slots shown")
    var pack: Dictionary = state().shop.pack
    await shop_focus(1)
    check(state().shop.pack.title != pack.title, "recipient focus projects the correct pack")
    await press(confirm_key); phase(4,"Buy quote")
    check("→" in state().shop.title, "quote shows before/after gold")
    var quoted := state()
    var keyboard_hint: String = action_bar_obs().summary
    await pad(JOY_BUTTON_GUIDE)
    var current := state()
    check(action_bar_obs().summary != keyboard_hint and current.shop.wait == quoted.shop.wait and
        current.shop.index == quoted.shop.index and signature(current) == signature(quoted), "inert pad changes only offer hints")
    var motion := InputEventMouseMotion.new(); motion.position = Vector2(80,80); motion.relative = Vector2(16,0)
    Input.parse_input_event(motion); await frames(4)
    check(action_bar_obs().summary == keyboard_hint and state().shop.wait == quoted.shop.wait, "mouse restores quote cues without submitting")
    await press(back_key); phase(2,"quote Back")
    check(state().shop.index == 1 and signature(state()) == signature(quoted), "recipient Back preserves selection and resources")
    await press(confirm_key)
    await key(confirm_key,true); await frames(15)
    var paid := state("bought")
    shop_hint("Buy result")
    check(int(paid.shop.wait.Phase) == 5, "Buy produces actual result")
    var offer: Dictionary = quoted.shop.wait.Offer
    if int(paid.shop.wait.Result) == 0:
        check(paid.gold == quoted.gold-offer.Price and paid.party != quoted.party, "actual payment and inventory grant")
    else:
        check(signature(paid) == signature(quoted), "refused purchase retains every resource")
    await frames(15); check(state().revision == paid.revision, "held buy confirms only once")
    await key(confirm_key,false); await press(confirm_key); phase(0,"purchase acknowledgement")
    await shop_focus(1); await press(confirm_key); phase(2,"Sell owner")
    await shop_focus(0); await press(confirm_key); phase(3,"Sell slots")
    check(state().shop.page.rows.size() == 4, "Sell retains fixed empty and occupied slots")
    var slots: Array = state().shop.page.rows.map(func(r): return r.rect)
    await shop_focus(1)
    check(state().shop.page.rows.map(func(r): return r.rect) == slots,"Sell focus preserves slot hit areas")
    await shop_focus(0); await press(confirm_key); phase(4,"Sell quote")
    var sale := state(); var sale_offer: Dictionary = sale.shop.wait.Offer
    await press(back_key); phase(2,"sale cancellation returns source owner")
    check(signature(state()) == signature(sale),"sale cancellation pays/removes nothing")
    await press(confirm_key); phase(3,"return to retained sale slot"); await press(confirm_key); await press(confirm_key)
    var sold := state("sold")
    shop_hint("Sell result")
    check(int(sold.shop.wait.Phase) == 5 and int(sold.shop.wait.Result) == 1 and sold.gold == sale.gold+sale_offer.Price and sold.party != sale.party,"real sale removes exact slot and pays exact price")
    await press(confirm_key); phase(0,"sale acknowledgement")
    # Buy repeatedly through ordinary confirmations until the recipient's real pack refuses.
    await shop_focus(0); await press(confirm_key); await shop_focus(0); await press(confirm_key); await shop_focus(1); await press(confirm_key)
    for i in range(5):
        var before := state(); await press(confirm_key)
        var result := state()
        if int(result.shop.wait.Result) == 0:
            check(result.gold == before.gold-before.shop.wait.Offer.Price and result.party != before.party,"refill pays and grants exactly once")
            state("refill-purchase")
        if int(result.shop.wait.Result) != 0:
            check(signature(result) == signature(before),"full/funds refusal is atomic")
            state("capacity-or-funds-refusal"); break
        await press(confirm_key); await shop_focus(0); await press(confirm_key); await shop_focus(0); await press(confirm_key); await shop_focus(1); await press(confirm_key)
    if int(state().shop.wait.Phase) == 5: await press(confirm_key)
    else:
        await press(back_key); await press(back_key); await press(back_key)
    var shop_panel: Dictionary = state().shop.services.rect
    var shop_point := point(shop_panel)
    await mouse(shop_point,true,MOUSE_BUTTON_RIGHT)
    await mouse(shop_point,false,MOUSE_BUTTON_RIGHT)
    for i in range(600):
        if state().canWaitAtInput: break
        await frames(1)
    check(state().canWaitAtInput and not state().shop.visible,"Right-click completes the actual shop caller")
    var old = state().entities
    await press(KEY_LEFT); await frames(60)
    check(state().entities != old,"usable ordinary movement after shop return")
    state("shop-final")
    if OS.get_environment("SF2_FIELD_UI_ART") == "1":
        var field_before := state()
        await press(back_key); commands(state().fieldMenu.menu,"complete-world field commands")
        var paused := state("complete-world-menu-opened")
        await click(state().fieldMenu.menu.commands[2].rect)
        check(state().partyStatus.visible,"complete-world actual item owner")
        var party: Dictionary = state().partyStatus
        check(party.layout.items.entries.size() == 4,"complete-world fixed pack")
        for row in party.layout.items.entries:
            if row.icon.visible:
                var hd: bool = row.icon.variant == "hd"
                check(row.icon.scale == 3 and row.icon.variant in ["original", "hd"]
                    and row.icon.width == (64 if hd else 16) and row.icon.height == (96 if hd else 24)
                    and row.icon.rect.width == 48 and row.icon.rect.height == 72, "complete-world identity art")
        await press(confirm_key)
        commands(preparation().operations,"complete-world item commands")
        await press(confirm_key); choices(preparation().page,"complete-world Use slots")
        await press(back_key); await press(back_key); await press(back_key)
        check(signature(state()) == signature(paused) and state().simulationTick == paused.simulationTick,"complete-world paused menus preserve resources/RNG/flags/time")
        await press(back_key)
        check(state().canWaitAtInput and not state().fieldMenu.visible and not state().partyStatus.visible,"complete-world free return")
        check(state().party == field_before.party and state().gold == field_before.gold,"complete-world preparation inspection spends no party resources")
        state("complete-world-field-return")

func open_service(wait_type: String) -> bool:
    if state().wait != wait_type: await press(confirm_key)
    for i in range(600):
        if state().wait == wait_type: return true
        if state().get("canWaitForText", false): await press(confirm_key)
        else: await process_frame
    check(false, "ordinary caller reaches " + wait_type)
    return false

func ui_scale_for(vp: Rect2) -> float:
    return minf(vp.size.x / 1920.0, vp.size.y / 1080.0) if (vp.size.x > 1920.0 and vp.size.y > 1080.0) else 1.0

func click_client_row(rect: Dictionary) -> void:
    var client := root.get_final_transform() * (point(rect) * ui_scale_for(root.get_visible_rect()))
    check(Rect2(Vector2.ZERO, root.size).has_point(client), "projected click is inside client")
    await click({"x":client.x,"y":client.y,"width":0,"height":0})

func anchor_sample(label: String, caller: String) -> void:
    var viewport := root.get_visible_rect()
    var scale := ui_scale_for(viewport)
    var ui_vp := Rect2(Vector2.ZERO, viewport.size / scale)
    var area_w := minf(1920.0, ui_vp.size.x)
    var area := Rect2((ui_vp.size.x - area_w) / 2.0, 0.0, area_w, ui_vp.size.y)
    var bar := host.find_child("ActionHintBar",true,false) as Control
    var button := host.find_child("SystemMenuEntry",true,false) as Button
    var menu := button.get_global_rect()
    var bar_rect := bar.get_global_rect()
    var id := root.get_window_id()
    var client := DisplayServer.window_get_size(id)
    var handle := DisplayServer.window_get_native_handle(DisplayServer.WINDOW_HANDLE,id)
    var current := state()
    var panel := Rect2()
    check(handle != 0 and client == root.size and bar.is_visible_in_tree()
        and is_equal_approx(bar_rect.end.y,area.end.y-26.0) and bar_rect.grow(1.0).encloses(menu),
        label + " native client and bottom-bar Menu")
    if caller == "adventure":
        panel = bar_rect
        var entry := host.find_child("FieldMenuShortcut",true,false) as Control
        check(entry.is_visible_in_tree() and panel.grow(1.0).encloses(entry.get_global_rect())
            and is_equal_approx(panel.end.y,area.end.y-26)
            and is_equal_approx(panel.get_center().x,ui_vp.get_center().x), label + " composite Adventure footer")
    else:
        var list: Dictionary = current.shop.services if caller == "shop" else current.fieldMenu.menu
        commands(list, label)
        panel = Rect2(list.rect.x,list.rect.y,list.rect.width,list.rect.height)
    var world: Dictionary = current.worldGeometry
    check(ui_vp.grow(1.0).encloses(panel) and (caller == "adventure" or not panel.intersects(bar_rect))
        and world.cellSize == 96 and Vector2(world.cachedViewport.width,world.cachedViewport.height) == viewport.size,
        label + " clear panel and full world viewport")
    var runtime: Dictionary = JSON.parse_string(host.call("ReadEntryPreparationObservationJson"))
    samples.append({"label":label,"pid":OS.get_process_id(),"hwnd":str(handle),
        "client":str(client),"viewport":str(viewport),"dpi":DisplayServer.screen_get_dpi(root.current_screen),
        "transform":str(root.get_final_transform()),"menu":str(menu),"panel":str(panel),"caller":caller,
        "peakWorkingSet":runtime.peakWorkingSet})

func anchor_resize(client: Vector2i, caller: String) -> void:
    var first := {"seen":false}
    var draw := func() -> void:
        if first.seen or DisplayServer.window_get_size(root.get_window_id()) != client: return
        first.seen = true
        anchor_sample(caller+"-first-draw", caller)
    RenderingServer.frame_pre_draw.connect(draw)
    root.size = client
    for attempt in 90:
        if first.seen: break
        await process_frame
    RenderingServer.frame_pre_draw.disconnect(draw)
    check(first.seen, caller+" first draw at actual client "+str(client))
    await frames(6)
    anchor_sample(caller+"-settled", caller)

func held_menu_resize(client: Vector2i, caller: String) -> void:
    var button := host.find_child("SystemMenuEntry",true,false) as Button
    for pressed in [true,false]:
        if not pressed: await anchor_resize(client,caller)
        var point := root.get_final_transform() * (button.get_global_rect().get_center() * ui_scale_for(root.get_visible_rect()))
        var motion := InputEventMouseMotion.new()
        motion.position = point; motion.relative = Vector2(3,2)
        Input.parse_input_event(motion); await frames(2)
        await mouse(point,pressed)
        if pressed: check(button.button_pressed,"GUI accepted the press before resize")
    check(host.find_child("SystemMenuView",true,false) == null,"Old Menu press cannot open at its new location")

func relative_anchors() -> void:
    await anchor_resize(Vector2i(1600,900),"adventure")
    var viewport := root.get_visible_rect()
    await held_menu_resize(Vector2i(2560,900),"adventure")
    check(root.get_visible_rect() == viewport and root.get_final_transform().origin.x == 480,
        "Only the letterbox offset changes on the wider fitted client")
    var entry := host.find_child("FieldMenuShortcut",true,false) as Control
    var box := entry.get_global_rect()
    var hit := root.get_final_transform() * (box.get_center() * ui_scale_for(root.get_visible_rect()))
    await click({"x":hit.x,"y":hit.y,"width":0,"height":0})
    if not state().fieldMenu.visible:
        check(false,"Relocated Adventure footer opens its field root"); return
    await anchor_resize(Vector2i(1920,1080),"field")
    await root_focus(2)
    await press(KEY_RIGHT)
    var reading: Dictionary = state().fieldMenu.menu
    samples.append({"label":"long-field-reader","reasonLength":reading.reason.length(),
        "clip":reading.readingRect,"height":reading.readingHeight,"scroll":reading.scroll})
    check(reading.readingHeight > reading.readingRect.height and reading.scroll > 0,"Long field help uses the clipped reader")
    await anchor_resize(Vector2i(3440,1440),"field")
    check(state().fieldMenu.index == 2 and state().fieldMenu.menu.scroll == reading.scroll,
        "Wide resize keeps the selected command and its reading offset")
    await press(back_key)
    if not await open_service("ShopWait"): return
    var original := state()
    await anchor_resize(Vector2i(3560,2089),"shop")
    var bar := host.find_child("ActionHintBar",true,false) as Control
    var button := host.find_child("SystemMenuEntry",true,false) as Button
    var inside_point := button.get_global_rect().get_center()
    var outside_point := Vector2(inside_point.x, bar.get_global_rect().position.y - 4)
    await click_client_row({"x":outside_point.x,"y":outside_point.y,"width":0,"height":0})
    check(host.find_child("SystemMenuView",true,false) == null,"Outside shifted Menu cannot cover the Shop")
    await held_menu_resize(Vector2i(2560,1440),"shop")
    if failures.is_empty(): await relative_shop_return(original)

func shop_resources(current: Dictionary) -> Array:
    return [current.party,current.gold,current.itemCustody]

func shop_checkpoint(label: String) -> Dictionary:
    var current := state()
    var shop: Dictionary = current.shop
    var player: Dictionary = current.entities[0]
    var window: Dictionary = JSON.parse_string(host.call("ReadWindowSupportObservationJson"))
    var runtime: Dictionary = JSON.parse_string(host.call("ReadEntryPreparationObservationJson"))
    var id := root.get_window_id()
    samples.append({"label":label,"session":current.sessionId,"revision":current.revision,
        "map":current.map,"player":player.id,"position":[player.x,player.y],"moving":player.moving,
        "shopVisible":shop.visible,"phase":shop.wait.Phase if shop.wait != null else null,
        "token":shop.wait.Token if shop.wait != null else null,"requiresRelease":shop.requiresRelease,
        "gameplayHeld":current.gameplayHeld,"pointerHeld":Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT)
            or Input.is_mouse_button_pressed(MOUSE_BUTTON_RIGHT),
        "wait":current.wait,"canWaitAtInput":current.canWaitAtInput,"failure":current.failure,
        "party":current.party,"gold":current.gold,"custody":current.itemCustody,"flags":current.flags,
        "tick":current.simulationTick,"mainSeed":current.mainSeed,"thinkingSeed":current.thinkingSeed,
        "pid":OS.get_process_id(),"hwnd":str(DisplayServer.window_get_native_handle(DisplayServer.WINDOW_HANDLE,id)),
        "client":str(DisplayServer.window_get_size(id)),"viewport":str(root.get_visible_rect()),
        "transform":str(root.get_final_transform()),"dpi":DisplayServer.screen_get_dpi(root.current_screen),
        "focused":root.has_focus(),"recovery":window.recovery != null,"peakWorkingSet":runtime.peakWorkingSet})
    return current

func shop_expect(ok: bool, message: String) -> bool:
    check(ok,message)
    return ok

func shop_input_ready(current: Dictionary) -> bool:
    return current.failure == null and not current.gameplayHeld and not current.shop.requiresRelease \
        and not Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT) and not Input.is_mouse_button_pressed(MOUSE_BUTTON_RIGHT)

func relative_shop_return(original: Dictionary) -> void:
    var initial := shop_checkpoint("shop-root-before-cover")
    var id := root.get_window_id()
    if not shop_expect(initial.shop.wait != null and initial.shop.wait.Phase == 0 and shop_input_ready(initial)
        and root.has_focus() and DisplayServer.window_get_native_handle(DisplayServer.WINDOW_HANDLE,id) != 0
        and DisplayServer.window_get_size(id).x >= 1600 and DisplayServer.window_get_size(id).y >= 900,
        "Native Shop root is mounted and input is released"): return

    var button := host.find_child("SystemMenuEntry",true,false) as Button
    var inside_point := button.get_global_rect().get_center()
    await click_client_row({"x":inside_point.x,"y":inside_point.y,"width":0,"height":0})
    var covered := shop_checkpoint("system-covers-shop")
    var system := host.find_child("SystemMenuView",true,false) as Control
    if not shop_expect(system != null and system.is_visible_in_tree() and not view.can_process()
        and covered.shop.wait == original.shop.wait and signature(covered) == signature(original)
        and shop_resources(covered) == shop_resources(original),"System covers the same Shop without a transaction"): return

    root.size = Vector2i(1400,800); await frames(8)
    var recovery := shop_checkpoint("recovery-covers-system")
    if not shop_expect(host.find_child("WindowRecoveryView",true,false) != null and not system.is_visible_in_tree()
        and recovery.shop.wait == original.shop.wait and signature(recovery) == signature(original)
        and shop_resources(recovery) == shop_resources(original),"Below-floor client covers System and Shop"): return
    root.size = Vector2i(1920,1080); await frames(8)
    var restored := shop_checkpoint("recovered-system")
    if not shop_expect(host.find_child("WindowRecoveryView",true,false) == null and system.is_visible_in_tree()
        and restored.shop.wait == original.shop.wait and signature(restored) == signature(original)
        and shop_resources(restored) == shop_resources(original),"Supported client restores the paused System caller"): return

    await press(back_key)
    var returned := shop_checkpoint("shop-root-after-system-back")
    if not shop_expect(returned.shop.wait == original.shop.wait and returned.shop.index == original.shop.index
        and returned.shop.services.scroll == original.shop.services.scroll and signature(returned) == signature(original)
        and shop_resources(returned) == shop_resources(original) and shop_input_ready(returned),
        "Cover, recovery and Back retain Shop token, focus, reader, resources and seeds"): return
    await click_client_row(returned.shop.services.commands[0].rect)
    var stock := shop_checkpoint("fresh-buy-stock")
    if not shop_expect(stock.shop.wait != null and stock.shop.wait.Phase == 1 and shop_input_ready(stock)
        and signature(stock) == signature(original) and shop_resources(stock) == shop_resources(original),
        "Fresh Buy opens Stock without a transaction and releases input"): return

    await press(back_key)
    var parent := shop_checkpoint("stock-back-to-root")
    if not shop_expect(parent.shop.visible and parent.shop.wait != null and parent.shop.wait.Phase == 0
        and shop_input_ready(parent) and signature(parent) == signature(original)
        and shop_resources(parent) == shop_resources(original),
        "Stock Back restores the Shop root without a transaction"): return
    await press(back_key)
    for attempt in 90:
        var current := state()
        if current.canWaitAtInput or current.failure != null: break
        await process_frame
    var exited := shop_checkpoint("root-back-to-field")
    var flags: Array = original.flags.duplicate()
    if not flags.has(999.0): flags.append(999.0)
    flags.sort()
    if not shop_expect(not exited.shop.visible and exited.shop.wait == null and exited.wait == null
        and exited.canWaitAtInput and exited.failure == null and not exited.gameplayHeld
        and exited.sessionId == original.sessionId and exited.map == original.map
        and exited.entities[0].x == original.entities[0].x and exited.entities[0].y == original.entities[0].y,
        "Root Back resumes ordinary field with the same session and position"): return
    if not shop_expect(shop_resources(exited) == shop_resources(original) and exited.flags == flags,
        "Shop retains party, gold and custody and adds exactly the authored exit flag"): return

    var moved := await walk_step(KEY_DOWN,Vector2i(1,2))
    var after_move := shop_checkpoint("fresh-field-step")
    if not moved or not shop_expect(after_move.sessionId == exited.sessionId and after_move.map == exited.map
        and not after_move.gameplayHeld and after_move.failure == null and shop_resources(after_move) == shop_resources(exited)
        and after_move.flags == flags,"Fresh field step preserves resources and flags"): return
    await ordinary_quit()

func shop_typography() -> void:
    if not await open_service("ShopWait"): return
    var initial := state()
    type_sample("ShopService", "Shop root")
    root.size = Vector2i(1600,1000)
    await frames(1)
    check(root.size == Vector2i(1600,1000), "accepted non-16:9 client on the open shop")
    commands(state().shop.services, "Shop after first resize frame")
    await frames()
    type_sample("ShopService", "Shop at non-16:9 client")
    await click_client_row(state().shop.services.commands[0].rect)
    phase(1, "Pointer Buy stock after resize")
    await click_client_row(state().shop.page.rows[0].rect)
    phase(2, "Pointer Buy recipient after resize")
    check(state().shop.pack.rows.size() == 4 and state().shop.pack.visible, "recipient has four pack slots")
    await press(confirm_key); phase(4, "Buy quote and price")
    var quoted := state()
    check("→" in quoted.shop.title, "quote shows the gold projection")
    await press(back_key); phase(2, "Buy quote Back")
    check(signature(state()) == signature(quoted) and state().shop.index == quoted.shop.index,
        "Back returns to the same recipient without payment")
    await press(back_key); await press(back_key)
    await shop_focus(1); await press(confirm_key); await press(confirm_key)
    phase(3, "Sell slots")
    check(state().shop.page.rows.size() == 4, "Sell presents four slots")
    await press(back_key); await press(back_key)
    check(signature(state()) == signature(initial), "Buy and Sell Back keep inventory and gold")
    await press(back_key)
    check(not state().shop.visible and state().canWaitAtInput, "Shop returns to ordinary field")

func shop_repair_and_deals(initial: Dictionary) -> void:
    await shop_focus(2); await press(confirm_key); await press(confirm_key)
    phase(3, "Repair slots")
    var slots: Array = state().shop.page.rows
    var repair: Dictionary = state()
    check(slots.size() == 4 and not repair.shop.pack.visible and repair.shop.page.description.visible,
        "Repair presents four numbered slots with centered item showcase and no duplicate pack")
    await shop_focus(0); await press(confirm_key)
    var declined: Dictionary = state()
    var undamaged := int(declined.shop.wait.Phase) == 5 and int(declined.shop.wait.Result) == 7
    check(undamaged, "Repair presents its actual undamaged refusal")
    if not undamaged: return
    type_sample("ShopService", "Repair refusal")
    check(signature(declined) == signature(repair), "Repair refusal never charges or edits the pack")
    await press(confirm_key)
    if int(state().shop.wait.Phase) != 0: await press(back_key)
    check(int(state().shop.wait.Phase) == 0, "Repair receipt returns through owner to services")
    if int(state().shop.wait.Phase) != 0: return
    await shop_focus(3)
    var deals_enabled: bool = state().shop.services.commands[3].enabled
    await press(confirm_key)
    if deals_enabled:
        phase(1, "Deals stock")
        await press(back_key)
    else:
        var unavailable: bool = state().shop.error != null and int(state().shop.wait.Phase) == 0
        check(unavailable, "Unavailable Deals explains the refusal on the service list")
        if not unavailable: return
        type_sample("ShopService", "Unavailable Deals")
    check(signature(state()) == signature(initial), "Shop Back and refusals preserve the pack and gold")
    await press(back_key)
    await frames()
    check(not state().shop.visible and state().canWaitAtInput, "Shop returns to ordinary field")

func ordinary_quit() -> void:
    await SETTINGS.tap(self, "menu")
    var quit_button := host.find_child("SystemQuit", true, false) as Button
    check(quit_button != null, "Quit action exposed by the ordinary host")
    if quit_button == null: return
    if mode in ["relative-anchors","shop-exit-followup"]:
        for step in 5:
            if quit_button.theme_type_variation == "EntrySelectedButton": break
            await SETTINGS.tap(self, "down")
        if not shop_expect(quit_button.theme_type_variation == "EntrySelectedButton","Mapped navigation reveals Quit"): return
        await SETTINGS.tap(self, "confirm")
    else:
        var rect := quit_button.get_global_rect()
        await click_client_row({"x":rect.position.x,"y":rect.position.y,"width":rect.size.x,"height":rect.size.y})
    var confirmation := host.find_child("SaveSlotView", true, false)
    check(confirmation != null, "Quit opens ordinary confirmation")
    if confirmation == null: return
    await SETTINGS.tap(self, "down")
    var choice: Dictionary = JSON.parse_string(confirmation.call("ReadSaveObservationJson"))
    samples.append({"label":"ordinary Quit confirmation mounted","state":choice.state,"selected":choice.selected})
    if mode in ["relative-anchors","shop-exit-followup"] and not shop_expect(choice.state == "confirm-quit" and choice.selected == 1,
        "Ordinary mapped Quit consequence selected"): return
    # The real Quit command ends the SceneTree before the usual report writer.
    var file := FileAccess.open(OS.get_environment("SF2_FIELD_MENU_OUTPUT"), FileAccess.WRITE)
    file.store_string(JSON.stringify({"pass":failures.is_empty(),"case":mode,"elapsedMs":Time.get_ticks_msec()-began,
        "failures":failures,"samples":samples}, "\t"))
    file.close()
    await SETTINGS.tap(self, "confirm")
    check(false, "ordinary Quit did not terminate the tree")

func caravan_page(label: String, expected_phase: int, four_slots: bool = false, item_showcase: bool = false) -> bool:
    var entry: Dictionary = state().caravan
    var open: bool = entry.visible and entry.wait != null and int(entry.wait.Phase) == expected_phase
    check(open, label + " reaches real Caravan phase " + str(expected_phase))
    if not open: return false
    var before := failures.size()
    if expected_phase in [0, 5, 14]:
        check(entry.menu != null and entry.menu.visible, label + " command menu visible")
        if entry.menu != null: commands(entry.menu, label)
    else:
        choices(entry.page, label)
    if four_slots: check(entry.pack.visible and entry.pack.rows.size() == 4, label + " four-slot pack")
    if item_showcase: check(not entry.pack.visible and entry.page.description.visible, label + " non-redundant item showcase")
    type_sample("CaravanService", label)
    return failures.size() == before

func walk_step(keycode: Key, position: Vector2i) -> bool:
    await press(keycode)
    for i in range(120):
        var s := state()
        var player: Dictionary = s.entities[0]
        if s.canWaitAtInput and not player.moving:
            if Vector2i(player.x, player.y) == position * 384: return true
            break
        await process_frame
    check(false, "ordinary walking reaches " + str(position))
    return false

func map26_typography() -> void:
    if not await open_service("ChurchWait"): return
    var initial := state()
    inside(initial.church.panelRect, "Church root")
    type_sample("ChurchService", "Church services")
    await click_client_row(initial.church.commandList.rows[0].rect)
    var refused := state()
    check(refused.church.page == "result" and refused.church.wait.Result != null, "Raise produces its real no-target result")
    if refused.church.page != "result": return
    type_sample("ChurchService", "Church Raise refusal")
    inside(refused.church.panelRect, "Church refusal")
    check(signature(refused) == signature(initial), "Church refusal retains resources")
    for i in range(4):
        if state().canWaitAtInput: break
        await press(back_key)
    check(state().canWaitAtInput, "Church Back returns walking")
    if not state().canWaitAtInput: return

    # Both services face south into the same settled Floor World area.
    for y in range(37,40):
        if not await walk_step(KEY_DOWN, Vector2i(4,y)): return
    for x in range(5,11):
        if not await walk_step(KEY_RIGHT, Vector2i(x,39)): return
    for y in [38,37]:
        if not await walk_step(KEY_UP, Vector2i(10,y)): return
    if not await walk_step(KEY_RIGHT, Vector2i(11,37)): return
    if not await walk_step(KEY_UP, Vector2i(11,36)): return

    if not await open_service("CaravanWait"): return
    var entered := state()
    if not caravan_page("Caravan root", 0): return
    await click_client_row(entered.caravan.menu.list.rows[0].rect)
    if not caravan_page("Join from reserve", 1, true): return
    await press(back_key)
    if not caravan_page("Back to Caravan from Join", 0): return
    check(state().caravan.index == 0, "Join restores root focus")
    await press(KEY_DOWN); await press(confirm_key)
    if not caravan_page("Depot actions", 5): return
    await press(KEY_DOWN); await press(confirm_key); await press(confirm_key)
    if not caravan_page("Depot donor slots", 7, false, true): return
    await press(back_key); await press(back_key); await press(back_key)
    if not caravan_page("Back to Caravan from Depot", 0): return
    check(state().caravan.index == 1, "Depot restores root focus")
    await press(KEY_DOWN)
    await caravan_give_and_exit(entered)

func caravan_give_and_exit(entered: Dictionary) -> void:
    await press(confirm_key)
    if not caravan_page("Caravan Item actions", 14): return
    await press(KEY_DOWN); await press(confirm_key); await press(confirm_key)
    if not caravan_page("Caravan Give slots", 16, false, true): return
    await press(confirm_key)
    if not caravan_page("Caravan Give recipients", 17, true): return
    await press(back_key)
    if not caravan_page("Give recipient Back to owner", 15, true): return
    await press(back_key)
    if not caravan_page("Give owner Back to Item", 14): return
    await press(back_key)
    if not caravan_page("Item Back to Caravan root", 0): return
    check(state().caravan.index == 2, "Item restores root focus by nested Back")
    check(signature(state()) == signature(entered) and state().itemCustody == entered.itemCustody,
        "Caravan observation keeps membership, gold, pack and Depot")
    await press(back_key)
    for i in range(180):
        if state().canWaitAtInput: break
        if state().get("canWaitForText",false): await press(confirm_key)
        else: await process_frame
    check(state().canWaitAtInput and not state().caravan.visible, "Caravan exit clears original caller")

func caravan_type_followup() -> void:
    if not await open_service("CaravanWait"): return
    var entered := state()
    if not caravan_page("Caravan first root with fitted footer", 0): return
    await press(KEY_DOWN); await press(KEY_DOWN)
    await caravan_give_and_exit(entered)
    if failures.is_empty(): await ordinary_quit()

func help_flow() -> void:
    await SETTINGS.tap(self, "menu")
    var settings_button := host.find_child("SystemSettings",true,false) as Control
    check(settings_button != null,"Installed Menu binding exposes Settings")
    if settings_button == null: return
    var r: Rect2 = settings_button.get_global_rect()
    await click({"x":r.position.x,"y":r.position.y,"width":r.size.x,"height":r.size.y})
    check(await preload("res://probes/settings_navigation.gd").setting(host.find_child("SettingsView",true,false),"help"),"Reach Controls help")
    var help_button := host.find_child("Setting_help",true,false) as Control
    check(help_button != null,"Settings exposes Help")
    if help_button == null:return
    r=help_button.get_global_rect()
    await click({"x":r.position.x,"y":r.position.y,"width":r.size.x,"height":r.size.y})
    var help := host.find_child("ControlsHelpView",true,false)
    check(help != null,"actual Controls Help opened")
    if help == null:return
    var chinese: bool = Array(OS.get_cmdline_user_args()).any(func(a):return "zh-CN" in a)
    for i in range(13):
        var page: Dictionary=JSON.parse_string(help.call("ReadControlsHelpObservationJson"))
        if i in [1,4,10]:
            samples.append({"label":"actual-help-"+str(i),"help":page})
            check(("上 / 下" in page.body if chinese else "Up/Down" in page.body),"help describes vertical field selection")
            if i in [1,10]:check(("左 / 右" in page.body if chinese else "Left/Right" in page.body),"help describes horizontal reading")
        await press(KEY_RIGHT)
    await press(back_key);await press(back_key);await press(back_key);await press(back_key)
    check(state().canWaitAtInput and not state().fieldMenu.visible,"Help Back restores usable field")

func run() -> void:
    root.size = Vector2i(1920,1080)
    if OS.get_environment("SF2_FIELD_UI_LONG") == "1":
        # Legal UI translation variation only; keep the product's exact operand arity.
        var text := "Read the complete consequence before confirming. ".repeat(24)
        for path in ["res://localization/en.po","res://localization/zh_CN.po"]:
            var translation: Translation = load(path)
            translation.add_message("prepare.confirm-exchange", text + " {0} / {1}")
            translation.add_message("shop.confirm-buy", text + " {0} / {1} / {2}")
            translation.add_message("shop.unavailable", text)
            translation.add_message("field-menu.search-help", text)
            if mode == "relative-anchors":
                translation.add_message("field-menu.item-help", text)
                translation.add_message("field-menu.unavailable", text)
    host = load("res://Main.tscn").instantiate(); root.add_child(host); await frames(8)
    if OS.get_environment("SF2_INSPECTION_START") != "":
        var admission = host.call("StartPreVoyageLocalizationObservation", OS.get_environment("SF2_INSPECTION_START"))
        check(admission == "started", "controlled production-world admission: " + str(admission)); await frames(8)
    root.grab_focus()
    view = host.find_child("ExplorationSessionView",true,false)
    if view == null:
        samples.append({"labels":host.find_children("*","Label",true,false).map(func(n):return n.text)})
        check(false,"ordinary exploration mounted"); await finish(); return
    for i in range(900):
        if state().canWaitAtInput: break
        await frames(1)
    check(state().failure == null and state().canWaitAtInput,"initial usable field")
    var menu_keys := InputMap.action_get_events("sf2_menu").filter(func(e): return e is InputEventKey)
    var cancel_keys := InputMap.action_get_events("sf2_cancel").filter(func(e): return e is InputEventKey)
    for event in cancel_keys:
        if not menu_keys.any(func(menu): return menu.keycode == event.keycode):
            back_key = event.keycode
            break
    if mode == "relative-anchors": await relative_anchors()
    elif mode == "shop-exit-followup":
        if failures.is_empty() and await open_service("ShopWait"): await relative_shop_return(state())
        elif not failures.is_empty(): shop_checkpoint("shop-admission-failed")
    elif mode == "shop-type-followup":
        if await open_service("ShopWait"):
            await shop_repair_and_deals(state())
            if failures.is_empty(): await ordinary_quit()
    elif mode == "map26-type": await map26_typography()
    elif mode == "caravan-type-followup": await caravan_type_followup()
    elif mode == "help": await help_flow()
    elif mode == "shop":
        if typography: await shop_typography()
        else: await shop_flow()
    else: await field_flow()
    await finish()
