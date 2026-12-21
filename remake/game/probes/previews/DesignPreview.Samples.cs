using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Content.Scenarios;

namespace Sf2.Remake.GodotAdapter.Previews;

public partial class DesignPreview
{
    private static IScenarioSource? Source(Tab tab, Sample sample, Outcome outcome) => tab switch
    {
        Tab.Witch => null,
        Tab.Dialogue when sample == Sample.DialogueChoice => new SampleSource("localization-pilot", AddInvitationChoice),
        Tab.Dialogue when sample == Sample.MandatoryItem => new SampleSource("jaro-victory", StartAtMandatoryItem),
        Tab.Dialogue => Authored("localization-pilot"),
        Tab.Church => new SampleSource("localization-pilot", StartAtChurch),
        Tab.Inspect => InspectionSource(),
        Tab.Battle when sample is Sample.BattleWindow or Sample.BattleFull or Sample.MapFeedback => new SampleSource("attack-spells", StartAtMapFeedbackWithLoot),
        Tab.Battle when sample is Sample.MagicFlat or Sample.MagicGrouped => new SampleSource("attack-spells", StartAtMagic),
        Tab.Battle when sample == Sample.Gauges => new SampleSource("attack-spells", StartAtGauges),
        Tab.Battle when sample == Sample.FairyTrial => new SampleSource("jaro-victory", StartAtFairyTrial),
        Tab.Battle => Authored("practice-yard"),
        Tab.Members when sample == Sample.Preparation => new SampleSource("localization-pilot", StartAtPreparation),
        Tab.Field when sample == Sample.Caravan => null,
        Tab.Members or Tab.Shop or Tab.Field or Tab.System => new SampleSource("shop-supplies", AddFieldSign),
        Tab.Results when outcome == Outcome.Defeat => Authored("progression-outcome-defeat"),
        Tab.Results when outcome == Outcome.Retreat => new SampleSource("progression-outcome-victory", TeachEgress),
        _ => Authored("progression-outcome-victory"),
    };

    private static IScenarioSource InspectionSource()
    {
        var args = OS.GetCmdlineUserArgs();
        int option = Array.IndexOf(args, "--authored-package");
        return option >= 0 && option + 1 < args.Length
            ? new AuthoredScenarioPackageReader(args[option + 1]) : Authored("practice-yard");
    }

    private static string ContentPath(string name) => ProjectSettings.GlobalizePath($"res://../content/authored/{name}.json");
    private static AuthoredScenarioPackageReader Authored(string name) => new(ContentPath(name));
    private static JsonNode ContentDocument(string name) => JsonNode.Parse(File.ReadAllText(ContentPath(name)))!;

    private sealed class SampleSource(string name, Action<JsonNode> stage) : IScenarioSource
    {
        public ScenarioReadResult Read()
        {
            try
            {
                var document = ContentDocument(name);
                stage(document);
                return AuthoredScenarioPackageReader.FromDocumentBytes(Encoding.UTF8.GetBytes(document.ToJsonString())).Read();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
            {
                return new ScenarioReadRejected(new(SessionFailureKind.ContentError, "preview-package-unavailable",
                    "preview", "The selected authored sample could not be prepared."));
            }
        }
    }

    private static void StartAtMapFeedback(JsonNode document)
    {
        // The paired battle UI route starts with adjacent Attack, Leaf and BLAZE 2 targets.
        var placements = document["encounters"]![0]!["placements"]!.AsArray()
            .ToDictionary(row => (string)row!["actor"]!, row => row!);
        placements["mage"]["x"] = 3;
        placements["guard"]["x"] = 2;
        placements["guard"]["y"] = 2;
        foreach (var row in placements.Values)
            if ((string?)row["faction"] == "enemy") row["aiStrategy"] = "stay";
        var start = document["start"]!["actors"]!.AsArray().ToDictionary(row => (string)row!["actor"]!, row => row!);
        start["mage"]["hp"] = 20;
        start["center"]["hp"] = 11;
        start["wing"]["hp"] = 6;
        document["items"] = ContentDocument("localization-pilot")["battle"]!["items"]!.DeepClone();
        var guard = document["actors"]!.AsArray().Single(row => (string?)row!["id"] == "guard")!;
        guard["items"]!.AsArray().Add(0);
    }

