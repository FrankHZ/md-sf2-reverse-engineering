extends SceneTree

# Real draws and ordinary debug-port input on the observer's hidden native desktop.
var host: Node
var field: Node
var peer := StreamPeerTCP.new()
var reply_bytes := PackedByteArray()
var samples: Array = []
var failure := ""
var identity: Dictionary
var quit_confirmed := false
var output := OS.get_environment("SF2_SHRINE_OBSERVATION_OUTPUT")
var mode := OS.get_environment("SF2_SHRINE_OBSERVATION_MODE")
var port := int(OS.get_environment("SF2_DEBUG_PORT"))

func _initialize() -> void:
    call_deferred("run")

func request(command: String) -> Dictionary:
    if peer.put_data((command + "\n").to_utf8_buffer()) != OK:
        return {"ok":false,"error":"write"}
    var deadline := Time.get_ticks_msec() + 5000
    while Time.get_ticks_msec() < deadline:
        await process_frame
        peer.poll()
        var count := peer.get_available_bytes()
        if count == 0: continue
        var bytes := peer.get_data(count)
        if bytes[0] != OK: break
        reply_bytes.append_array(bytes[1])
        var end := reply_bytes.find(10)
        if end >= 0:
            var value: Variant = JSON.parse_string(reply_bytes.slice(0,end).get_string_from_utf8())
            reply_bytes = reply_bytes.slice(end + 1)
            if value is Dictionary: return value
            break
    return {"ok":false,"error":"read: " + command}

func require(condition: bool, message: String) -> bool:
    if not condition and failure.is_empty(): failure = message
    return condition

func send(command: String) -> bool:
    var reply := await request(command)
    return require(reply.ok, command + " " + str(reply.get("error", "")))

func state() -> Dictionary:
    field = host.get_node_or_null("ExplorationSessionView")
    if field == null: return {}
    return field.call("ReadCaptureState", false, false)

func position_of(s: Dictionary) -> Vector2i:
    var player: Dictionary = s.entities[0]
    return Vector2i(roundi(player.x / 384.0), roundi(player.y / 384.0))

func wait_for_input(map_name: String, at: Vector2i) -> bool:
    var last: Dictionary
    var deadline := Time.get_ticks_msec() + 5000
    while Time.get_ticks_msec() < deadline:
        await process_frame
        last = state()
        if last.is_empty(): continue
        if not require(last.failure == null, "field error: " + str(last.failure)): return false
        if last.canWaitAtInput and last.map == map_name and position_of(last) == at:
            return true
    return require(false, "Expected %s %s, got %s %s (%s)" %
        [map_name, at, last.get("map"), position_of(last) if not last.is_empty() else null, last.get("wait")])

func sample(label: String, region: Rect2i) -> Dictionary:
    field.call("ReadObservationJson")
    var at: int = field.call("ObserveLayoutRegion", region.position.x, region.position.y,
        region.size.x, region.size.y)
    var deadline := Time.get_ticks_msec() + 4000
    while Time.get_ticks_msec() < deadline:
        await process_frame
        var current := state()
        var result: Dictionary = field.call("ReadLayoutRegion", region.position.x, region.position.y,
            region.size.x, region.size.y)
        var camera = current.cameraProjection
        var draw = result.draw
        if draw == null or draw.request != at or camera == null or camera.token != current.token or \
                camera.width != root.size.x or camera.height != root.size.y:
            continue
        if not require(not draw.overflow and current.failure == null, label + " draw error"): return {}
        var picks: Array = []
        for use in draw.uses:
            for key in ["selector", "resourceIdentity", "subject", "textureWidth", "textureHeight"]:
                use.erase(key)
            picks.append(use)
        camera.erase("occlusionDraws")
        var client := DisplayServer.window_get_size(root.get_window_id())
        var observed := {"label":label, "size":[root.size.x,root.size.y],
            "client":[client.x,client.y], "viewport":[camera.width,camera.height],
            "dpi":DisplayServer.screen_get_dpi(root.current_screen), "map":current.map,
            "position":position_of(current), "flags":current.flags, "wait":current.wait,
            "cursor":current.cursor, "token":current.token, "textId":current.textId, "camera":camera, "uses":picks}
        samples.append(observed)
        field.call("StopLayoutObservation")
        return observed
    field.call("StopLayoutObservation")
    require(false, label + " draw timeout")
    return {}

func uses_block(row: Dictionary, layer: String, x: int, y: int, block: int) -> bool:
    return row.uses.any(func(u): return u.layer == layer and u.sourceX == x and u.sourceY == y and u.block == block)

