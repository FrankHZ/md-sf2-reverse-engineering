"""Short native campaign cases. See mid-late-showcase-e2e.md for isolated profiles."""

import argparse
import json
import os
import sys
import threading
import time
from pathlib import Path
from uuid import UUID

from debug_client import Identity, connect
from mid_late_showcase_routes import STARTS
from pre_voyage_showcase import movement, observe, require, wait
from pre_voyage_showcase_field import confirm_battle_reading, field_tile, mark, player, walk
from pre_voyage_showcase_journey import (
    choose_entry_action,
    open_menu,
    preparation,
    publish,
    quit_game,
    select,
)

ROOT = Path(__file__).resolve().parents[2]


def scratch(case):
    issue = "issue3061-prism-showcase" if case == "prism" else "issue2859-mid-late-showcase-e2e"
    return ROOT / "local" / issue


# v2 cannot activate Assist or Debug. Borrow the existing ordinary key helper
# for exactly these two Settings rows. The empty-host mount runs once at Title.
HOST = """extends "res://probes/host_ui_observation.gd"

func _initialize() -> void:
    call_deferred("run")

func watch_result(node: Node) -> void:
    if node.has_signal("SessionResultObserved"):
        node.connect("SessionResultObserved", func(raw: String):
            if not "debug-battle-victory" in raw: return
            for event in JSON.parse_string(raw).observations:
                if event.Kind == "debug-battle-victory":
                    print("ASSIST ", event.Sequence, " ", Engine.get_process_frames()))

func run() -> void:
    node_added.connect(watch_result)
    host = load("res://Main.tscn").instantiate()
    root.add_child(host)
    var start := OS.get_environment("SF2_HOST_UI_START")
    if not start.is_empty():
        var entry := "ReadEntryObservationJson"
        while observation(find("SessionEntryView"), entry).get("stage") != "title":
            await frames()
        var admitted = host.call("StartPreVoyageLocalizationObservation", start)
        print("LANDING ", admitted)
        if admitted != "started":
            quit(2)
            return
    var marker := OS.get_environment("SF2_SHOWCASE_SETTING")
    var previous := ""
    while true:
        await create_timer(0.1).timeout
        if find("SettingsView") == null or not FileAccess.file_exists(marker): continue
        var request := FileAccess.get_file_as_string(marker)
        if request == previous: continue
        previous = request
        var victory := request.ends_with(" victory")
        if not victory and not request.ends_with(" battle-animations"): continue
        if settings().focus != ("debug" if victory else "assist"): continue
        await key(KEY_ENTER)
        await key(KEY_DOWN)
        if not victory: await key(KEY_DOWN)
        if settings().get("focus") != ("victory" if victory else "battle-animations"):
            push_error("unexpected setting")
            continue
        await key(KEY_RIGHT)
        await key(KEY_ESCAPE)
        print("SETTINGS ", request)
"""


