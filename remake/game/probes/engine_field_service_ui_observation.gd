extends "res://probes/engine_field_menu_observation.gd"

# Production field/service views: mapped input, finite layout samples and no gameplay setters.
var typography := OS.get_environment("SF2_FIELD_UI_TYPE") == "1"
const SETTINGS := preload("res://probes/settings_navigation.gd")

func type_sample(owner: String, page: String, expect_large: bool = true) -> void:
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
        var hint := String(label.name) in ["Hint", "PartyHint", "ReadHint"]
        if expect_large:
            check(font_size == (29 if hint else 36), page + " role " + String(label.name) + " " + str(font_size))
        elif hint:
            check(font_size == 24, page + " standard hint")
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
    if not expect_large: check(sizes.has(30) and not sizes.has(36), page + " standard body variants")
    samples.append({"label":page,"sizes":sizes,"client":str(root.size),
        "canvas":str(view.get_viewport().get_visible_rect().size),"reading":reading})

func installed_large() -> bool:
    return JSON.parse_string(host.call("ReadSettingsHostObservationJson")).applied.LargeText

func display_settings() -> Node:
    await SETTINGS.tap(self, "menu")
    var button := host.find_child("SystemSettings", true, false) as Control
    check(button != null, "installed Menu binding opens Settings entry")
    if button == null: return null
    var bounds := button.get_global_rect()
    await click({"x":bounds.position.x,"y":bounds.position.y,"width":bounds.size.x,"height":bounds.size.y})
    var settings := host.find_child("SettingsView", true, false)
    check(await SETTINGS.setting(settings, "large-text"), "settings Display offers Large text")
    return settings

func reading_preference() -> void:
    var settings := await display_settings()
    if settings == null: return
    await SETTINGS.tap(self, "confirm")
    check(installed_large(), "draft toggle leaves the installed setting On")
    await SETTINGS.tap(self, "cancel") # Display -> settings root.
    check(await SETTINGS.row(settings, "apply"), "Apply is reachable")
    await SETTINGS.tap(self, "confirm")
    await SETTINGS.tap(self, "menu")
    check(not installed_large(), "Apply installs Off")
    var preferences := OS.get_environment("SF2_SAVE_ROOT").path_join(OS.get_environment("SF2_SAVE_NAMESPACE")).path_join("sf2-preferences/input.json")
    check(FileAccess.file_exists(preferences) and not JSON.parse_string(FileAccess.get_file_as_string(preferences)).largeText,
        "Off is persisted through ordinary Apply")
    await press(back_key); await root_focus(0); await press(confirm_key)
    type_sample("PartyStatus", "Applied Off member", false)
    await press(back_key); await press(back_key)
    settings = await display_settings()
    if settings == null: return
    await SETTINGS.tap(self, "spell")
    check(JSON.parse_string(settings.call("ReadSettingsObservationJson")).draft.LargeText
        and not installed_large(), "Display reset stages On")
    await SETTINGS.tap(self, "cancel"); await SETTINGS.tap(self, "cancel"); await SETTINGS.tap(self, "menu")
    check(not installed_large() and not JSON.parse_string(FileAccess.get_file_as_string(preferences)).largeText,
        "Cancel retains applied and persisted Off")
    settings = await display_settings()
    if settings == null: return
    await SETTINGS.tap(self, "spell"); await SETTINGS.tap(self, "cancel")
    check(await SETTINGS.row(settings, "apply"), "Apply after Display reset")
    await SETTINGS.tap(self, "confirm"); await SETTINGS.tap(self, "menu")
    check(installed_large() and JSON.parse_string(FileAccess.get_file_as_string(preferences)).largeText, "reset Apply persists On")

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
    check(rect.x >= 31 and rect.y >= 31 and rect.x + rect.width <= view.get_viewport().get_visible_rect().size.x - 31
        and rect.y + rect.height <= view.get_viewport().get_visible_rect().size.y - 31, label + " safe bounds")

func choices(page: Dictionary, label: String) -> void:
    inside(page.rect, label)
    inside(page.hintRect, label + " input hint")
    check(page.readingRect.y + page.readingRect.height <= page.hintRect.y + 1 and not page.has("backRect"),
        label + " hint clears the choices without a navigation row")
    for row in page.rows:
        check(row.minimumHeight <= row.rect.height + 1, label + " full row reading")
        check(row.textRect.x - row.rect.x == 88, label + " fixed marker/icon columns")