func room_sample(size: Vector2i) -> bool:
    root.size = size
    for frame in range(10): await process_frame
    var suffix := str(size.x)
    var rear := await sample("main-rear-" + suffix, Rect2i(13,26,17,11))
    if rear.is_empty(): return false
    var cam: Dictionary = rear.camera
    if not require(cam.logicalView.Area.BackgroundY == 26 and cam.logicalView.Area.ParallaxBX == 128 and
            cam.logicalView.Area.ParallaxBY == 128 and cam.background.draws > 0 and
            is_equal_approx(cam.background.x, cam.foreground.x / 2) and
            is_equal_approx(cam.background.y, cam.foreground.y / 2 + 624),
            "Main camera retains independent half-speed B"): return false
    var foreign: bool = rear.uses.any(func(u): return (u.layer == "background" and u.sourceX >= 21 and
        u.sourceX <= 27 and u.sourceY >= 27 and u.sourceY <= 30 and u.block != 118))
    if mode == "baseline" and size.x > 3000:
        if not require(foreign and uses_block(rear, "background", 26, 28, 128),
                "Wide baseline draws corridor stair (26,28) on B"): return false
    elif not require(not foreign, "Corridor architecture must stay off main-room B"): return false
    return require(rear.uses.any(func(u): return (u.layer == "background" and
        u.sourceX < 19 and u.sourceY >= 32 and u.block != 118)), "Actual shrine background retains its art")

func move_route(start: Vector2i, steps: Array, target_map: String, target: Vector2i) -> bool:
    var at := start
    for step in steps:
        if not await send("field " + step[0]): return false
        at = step[1]
        if not await wait_for_input(step[2] if step.size() > 2 else "map-34", at): return false
    return require(state().map == target_map and at == target, "Expected route destination")

func route_to_corridor() -> bool:
    var steps: Array = []
    for x in range(14,21): steps.append(["right",Vector2i(x,31-x)])
    steps.append_array([["right",Vector2i(21,11)],["up",Vector2i(21,10)],["left",Vector2i(20,9)],
        ["left",Vector2i(19,8)],["up",Vector2i(19,7)]])
    for x in range(20,24): steps.append(["right",Vector2i(x,26-x)])
    steps.append(["right",Vector2i(22,29)])
    if not await move_route(Vector2i(13,18), steps, "map-34", Vector2i(22,29)): return false
    var corridor := await sample("corridor-entry", Rect2i(20,27,9,4))
    if corridor.is_empty() or not require(corridor.camera.logicalView.Area.MinX == 19 and
            uses_block(corridor, "background", 26, 28, 128),
            "Same stair is rendered in the actual corridor"): return false
    if not await move_route(Vector2i(22,29), [["right",Vector2i(23,29)],["left",Vector2i(24,2)]],
            "map-34", Vector2i(24,2)): return false
    var main := await sample("main-return-stair", Rect2i(19,0,8,8))
    if main.is_empty() or not require(main.camera.logicalView.Area.MinX == 0 and
            uses_block(main, "foreground", 24, 2, 4), "Legal main-room staircase remains on A"): return false
    if not await move_route(Vector2i(24,2), [["left",Vector2i(23,3)],["right",Vector2i(22,29)],
            ["right",Vector2i(23,29)],["right",Vector2i(24,29)],["right",Vector2i(25,29)],
            ["right",Vector2i(9,5),"map-33"]], "map-33", Vector2i(9,5)): return false
    var mansion := await sample("mansion-return", Rect2i(5,4,10,8))
    if not require(not mansion.is_empty() and mansion.camera.background.draws > 0 and
            mansion.camera.actors.any(func(a): return a.entity == "entity-0" and a.visible),
            "Ordinary return remounts visible mansion control"): return false
    if not await send("field right") or not await wait_for_input("map-33", Vector2i(10,5)): return false
    return not (await sample("mansion-next-step", Rect2i(5,4,10,8))).is_empty()

func observe_route() -> bool:
    if not await room_sample(Vector2i(1920,1080)): return false
    if not await room_sample(Vector2i(3586,2115)): return false
    if mode == "baseline": return true
    if mode == "consultation" or mode.begins_with("upper-edge"): return await observe_consultation()
    return await route_to_corridor()