def launch(run, first, compact):
    import debug_desktop

    sys.path.insert(0, str(ROOT / "src"))
    from debug_identity import bind_readers, reader_environment

    from sf2tool.bounded_process import _WindowsJobObject
    from sf2tool.dotnet_environment import shared_dotnet_environment

    require(run.is_absolute(), "absolute run directory required")
    require(
        not any(
            (p / ".git").exists() or p.is_junction() or p.is_symlink() for p in (run, *run.parents)
        ),
        "select external disposable logs",
    )
    run.mkdir(parents=True)
    env = shared_dotnet_environment(os.environ, ROOT)
    bind_readers(env, reader_environment())
    (run / "launch").write_text(env["SF2_DEBUG_LAUNCH"], encoding="ascii")
    env.pop("SF2_HOST_UI_START", None)
    env["SF2_SAVE_ROOT"] = str(run.parent / "saves")
    env["SF2_SAVE_NAMESPACE"] = "issue2859"
    env["SF2_DEBUG_BACKGROUND_CLOCK"] = "1"
    profile = run.parent / "saves" / "issue2859"
    work = scratch(first) / run.name
    work.mkdir(parents=True)
    for key in ("TEMP", "APPDATA", "LOCALAPPDATA"):
        (work / key).mkdir()
        env[key] = str(work / key)
    env["TMP"] = env["TEMP"]
    if first:
        profile.mkdir(parents=True)
        prefs = profile / "sf2-preferences"
        prefs.mkdir()
        (prefs / "input.json").write_text(
            json.dumps(
                {
                    "formatVersion": 1,
                    "language": "zh-CN",
                    "runInBackground": True,
                    "textMode": "instant",
                    "graphicsMode": "original",
                    "battleAnimations": not compact,
                }
            ),
            encoding="utf-8",
        )
        start = work / "landing.json"
        start.write_text(json.dumps(STARTS[first]), encoding="utf-8")
        env["SF2_HOST_UI_START"] = str(start)
    else:
        require((profile / "sf2-opening").is_dir(), "need this journey's numbered saves")
    env["SF2_SHOWCASE_SETTING"] = str(work / "setting")
    script = work / "journey.gd"
    script.write_text(HOST, encoding="utf-8")
    configured = Path(env["GODOT_BIN"])
    engine = configured.with_name(configured.name.replace("_console.exe", ".exe"))
    game = ROOT / "remake/game"
    command = [
        str(engine),
        "--path",
        str(game),
        "--audio-driver",
        "Dummy",
        "--resolution",
        "1920x1080",
        "--script",
        str(script),
    ]
    evidence = {}

    def own(handle, pid):
        job = _WindowsJobObject.from_created_process(handle, pid, memory_limit_bytes=4 * 2**30)
        (work / "pid").write_text(str(pid), encoding="ascii")
        print("native", pid, flush=True)
        return job

    stop = threading.Event()

    def watch_ending():
        # #2863 throws repeatedly outside the session failure projection.
        with (run / "stderr.log").open("rb") as errors:
            while not stop.wait(1):
                if b"BonusBattleEntry.Consume" in errors.read(65536):
                    print("Bonus entry exception, stopping owned Job (#2863)", flush=True)
                    stop.set()

    with (run / "stdout.log").open("xb") as out, (run / "stderr.log").open("xb") as err:
        if first == "bedside":
            threading.Thread(target=watch_ending, daemon=True).start()
        try:
            return debug_desktop.run_background(
                command,
                game,
                env,
                out,
                err,
                own_suspended=own,
                timeout=1800,
                stop_event=stop,
                exit_evidence=evidence,
            )
        finally:
            stop.set()
            (run / "exit.json").write_text(json.dumps(evidence), encoding="utf-8")


def inherited(state):
    keys = (
        "map",
        "flags",
        "gold",
        "egressMap",
        "raftBerth",
        "travelMode",
        "party",
        "partyLists",
        "itemCustody",
        "stepCounter",
    )
    return {**{k: state[k] for k in keys}, "pose": [*field_tile(state), player(state)["facing"]]}


def save(client, slot, witness):
    state = wait(client, "state", lambda s: s.get("settledFieldEntry"), "saveable field")
    with witness.open("x", encoding="utf-8") as output:
        json.dump(
            {
                "pid": client.request("hello")["data"]["pid"],
                "session": state["sessionId"],
                "state": inherited(state),
            },
            output,
        )
    open_menu(client)
    select(client, "host", "menuSelection", 0)
    client.request("menu confirm")
    # Each first launch exclusively creates its own empty profile.
    publish(client, slot, quit_after=True)


def resume(client, slot, witness):
    if observe(client, "host")["opening"]["active"]:
        client.request("opening skip")
    wait(client, "host", lambda h: (h.get("entry") or {}).get("stage") == "title", "Title")
    client.request("menu confirm")
    wait(client, "host", lambda h: (h.get("entry") or {}).get("stage") == "dialogue", "Witch")
    client.request("witch skip")
    wait(client, "host", lambda h: (h.get("entry") or {}).get("stage") == "menu", "Witch menu")
    choose_entry_action(client, "Continue")
    for text in (225, 226, 224):
        wait(
            client,
            "host",
            lambda h, text=text: (h.get("entry") or {}).get("continueText") == text,
            str(text),
        )
        client.request("menu confirm")
        if text == 225:
            slots = wait(client, "slots", lambda s: s.get("state") == "continue-slots", "slots")
            index = next(
                i
                for i, t in enumerate(slots["choices"])
                if t.startswith((f"槽位 {slot} ", f"Slot {slot} "))
            )
            select(client, "slots", "selected", index)
            client.request("menu confirm")
    state = wait(client, "state", lambda s: s.get("settledFieldEntry"), "restored field")
    before = json.loads(witness.read_text(encoding="utf-8"))
    require(
        client.request("hello")["data"]["pid"] != before["pid"]
        and state["sessionId"] != before["session"],
        "fresh process and session",
    )
    after = inherited(state)
    changed = [key for key in after if after[key] != before["state"][key]]
    require(not changed, f"slot {slot} changed {changed}")
    mark(client, "cold Continue", slot=slot, map=state["map"], pose=after["pose"])


