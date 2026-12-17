"""Battle36 from the selected campaign. Only player commands after the Title mount."""

import time

from pre_voyage_showcase import movement, observe, require, wait
from pre_voyage_showcase_journey import open_menu, select, submit_exit


def prism(client, compact):
    first = wait(client, "state", movement, "Battle36 movement")
    require(
        first["initializationPolicy"]["Declaration"] == "prism-showcase"
        and (first["map"], first["round"], first["actor"], first["previewX"], first["previewY"])
        == ("map53", 1, "ally-0", 19, 5),
        "wrong controlled formation",
    )
    for x in range(18, 14, -1):
        client.request("battle left")
        wait(
            client,
            "state",
            lambda s, x=x: movement(s) and (s["previewX"], s["previewY"]) == (x, 5),
            "west preview",
        )
    actions(client)
    client.request("battle stay")
    watch_shot(client, first["turnOrder"], compact)
    after = wait(client, "state", movement, "next turn")
    require(
        after["sessionId"] == first["sessionId"]
        and after["round"] == 2
        and after["actor"] == "ally-0",
        "expected Bowie's next turn",
    )
    actions(client)
    print("Round 2 Bowie Main", flush=True)
    client.request("battle back")
    wait(client, "state", movement, "back to movement")

    # The current System menu includes Enemy Targeting before New Game and Quit.
    open_menu(client)
    select(client, "host", "menuSelection", 5)
    client.request("menu confirm")
    wait(client, "slots", lambda s: s.get("state") == "confirm-quit", "Quit")
    select(client, "slots", "selected", 1)
    submit_exit(client)


def actions(client):
    client.request("battle confirm")
    wait(
        client,
        "state",
        lambda s: (
            s["stage"] == "ActionChoice" and s["menu"]["visible"] and s["menu"]["page"] == "Main"
        ),
        "Main action menu",
    )


def watch_shot(client, order, compact):
    deadline = time.monotonic() + 90
    previous = None
    beam = False
    hits = []
    targets = ["ally-0", "enemy-11"]
    while time.monotonic() < deadline:
        sample = observe(client, "scene")
        if sample["actor"]:
            break
        scene = sample["scene"]
        reading = (
            scene["requiresAcknowledgement"]
            and not scene["suppressed"]
            and not scene["automaticResult"]
        )
        if scene["actionKind"] == "prism-laser":
            require(order[sample["cursor"]]["actor"] == "enemy-6", "wrong shooter")
            require(scene["compact"] == compact, "battle animation setting")
            hp = {a["actor"]: a["hp"] for a in sample["actors"]}
            pair = tuple(hp[t] for t in targets)
            laser = scene["laser"]
            if scene["phase"] == "ActionMessage":
                require(
                    reading and "棱镜光束" in scene["message"] and pair == (78, 60), "announcement"
                )
            if not compact and laser["beamVisible"] and not beam:
                print("beam", laser, pair, flush=True)
                require(
                    scene["closeUpCanvasVisible"]
                    and laser["stage"] == "fire"
                    and laser["origin"] == {"X": 15, "Y": 20}
                    and laser["direction"] == 1
                    and laser["focus"] == targets[0]
                    and laser["targets"] == targets,
                    "expected visible northbound beam",
                )
                beam = True
            feedback = scene["mapFeedback"]
            if compact:
                require(
                    not laser["beamVisible"] and not scene["closeUpCanvasVisible"],
                    "unexpected close-up",
                )
                hit = feedback and feedback["visible"] and feedback["alpha"] > 0
            else:
                hit = scene["phase"] == "ResultMessage" and reading
            if hit and scene["reactionTarget"] not in hits:
                print(
                    "hit", scene["reactionTarget"], pair, feedback or scene["message"], flush=True
                )
                index = len(hits)
                require(
                    scene["reactionTarget"] == targets[index]
                    and pair == [(65, 60), (65, 44)][index],
                    "hit order",
                )
                if compact:
                    require(feedback["text"] == ["−13", "−16"][index], "map amount")
                else:
                    require(beam and ["13", "16"][index] in scene["message"], "damage after beam")
                hits.append(scene["reactionTarget"])
        if reading and scene["waitToken"] != previous:
            print("Confirm", sample["cursor"], scene["message"], flush=True)
            previous = scene["waitToken"]
            client.request("battle confirm")
        time.sleep(0.03)
    require(hits == targets, "missing ordered Prism hits")