func observe_consultation() -> bool:
    var steps := [
        ["left",Vector2i(12,19)],["left",Vector2i(11,20)],["left",Vector2i(10,20)],
        ["up",Vector2i(10,19)],["up",Vector2i(10,18)],["left",Vector2i(9,18)],["left",Vector2i(8,18)],
        ["up",Vector2i(8,17)],["up",Vector2i(8,16)],["left",Vector2i(7,16)],
        ["up",Vector2i(7,15)],["up",Vector2i(7,14)],
    ]
    if not await move_route(Vector2i(13,18), steps, "map-34", Vector2i(7,14)): return false
    if not await send("field up"): return false
    var framed := false
    var returned := false
    var upper_edge := mode.begins_with("upper-edge")
    var current: Dictionary
    var deadline := Time.get_ticks_msec() + 180000
    while Time.get_ticks_msec() < deadline:
        await process_frame
        current = state()
        if not require(current.failure == null, "Consultation failure: " + str(current.failure)): return false
        if 784 in current.flags and 802 in current.flags and current.canWaitAtInput:
            returned = true
            break
        if not framed and upper_edge and current.textId == 3207 and current.cursor != null and \
                current.cursor.Program == "cs-5b6c0" and current.cursor.Instruction == 5 and \
                current.logicalView != null and current.logicalView.TargetSlot == null and current.token != null:
            if not await observe_upper_edge(current): return false
            framed = true
            continue
        if not framed and not upper_edge and current.logicalView != null and current.logicalView.TargetSlot == null and current.canWaitForText:
            var scene := await sample("consultation-explicit-camera", Rect2i(13,26,17,11))
            if scene.is_empty(): return false
            var camera: Dictionary = scene.camera
            if not require(camera.targetSlot == null and camera.foreground.draws > 0 and camera.background.draws > 0 and
                    784 not in scene.flags and 802 not in scene.flags, "Explicit consultation camera and pre-return flags"):
                return false
            if not require(not scene.uses.any(func(u): return (u.layer == "background" and
                    u.sourceX >= 19 and u.sourceY >= 25 and u.sourceY <= 34)),
                    "Explicit camera excludes corridor source"):
                return false
            framed = true
        # Reveal or advance the displayed page as well as acknowledging engine text input.
        if upper_edge and not framed and current.textId == 3207:
            continue
        if current.canWaitForText or current.wait in ["FieldTextWait", "W1TextWait"]:
            if not await send("story confirm"): return false
            await create_timer(0.05).timeout
    if not require(framed and returned, "Consultation deadline at %s (%s)" % [current.get("cursor"), current.get("wait")]):
        return false
    var after := await sample("consultation-return", Rect2i(5,8,5,5))
    return require(not after.is_empty() and 784 in after.flags and 802 in after.flags, "Caller result persists")

func observe_upper_edge(initial: Dictionary) -> bool:
    for size in [Vector2i(1920,1080), Vector2i(3586,2115)]:
        root.size = size
        for frame in range(10): await process_frame
        var row := await sample("consultation-upper-" + str(size.x), Rect2i(0,23,24,9))
        if row.is_empty(): return false
        if not require(row.map == "map-34" and row.position == Vector2i(7,13) and
                row.token == initial.token and row.cursor == initial.cursor and row.textId == 3207 and
                row.camera.targetSlot == null and row.flags == initial.flags and
                784 not in row.flags and 802 not in row.flags, "Resize retains first consultation wait"):
            return false
        if not require(uses_block(row, "background", 1, 30, 132), "Legal consultation rear remains visible"):
            return false
        var early_rear: bool = row.uses.any(func(u): return u.layer == "background" and u.sourceY < 26)
        if mode == "upper-edge-baseline" and size.x > 3000:
            if not require(early_rear and uses_block(row, "background", 0, 24, 49),
                    "Wide baseline draws main-area storage on B"): return false
        elif not require(not early_rear, "B does not submit rows before its packed storage"): return false
        if not require(not row.uses.any(func(u): return (u.layer == "background" and
                u.sourceX >= 19 and u.sourceY >= 25)), "Consultation excludes the separate corridor"):
            return false
    return true

func run() -> void:
    host = (load("res://Main.tscn") as PackedScene).instantiate()
    root.add_child(host)
    peer.connect_to_host("127.0.0.1", port)
    var deadline := Time.get_ticks_msec() + 15000
    while Time.get_ticks_msec() < deadline:
        await process_frame
        peer.poll()
        if peer.get_status() == StreamPeerTCP.STATUS_CONNECTED: break
    if require(peer.get_status() == StreamPeerTCP.STATUS_CONNECTED, "Debug listener unavailable"):
        var hello := await request("hello")
        if require(hello.ok and hello.data.version == 2 and hello.data.pid == OS.get_process_id() and
                not hello.data.exported, "Debug hello identifies the actual native host"):
            identity = hello.data
        if await wait_for_input("map-34", Vector2i(13,18)):
            var initial := state()
            if require(783 in initial.flags and 784 not in initial.flags and 802 not in initial.flags,
                    "Restored pre-consultation field flags"):
                await observe_route()
    var settle_deadline := Time.get_ticks_msec() + 5000
    while field != null and state().get("canWaitAtInput", false) and not state().get("settledFieldEntry", false):
        if Time.get_ticks_msec() > settle_deadline: break
        await process_frame
    if field != null and state().get("settledFieldEntry", false):
        if await send("menu open"):
            if await send("menu up") and await send("menu confirm"):
                var slots := await request("observe slots")
                if require(slots.ok and slots.data != null and slots.data.state == "confirm-quit",
                        "Ordinary Quit confirmation"):
                    quit_confirmed = true
                    write_result()
                    if await send("menu down") and await send("menu confirm"):
                        return
    write_result()
    quit(1)

func write_result() -> void:
    var file := FileAccess.open(output, FileAccess.WRITE)
    if file == null:
        push_error("Cannot write shrine receipt")
        return
    file.store_string(JSON.stringify({"mode":mode,"failure":failure,"hello":identity,
        "quitPrompt":quit_confirmed,"samples":samples}))
    file.close()