def directions(client, keys):
    riding = False
    for key in keys:
        action = dict(l="left", u="up", r="right", d="down", i="interact")[key]
        client.request("field " + action)
        state = settle_field(client, action)
        if state.get("travelMode") == "Caravan" and not riding:
            mark(client, "riding", tile=field_tile(state))
        riding = state.get("travelMode") == "Caravan"
    return state


def record_village(client):
    walk(client, (21, 8), "map-23")
    walk(client, (61, 5))
    state = directions(client, "u")
    require(field_tile(state) == (61, 4), "priest approach")
    client.request("field interact")
    for _ in range(150):
        state = observe(client, "state")
        if state["church"]["visible"] and not state["church"]["requiresRelease"]:
            break
        if state.get("canWaitForText") or state.get("wait") in {
            "FieldTextWait",
            "W1TextWait",
            "DialogueWait",
        }:
            client.request("story confirm")
        time.sleep(0.06)
    for _ in range(5):
        church = wait(
            client,
            "state",
            lambda s: s["church"]["page"] == "services" and not s["church"]["requiresRelease"],
            "services",
        )["church"]
        if church["index"] == 3:
            break
        client.request("menu down")
    require(church["commands"][3]["id"] == "Save" and church["index"] == 3, "Record")
    client.request("menu confirm")
    publish(client, 2)
    state = settle_field(client, "Record")
    require(state["egressMap"] == "map-23" and 399 in state["flags"], "refuge")


def village_exit(client):
    walk(client, (57, 3), "map-23")
    walk(client, (22, 29))
    return directions(client, "d")


def settings(client):
    open_menu(client)
    select(client, "host", "menuSelection", 2)
    client.request("menu confirm")
    return wait(client, "settings", lambda s: s.get("page") == "Root", "Settings")


def toggle(client, work, key, expected):
    option = "DebugAutoVictory" if key == "victory" else "BattleAnimations"
    first = settings(client)
    require(not first["readOnly"] and first["applied"][option] != expected, f"initial {option}")
    select(client, "settings", "focus", "debug" if key == "victory" else "assist")
    (work / "setting").write_text(f"{time.time_ns()} {key}", encoding="ascii")
    wait(
        client,
        "settings",
        lambda s: s.get("page") == "Root" and s["draft"][option] == expected,
        "ordinary toggle",
    )
    select(client, "settings", "focus", "apply")
    client.request("menu confirm")
    if not observe(client, "host")["systemMenu"]:
        raise ValueError(observe(client, "settings").get("message"))
    mark(client, option, enabled=expected)
    client.request("menu back")


def pay_egress(client, number):
    state = observe(client, "state")
    for _ in range(12):
        require(movement(state) and 400 + number in state["storyFlags"], "Movement")
        if state["actor"] == "ally-0":
            break
        client.request("battle confirm")
        wait(client, "state", lambda s: s.get("stage") == "ActionChoice", "Stay")
        client.request("battle stay")
        state = settle_field(client, "next turn")
    require(state["actor"] == "ally-0", "Bowie")
    client.request("battle confirm")
    for _ in range(4):
        if observe(client, "state")["menu"]["command"] == 1:
            break
        client.request("battle down")
    client.request("battle confirm")
    require(observe(client, "state")["menu"]["page"] == "Magic", "Magic")
    client.request("battle confirm")
    require(observe(client, "state")["target"] == "ally-0", "self")
    client.request("battle confirm")
    paid = wait(client, "state", lambda s: s["retreat"]["revealed"], "EGRESS")
    require(paid["retreat"]["paidMp"] == 8 and paid["actors"][0]["mp"] == 0, "payment")
    mark(client, "paid EGRESS", mp=paid["actors"][0]["mp"], text=paid["retreat"]["text"])
    client.request("battle confirm")
    return state


def retreat(client):
    state = pay_egress(client, 19)
    recovered = settle_field(client, "refuge")
    require(
        recovered["map"] == "map-23"
        and recovered["party"][0]["Mp"] == 8
        and recovered["gold"] == state["gold"]
        and 519 not in recovered["flags"]
        and {419, 469} <= set(recovered["flags"]),
        "retreat return",
    )
    require(movement(village_exit(client)), "re-entry")