    private static void StartAtMapFeedbackWithLoot(JsonNode document)
    {
        StartAtMapFeedback(document);
        // Center drops the guaranteed rare sword on the second round's BLAZE.
        var center = document["actors"]!.AsArray().Single(row => (string?)row!["id"] == "center")!;
        center["items"]!.AsArray().Add(61);
        document["dropItems"] = new JsonArray(new JsonObject { ["id"] = 61, ["name"] = "Achilles Sword", ["rare"] = true });
        document["start"]!["itemCustody"] = new JsonObject { ["onceFlags"] = new JsonArray(), ["deals"] = new JsonArray() };
        document["encounters"]![0]!["itemDrops"] = new JsonObject
        {
            ["battle"] = 18,
            ["enemySlots"] = new JsonArray(new JsonObject { ["actor"] = "center", ["slot"] = 128 }),
            ["rows"] = new JsonArray(new JsonObject { ["battle"] = 18, ["enemySlot"] = 128, ["item"] = 61, ["onceFlag"] = 25 }),
        };
    }

    private static void StartAtMagic(JsonNode document)
    {
        StartAtMapFeedback(document);
        var actors = document["actors"]!.AsArray().ToDictionary(row => (string)row!["id"]!, row => row!);
        var mage = actors["mage"]["spells"]!.AsArray();
        document["start"]!["actors"]!.AsArray().Single(row => (string?)row!["actor"] == "mage")!["mp"] = 6;
        var spells = document["spells"]!.AsArray();
        var blaze = spells.Single(row => (string?)row!["id"] == "blaze" && (int)row["level"]! == 2)!.DeepClone();
        blaze["level"] = 3;
        blaze["mpCost"] = 10;
        blaze["effect"]!["power"] = 15;
        spells.Add(blaze);
        mage.Insert(2, new JsonObject { ["id"] = "blaze", ["level"] = 3 });

        // Four learned levels per public actor. Give the second caster two groups at zero MP.
        actors["guard"]["classRule"] = "unpromoted-priest";
        var guard = actors["guard"]["spells"]!.AsArray();
        foreach (var spell in mage.Take(2)) guard.Add(spell!.DeepClone());
        var heal = ContentDocument("healing-rule-demo")["spells"]![0]!;
        foreach (int level in new[] { 1, 2 })
        {
            heal["id"] = "restoring-light";
            heal["level"] = level;
            heal["mpCost"] = level * 3;
            heal["maximumRange"] = level;
            spells.Add(heal.DeepClone());
            guard.Add(new JsonObject { ["id"] = "restoring-light", ["level"] = level });
        }
    }

    private static void StartAtGauges(JsonNode document)
    {
        StartAtMapFeedback(document);
        var actors = document["actors"]!.AsArray().ToDictionary(row => (string)row!["id"]!, row => row!);
        var start = document["start"]!["actors"]!.AsArray().ToDictionary(row => (string)row!["actor"]!, row => row!);
        actors["center"]["maxHp"] = 140;
        start["center"]["hp"] = 103;
        actors["mage"]["maxHp"] = 125;
        start["mage"]["hp"] = 96;
        actors["mage"]["maxMp"] = 140;
        start["mage"]["mp"] = 118;
        start["mage"]["exp"] = 32;
        // A priest earns recovery EXP, leaving a visible remainder after leveling.
        actors["guard"]["classRule"] = "unpromoted-priest";
        actors["guard"]["maxHp"] = 75;
        start["guard"]["hp"] = 58;
        actors["guard"]["maxMp"] = 45;
        start["guard"]["mp"] = 28;
        start["guard"]["exp"] = 97;

        // The third player turn shows a capped ally with Layer-2 HP and zero MP without changing the first two commands.
        var reserve = document["encounters"]![0]!["placements"]!.AsArray()
            .Single(row => (string?)row!["actor"] == "reserve")!;
        reserve["faction"] = "ally";
        reserve["processingOrder"] = 2;
        reserve["control"] = "player";
        reserve["aiStrategy"] = null;
        actors["reserve"]["level"] = 40;
        actors["reserve"]["maxHp"] = 190;
        start["reserve"]["hp"] = 168;
        actors["reserve"]["maxMp"] = 0;
        start["reserve"]["mp"] = 0;
        actors["reserve"]["agility"] = 18;

        JsonNode Growth(string id, int classId)
        {
            var stats = new JsonArray();
            foreach (string key in new[] { "maxHp", "maxMp", "attack", "defense", "agility" })
            {
                int value = (int)actors[id][key]!;
                stats.Add(new JsonObject { ["start"] = value, ["projected"] = value, ["curve"] = new JsonArray() });
            }
            return new JsonObject { ["actor"] = id, ["classId"] = classId, ["stats"] = stats, ["spells"] = new JsonArray() };
        }
        document["growth"] = new JsonArray(Growth("mage", 3), Growth("guard", 4), Growth("reserve", 2));
    }