func commands(menu: Dictionary, label: String) -> void:
    inside(menu.rect, label)
    check(menu.rect.x >= view.get_viewport().get_visible_rect().size.x - 592, label + " right service region")
    var y: float = -1
    for row in menu.list.rows:
        check(row.rect.y > y and row.rect.height >= 80, label + " ordered tall rows")
        y = row.rect.y
        check(row.labelRect.x - row.rect.x == 108, label + " fixed caption column")
        if OS.get_environment("SF2_FIELD_UI_ART") == "1": check(row.art.mounted, label + " required original command art")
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
    if typography: await reading_preference()
    var initial := state()
    await press(back_key)
    commands(state().fieldMenu.menu, "field root")
    type_sample("FieldMenu", "Field root On")
    var tick = state().simulationTick
    await frames(15)
    check(state().simulationTick == tick, "field command list pauses ordinary time")
    await root_focus(1); await press(confirm_key)
    var party: Dictionary = state("magic-member").partyStatus
    type_sample("PartyStatus", "Field member On")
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
    var visible := shop.find_children("Hint", "Label", true, false).filter(func(c): return c.is_visible_in_tree())
    check(visible.size() == 1, label + " has one visible input hint")
    if visible.size() != 1: return
    var hint := visible[0] as Label
    check(hint.get_theme_font_size("font_size") == (29 if installed_large() else 24) and hint.text == state().shop.hint,
        label + " active mapped keys use the operation hint size")
    check((not "未翻译" in hint.text) and (not "untranslated" in hint.text.to_lower()),
        label + " controls contain no translation notice")
    samples.append({"label":label + "-hint", "text":hint.text, "size":hint.get_theme_font_size("font_size"),
        "lines":hint.get_line_count(), "rect":str(hint.get_global_rect())})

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
    var keyboard_hint: String = quoted.shop.hint
    await pad(JOY_BUTTON_GUIDE)
    var current := state()
    check(current.shop.hint != keyboard_hint and current.shop.wait == quoted.shop.wait and
        current.shop.index == quoted.shop.index and signature(current) == signature(quoted), "inert pad changes only offer hints")
    var motion := InputEventMouseMotion.new(); motion.position = Vector2(80,80); motion.relative = Vector2(16,0)
    Input.parse_input_event(motion); await frames(4)
    check(state().shop.hint == keyboard_hint and state().shop.wait == quoted.shop.wait, "mouse restores quote cues without submitting")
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

func click_client_row(rect: Dictionary) -> void:
    var client := root.get_final_transform() * point(rect)
    check(Rect2(Vector2.ZERO, root.size).has_point(client), "projected click is inside client")
    await click({"x":client.x,"y":client.y,"width":0,"height":0})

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
    check(slots.size() == 4 and repair.shop.pack.rows.size() == 4, "Repair presents four numbered slots")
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
    var quit_button := host.find_child("SystemQuit", true, false) as Control
    check(quit_button != null, "Quit action exposed by the ordinary host")
    if quit_button == null: return
    var rect := quit_button.get_global_rect()
    await click_client_row({"x":rect.position.x,"y":rect.position.y,"width":rect.size.x,"height":rect.size.y})
    var confirmation := host.find_child("SaveSlotView", true, false)
    check(confirmation != null, "Quit opens ordinary confirmation")
    if confirmation == null: return
    await SETTINGS.tap(self, "down")
    samples.append({"label":"ordinary Quit confirmation mounted"})
    # The real Quit command ends the SceneTree before the usual report writer.
    var file := FileAccess.open(OS.get_environment("SF2_FIELD_MENU_OUTPUT"), FileAccess.WRITE)
    file.store_string(JSON.stringify({"pass":failures.is_empty(),"case":mode,"elapsedMs":Time.get_ticks_msec()-began,
        "failures":failures,"samples":samples}, "\t"))
    file.close()
    await SETTINGS.tap(self, "confirm")
    check(false, "ordinary Quit did not terminate the tree")

func caravan_page(label: String, expected_phase: int, four_slots: bool = false) -> bool:
    var entry: Dictionary = state().caravan
    var open: bool = entry.visible and entry.wait != null and int(entry.wait.Phase) == expected_phase
    check(open, label + " reaches real Caravan phase " + str(expected_phase))
    if not open: return false
    var before := failures.size()
    choices(entry.page, label)
    if four_slots: check(entry.pack.visible and entry.pack.rows.size() == 4, label + " four-slot pack")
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
    await click_client_row(entered.caravan.page.rows[0].rect)
    if not caravan_page("Join from reserve", 1, true): return
    await press(back_key)
    if not caravan_page("Back to Caravan from Join", 0): return
    check(state().caravan.index == 0, "Join restores root focus")
    await press(KEY_DOWN); await press(confirm_key)
    if not caravan_page("Depot actions", 5): return
    await press(KEY_DOWN); await press(confirm_key); await press(confirm_key)
    if not caravan_page("Depot donor slots", 7, true): return
    await press(back_key); await press(back_key); await press(back_key)
    if not caravan_page("Back to Caravan from Depot", 0): return
    check(state().caravan.index == 1, "Depot restores root focus")
    await press(KEY_DOWN)
    await caravan_give_and_exit(entered)

func caravan_give_and_exit(entered: Dictionary) -> void:
    await press(confirm_key)
    if not caravan_page("Caravan Item actions", 14): return
    await press(KEY_DOWN); await press(confirm_key); await press(confirm_key)
    if not caravan_page("Caravan Give slots", 16, true): return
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
    if mode == "shop-type-followup":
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