def assist(client, work, number):
    state = observe(client, "state")
    flags = state.get("storyFlags", [])
    require(
        movement(state) and 400 + number in flags and 500 + number not in flags,
        f"Battle{number} entry",
    )
    client.request("battle confirm")
    choice = wait(client, "state", lambda s: s.get("stage") == "ActionChoice", "command")
    mark(
        client,
        "command before assistance",
        battle=number,
        actor=choice["actor"],
        board=choice["map"],
        gold=choice["gold"],
    )
    client.request("battle back")
    wait(client, "state", movement, "base")
    toggle(client, work, "victory", True)
    state = settle_field(client, f"Battle{number} outcome", timeout=360)
    require(
        state.get("canWaitAtInput")
        and 500 + number in state["flags"]
        and 400 + number not in state["flags"],
        "victory return",
    )
    wait(client, "state", lambda s: s.get("settledFieldEntry"), "settled return")
    toggle(client, work, "victory", False)
    mark(
        client,
        "field",
        map=state["map"],
        tile=field_tile(state),
        gold=state["gold"],
        guidance=state["guidance"]["objectiveKey"],
    )
    return state


def settle_field(client, label, timeout=300, choice=None):
    # Recruitment notices (e.g. 446) are DialogueWait with canWaitForText false.
    deadline = time.monotonic() + timeout
    while time.monotonic() < deadline:
        state = observe(client, "state")
        if movement(state) or state.get("canWaitAtInput") and not player(state)["moving"]:
            return state
        if state.get("wait") == "MandatoryItemWait":
            menu = state["mandatoryItem"]
            if menu.get("visible") and not menu.get("requiresRelease"):
                receipt = menu["preparation"]
                require(
                    not receipt.get("error")
                    and not receipt.get("AssetError")
                    and receipt["wait"]["Phase"] == 3,
                    "expected receipt, no discard",
                )
                mark(client, "mandatory receipt", header=menu["header"])
                client.request("menu confirm")
            time.sleep(0.2)
            continue
        if state.get("canWaitForChoice"):
            require(choice in ("yes", "no"), f"{label}: choice at {state.get('textId')}")
            client.request("story left" if choice == "yes" else "story right")
            client.request("story confirm")
            choice = None
            continue
        if state.get("canWaitForText") or state.get("wait") in {
            "DialogueWait",
            "W1TextWait",
            "FieldTextWait",
            "FieldSearchWait",
            "MusicWait",
        }:
            if state["wait"] == "FieldSearchWait":
                time.sleep(0.35)
            try:
                client.request("story confirm")
            except ValueError as error:
                if str(error) != "action-unavailable":
                    raise
        elif (state.get("pacing") or {}).get("reading"):
            confirm_battle_reading(client)
        time.sleep(0.06)
    raise ValueError(f"{label}: {state.get('map')} {state.get('wait')} {state.get('textId')}")


def search(client):
    client.request("field back")
    for _ in range(6):
        menu = wait(
            client,
            "state",
            lambda s: s["fieldMenu"]["visible"] and not s["fieldMenu"]["requiresRelease"],
            "field menu",
        )["fieldMenu"]
        if menu["index"] == 3:
            break
        client.request("menu down")
    require(menu["index"] == 3, "Search")
    client.request("menu confirm")


def chest(client, flag):
    search(client)
    state = wait(client, "state", lambda s: s.get("wait") == "FieldSearchWait", "Search")
    result = state["search"]
    require(result["Receipt"]["Flag"] == flag and result["Recipient"], f"receipt {flag}")
    mark(
        client, "chest", flag=flag, item=result["ItemWord"], recipient=result["Recipient"]["Value"]
    )
    state = settle_field(client, "pickup")
    require(flag in state["flags"], "held receipt")
    return state