    private static void StartAtMandatoryItem(JsonNode document)
    {
        // Keep the two joined member bindings, but start on the quay outside battle admission.
        var battle = document["battle"]!;
        var actors = battle["actors"]!.AsArray().ToDictionary(row => (string)row!["id"]!, row => row!);
        actors["leader"]["items"] = new JsonArray(0, 113, 61, 0);
        actors["ally-jaro"]["items"] = new JsonArray(0, 0, 0, 0);
        battle.AsObject().Remove("items"); // The discard catalog supplies its own name for item 0.
        battle["battleDiscard"] = ContentDocument("battle-discard")["battleDiscard"]!.DeepClone();
        battle["start"]!["itemCustody"] = new JsonObject { ["onceFlags"] = new JsonArray(), ["deals"] = new JsonArray() };

        document["world"]!["programs"]!.AsArray().Add(JsonNode.Parse("""
            {"id":"gift","instructions":[{"op":"receive-mandatory-item","item":113},
                {"op":"jump","target":{"program":"before","instruction":0}}]}
            """));
        document["start"]!["map"] = "quay";
        document["start"]!["program"] = new JsonObject { ["program"] = "gift", ["instruction"] = 0 };
    }

    private static void StartAtChurch(JsonNode document) =>
        document["start"]!["program"] = new JsonObject { ["program"] = "practice-church", ["instruction"] = 0 };

    private static void AddInvitationChoice(JsonNode document)
    {
        var world = document["world"]!;
        var invitation = world["programs"]!.AsArray().Single(program => (string?)program!["id"] == "invitation")!;
        var instructions = invitation["instructions"]!.AsArray();
        var close = instructions.Single(instruction => (string?)instruction!["op"] == "close-text");
        instructions.Insert(instructions.IndexOf(close), new JsonObject { ["op"] = "yes-no", ["flag"] = 10 });

        // The choice window requests command 65 as it opens and closes. Reuse an authored clip.
        var audio = world["presentation"]!["audio"]!.AsArray();
        var choiceWindow = audio.Single(clip => (string?)clip!["cue"] == "pilot-confirm")!.DeepClone();
        choiceWindow["cue"] = "pilot-choice-window";
        choiceWindow["command"] = 65;
        audio.Add(choiceWindow);
    }

    private static void StartAtPreparation(JsonNode document)
    {
        document["start"]!.AsObject().Remove("program");
        var medic = document["battle"]!["actors"]!.AsArray().Single(actor => (string?)actor!["id"] == "medic-a")!;
        // Supply the existing Practice Leaf so the first member can open Give's recipient page.
        medic["items"]!.AsArray().Add(0);
    }

    private static void AddFieldSign(JsonNode document)
    {
        var world = document["world"]!;
        var map = world["maps"]!.AsArray().Single(node => (string?)node!["id"] == "quay")!;
        // The authored shop and sign can share a faced cell. Field Search reads the sign;
        // interacting with its vendor still enters the ordinary shop caller.
        map["search"] = JsonNode.Parse("""
            {
              "chests": [], "otherItems": [], "closedChest": 55296, "openChest": 55297,
              "descriptions": [{"position":{"x":2,"y":1}, "menuOnly":true, "texts":[425,19001]}]
            }
            """);
        var texts = world["texts"]!.AsArray();
        int[] required = [403, 404, 405, 408, 409, 410, 412, 423, 425, 427];
        foreach (var text in ContentDocument("localization-pilot")["world"]!["texts"]!.AsArray())
            if (required.Contains((int)text!["id"]!)) texts.Add(text.DeepClone());
        texts.Add(new JsonObject { ["id"] = 19001, ["text"] = "The sign reads: Supplies for the road ahead." });
    }

    private static void TeachEgress(JsonNode document)
    {
        // Reuse the authored outcome encounter's existing Egress destination.
        var battle = document["battle"]!;
        var leader = battle["actors"]!.AsArray().Single(actor => (string?)actor!["id"] == "leader")!;
        var start = battle["start"]!["actors"]!.AsArray().Single(actor => (string?)actor!["actor"] == "leader")!;
        battle["spells"]!.AsArray().Add(JsonNode.Parse("""
            {"id":"egress","level":1,"mpCost":8,"minimumRange":0,"maximumRange":0,"effect":{"kind":"retreat"}}
            """));
        leader["spells"]!.AsArray().Add(new JsonObject { ["id"] = "egress", ["level"] = 1 });
        leader["maxMp"] = 8;
        start["mp"] = 8;
    }
}