def use_item(client, item):
    state = observe(client, "state")
    member, slot = next(
        (i, pos)
        for i, row in enumerate(state["partyLists"]["Joined"])
        for pos, word in enumerate(state["party"][row]["SourceLoadout"]["Items"])
        if word & 127 == item
    )
    client.request("field back")
    for _ in range(5):
        menu = wait(
            client,
            "state",
            lambda s: s["fieldMenu"]["visible"] and not s["fieldMenu"]["requiresRelease"],
            "field menu",
        )["fieldMenu"]
        if menu["index"] == 2:
            break
        client.request("menu down")
    require(menu["index"] == 2, "Item")
    client.request("menu confirm")
    wait(client, "state", lambda s: s["partyStatus"]["selectorOpen"], "item owner")
    for _ in range(31):
        if observe(client, "state")["partyStatus"]["index"] == member:
            break
        client.request("menu down")
    client.request("menu confirm")
    preparation(client, "item-actions")
    client.request("menu confirm")
    for _ in range(5):
        if preparation(client, "use-item")["index"] == slot:
            break
        client.request("menu down")
    require(preparation(client, "use-item")["index"] == slot, "held slot")
    client.request("menu confirm")
    mark(client, "item use", title=preparation(client, "confirm")["title"], item=item)
    client.request("menu confirm")


def approach(client, goal):
    """A marked step can give control to a battle or move the leader in a scene."""
    from pre_voyage_showcase_field import next_field_step

    state = settle_field(client, str(goal))
    origin = state["map"]
    layout = [
        word
        for y in range(0, 64, 4)
        for word in client.request(f"observe layout {y}")["data"]["words"]
    ]
    rejected = set()
    for _ in range(256):
        pos = field_tile(state)
        if pos == goal:
            return state
        key = next_field_step(layout, state, goal, rejected)
        client.request("field " + key)
        state = settle_field(client, key)
        if movement(state) or state["map"] != origin:
            return state
        if field_tile(state) == pos:
            rejected.add((pos, key))
    raise ValueError(f"unreached {goal} on {origin}")


def language(client, value):
    from pre_voyage_showcase_journey import change_display

    before = inherited(observe(client, "state"))
    applied = settings(client)["applied"]
    require(not applied["DebugAutoVictory"] and not applied["BattleAnimations"], "preferences")
    change_display(client, "Language", value, 0)
    client.request("menu back")
    state = wait(client, "state", lambda s: s["guidance"]["visible"], "guidance")
    require(inherited(state) == before, "settings preserved field")
    mark(client, "guidance", language=value, text=state["guidance"]["text"])


def holds(state, item):
    return any(
        word & 127 == item
        for row in state["party"]
        if int(row["Actor"]["Value"].split("-")[1]) in state["partyLists"]["Joined"]
        for word in row["SourceLoadout"]["Items"]
    )


def nazca(client, work):
    toggle(client, work, "battle-animations", False)
    directions(client, "l")
    state = assist(client, work, 34)
    require(holds(state, 113) and field_tile(state) == (28, 29), "Sky Orb")
    require(approach(client, (7, 7))["map"] == "map-37", "boarding")
    approach(client, (8, 11))
    directions(client, "u")
    client.request("field interact")
    wait(
        client, "state", lambda s: s.get("textId") == 3376 and s["displayLocale"] == "zh-CN", "Zynk"
    )
    settle_field(client, "Zynk")
    state = directions(client, "rl")
    require(field_tile(state) == (8, 11) and player(state)["facing"] == 2, "cockpit")
    use_item(client, 113)
    wait(
        client,
        "state",
        lambda s: s.get("textId") == 3375 and s["displayLocale"] == "zh-CN",
        "Orb use",
    )
    state = settle_field(client, "crash", timeout=360)
    require(
        state["map"] == "map-37"
        and field_tile(state) == (8, 12)
        and {436, 440, 442, 443, 999} <= set(state["flags"]),
        "crash landing",
    )
    require(field_tile(directions(client, "r")) == (9, 12), "post-crash movement")


def finale(client):
    start = time.monotonic()
    client.request("field up")
    question = wait(client, "state", lambda s: s.get("canWaitForChoice"), "bedside")
    require(question["textId"] == 4014 and question["displayLocale"] == "zh-CN", "4014")
    client.request("story left")
    client.request("story confirm")
    seen = set()
    while time.monotonic() - start < 1200:
        state = observe(client, "state")
        if movement(state) or state.get("stopReason") == "BattleEnded":
            mark(
                client,
                "bonus",
                seconds=int(time.monotonic() - start),
                board=state["map"],
                actor=state.get("actor"),
                outcome=state.get("outcome"),
            )
            return state
        for key in ("endingKiss", "endingCredits", "endingWitch"):
            draw = (state.get(key) or {}).get("draw")
            if draw and key not in seen:
                print(key, int(time.monotonic() - start), str(draw)[:155], flush=True)
                seen.add(key)
        key = state.get("wait"), state.get("textId")
        if key not in seen:
            print(
                key,
                state.get("map"),
                state.get("displayLocale"),
                int(time.monotonic() - start),
                flush=True,
            )
            seen.add(key)
        if state.get("canWaitForText") or state.get("wait") in {
            "DialogueWait",
            "W1TextWait",
            "FieldTextWait",
            "MusicWait",
        }:
            try:
                client.request("story confirm")
            except ValueError as error:
                if str(error) != "action-unavailable":
                    raise
        elif (state.get("pacing") or {}).get("reading"):
            confirm_battle_reading(client)
        time.sleep(0.32)
    raise ValueError("ending deadline")


def continue_case(client, work, logs, case):
    if case == "nazca":
        resume(client, 1, logs / "crash.json")
        require(field_tile(directions(client, "l")) == (8, 12), "restored deck")
    else:
        require(case == "village", "only village and nazca publish checkpoints")
        resume(client, 1, logs / "landing.json")
        require(directions(client, "lldddlllll")["map"] == "map-23", "village")
        record_village(client)
        toggle(client, work, "battle-animations", False)
        village_exit(client)
        language(client, "en")
        language(client, "zh-CN")
        directions(client, "ruull")
        retreat(client)
        assist(client, work, 19)
    quit_game(client, field=True)


def bedside(client, logs):
    completion = logs / "saves/issue2859/sf2-completion/ending.json"
    require(not completion.exists(), "fresh completion profile")
    client.request("field up")
    question = wait(client, "state", lambda s: s.get("canWaitForChoice"), "bedside No")
    require(question["textId"] == 4014 and question["displayLocale"] == "zh-CN", "4014")
    state = settle_field(client, "No", choice="no")
    require(field_tile(state) == (19, 52) and not completion.exists(), "No")
    require(field_tile(directions(client, "d")) == (19, 53), "leave zone")
    state = finale(client)
    require(
        json.loads(completion.read_text(encoding="utf-8"))
        == {"version": 1, "endingCompleted": True},
        "completion marker",
    )
    require(state["map"] == "map63" and 400 in state["storyFlags"], "bonus handoff")
    pay_egress(client, 0)
    slots = wait(client, "slots", lambda s: s.get("state") == "bonus-terminal", "terminal")
    require(slots["selected"] == 0 and len(slots["choices"]) == 2, "Return to Title")
    mark(client, "terminal", message=slots["message"], choices=slots["choices"])
    client.request("menu confirm")
    wait(client, "host", lambda h: (h.get("entry") or {}).get("stage") == "title", "Title")
    require(not observe(client, "state"), "session released")
    mark(client, "Title")
    client.request("menu confirm")
    wait(client, "host", lambda h: (h.get("entry") or {}).get("stage") == "dialogue", "Witch")
    client.request("witch skip")
    wait(client, "host", lambda h: (h.get("entry") or {}).get("stage") == "menu", "Witch menu")
    select_quit(client)


def select_quit(client):
    from pre_voyage_showcase_journey import submit_exit

    for _ in range(5):
        if observe(client, "host")["entry"]["selectedAction"] == "Quit":
            submit_exit(client)
            return
        client.request("menu down")
    raise ValueError("Witch Quit")


def tower(client):
    client.request("field interact")
    for _ in range(200):
        state = observe(client, "state")
        if state["church"]["visible"] and not state["church"]["requiresRelease"]:
            break
        if state.get("canWaitForText") or state.get("wait") in {"DialogueWait", "W1TextWait"}:
            client.request("story confirm")
        time.sleep(0.12)
    require(903 in state["flags"] and state["church"]["page"] == "services", "Creed")
    client.request("menu back")
    settle_field(client, "Church exit")
    state = directions(client, "d")
    require({441, 903, 904} <= set(state["flags"]), "tower guard")


def council(client):
    client.request("field interact")
    state = settle_field(client, "invitation", choice="no")
    require(981 not in state["flags"] and state["map"] == "map-3", "declined")
    client.request("field interact")
    state = settle_field(client, "council", choice="yes")
    require(
        981 in state["flags"] and 982 in state["flags"] and field_tile(state) == (29, 10), "council"
    )
    require(field_tile(directions(client, "d")) == (29, 11), "castle movement")


def play_field(client, work, case):
    if case == "tower":
        tower(client)
    elif case == "dojo":
        dojo(client)
    elif case == "sword":
        sword(client)
    elif case == "zeon":
        toggle(client, work, "battle-animations", False)
        directions(client, "u")
        state = assist(client, work, 43)
        require(state["map"] == "map-3" and field_tile(state) == (56, 3), "Granseal")
        require(field_tile(directions(client, "d")) == (56, 4), "ordinary town input")
    elif case == "council":
        council(client)
    else:
        raise ValueError(case)
    state = wait(client, "state", lambda s: s.get("settledFieldEntry"), case)
    mark(
        client,
        "result",
        case=case,
        map=state["map"],
        pose=field_tile(state),
        guidance=state["guidance"]["objectiveKey"],
        members=state["partyLists"],
    )


def dojo(client):
    state = directions(client, "u")
    # JoinForce rebuilds counted lists before writing the active bit.
    require({25, 57} <= set(state["flags"]) and 25 in state["partyLists"]["Joined"], "Sheela")
    walk(client, (6, 19))
    directions(client, "l")
    state = chest(client, 186)
    require(holds(state, 122), "Vigor Ball")
    require(field_tile(directions(client, "u")) == (6, 18), "leave chest")


def sword(client):
    state = directions(client, "d")
    require(901 in state["flags"] and field_tile(state) == (26, 19), "attraction")
    state = directions(client, "u")
    require(field_tile(state) == (39, 8), "passage")
    walk(client, (39, 3))
    directions(client, "i")
    search(client)
    state = settle_field(client, "sword receipt")
    require(902 in state["flags"] and holds(state, 67), "extraction")
    walk(client, (39, 9), "map-42")
    walk(client, (19, 16), "map-42")
    walk(client, (7, 15), "map-41")
    walk(client, (23, 15), "map-66")
    walk(client, (35, 28), "map-41")
    walk(client, (6, 8))
    use_item(client, 67)
    state = settle_field(client, "opening")
    require({28, 71, 930} <= set(state["flags"]) and holds(state, 67), "Lemon")
    require(directions(client, "u")["map"] == "map-28", "labyrinth")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=Path, help="fresh external run directory per process")
    parser.add_argument("action", choices=["first", "cold", "play"])
    parser.add_argument("case", choices=STARTS)
    parser.add_argument("--module", help="expected Debug adapter PE MVID for client actions")
    parser.add_argument("--compact", action="store_true", help="Prism with battle animations off")
    args = parser.parse_args()
    if args.compact and args.case != "prism":
        parser.error("--compact is for prism only")
    if args.action in ("first", "cold"):
        if args.action == "cold":
            require(args.case in {"village", "nazca"}, "case has no checkpoint")
        return launch(args.run, args.case if args.action == "first" else None, args.compact)
    require(bool(args.module), "play needs --module from the deployed adapter PE")
    work = scratch(args.case) / args.run.name
    expected = Identity(
        int((work / "pid").read_text(encoding="ascii")),
        UUID(args.module),
        UUID((args.run / "launch").read_text(encoding="ascii")),
    )
    with connect(int(os.environ["SF2_DEBUG_PORT"]), expected) as client:
        print(client.request("hello")["data"], flush=True)
        logs = args.run.parent
        start = work / "landing.json"
        if not start.exists():
            continue_case(client, work, logs, args.case)
            return
        require(json.loads(start.read_text(encoding="utf-8")) == STARTS[args.case], "case mismatch")
        if observe(client, "host")["opening"]["active"]:
            client.request("opening skip")
        if args.case == "prism":
            from mid_late_showcase_prism import prism

            prism(client, args.compact)
            return
        initial = STARTS[args.case]["start"]
        state = wait(
            client,
            "state",
            lambda s: s.get("map") == initial["map"] and s.get("settledFieldEntry"),
            "controlled approach",
        )
        pos = initial["position"]
        require(field_tile(state) == (pos["x"], pos["y"]) and state["gold"] == 60, "start")
        mark(client, args.case, pose=field_tile(state), members=state["partyLists"])
        if args.case == "village":
            require(field_tile(directions(client, "l")) == (55, 27), "first step")
            save(client, 1, logs / "landing.json")
        elif args.case == "nazca":
            nazca(client, work)
            save(client, 1, logs / "crash.json")
        elif args.case == "bedside":
            bedside(client, logs)
        else:
            play_field(client, work, args.case)
            quit_game(client, field=True)


if __name__ == "__main__":
    sys.exit(main())
