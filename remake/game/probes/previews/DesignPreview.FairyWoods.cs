using System.Text.Json.Nodes;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Previews
{
    public partial class DesignPreview
    {
        private static void StartAtFairyTrial(JsonNode document)
        {
            // Jaro's initialized encounter supplies a fresh adjacent enemy on every entry.
            var battle = document["battle"]!;
            battle["start"]!["encounter"] = "battle-44";
            battle["maps"]![0]!["id"] = "map-24";
            var encounter = battle["encounters"]![0]!;
            encounter["id"] = "battle-44";
            encounter["map"] = "map-24";

            // Keep just the leader. Repeated kills can cross the EXP threshold.
            static void RemoveJaro(JsonNode rows, string key = "actor")
            {
                var array = rows.AsArray();
                array.Remove(array.Single(row => (string?)row![key] == "ally-jaro"));
            }
            RemoveJaro(battle["actors"]!, "id");
            RemoveJaro(battle["start"]!["actors"]!);
            RemoveJaro(encounter["placements"]!);
            RemoveJaro(encounter["initialization"]!["sourceCombatants"]!);

            var world = document["world"]!;
            world["growth"] = ContentDocument("progression-outcome-victory")["world"]!["growth"]!.DeepClone();
            var arena = world["maps"]!.AsArray().Single(map => (string?)map!["id"] == "arena")!;
            arena["id"] = "map-24";
            var route = arena["battle"]!;
            route["encounter"] = "battle-44";
            route["unlockedFlag"] = 444;
            route["completedFlag"] = 544;
            route["introFlag"] = null;
            route["before"] = null;
            route["outcome"]!["after"]!["program"] = "empty";
            document["start"]!["map"] = "map-24";
            document["start"]!["flags"] = new JsonArray(0, 32, 399, 444);

            // The Map24 dialogue presenter supplies the localized times for these two windows.
            var programs = world["programs"]!.AsArray().ToDictionary(row => (string)row!["id"]!, row => row!);
            programs["after"]["id"] = "result";
            programs["after"]["instructions"] = JsonNode.Parse("""
                [{"op":"show-text","mode":"single","speaker":null,"text":60003},
                 {"op":"set-flag","flag":544,"value":false},
                 {"op":"jump","target":{"program":"invite","instruction":0}}]
                """);
            var returning = programs["return-field"]["instructions"]!.AsArray();
            returning.Insert(returning.Count - 1, JsonNode.Parse("""
                {"op":"branch-flag","flag":544,"whenSet":true,"target":{"program":"result","instruction":0}}
                """));
            programs["enter"]["instructions"] = JsonNode.Parse("""
                [{"op":"transfer","map":"map-24","position":{"x":2,"y":2},"facing":3,"loadMode":"rebuild"},
                 {"op":"jump","target":{"program":"invite","instruction":0}}]
                """);
            world["programs"]!.AsArray().Add(JsonNode.Parse("""
                {"id":"invite","instructions":[
                    {"op":"show-text","mode":"single","speaker":null,"text":60000,"waitForAcknowledgement":false},
                    {"op":"prompt-yes-no","noTarget":{"program":"decline","instruction":0}},
                    {"op":"close-text"},{"op":"set-flag","flag":444,"value":true},
                    {"op":"queue-warp","map":"map-24","position":{"x":2,"y":2},"facing":3},{"op":"end"}]}
                """));
            world["programs"]!.AsArray().Add(JsonNode.Parse("""
                {"id":"decline","instructions":[{"op":"close-text"},
                    {"op":"queue-warp","map":"quay","position":{"x":1,"y":1},"facing":0},{"op":"end"}]}
                """));
            var texts = world["texts"]!.AsArray();
            texts.Add(new JsonObject { ["id"] = 60000, ["text"] = "Try the Fairy Woods challenge?" });
            texts.Add(new JsonObject { ["id"] = 60003, ["text"] = "Challenge complete." });
        }
    }
}

namespace Sf2.Remake.GodotAdapter
{
    public sealed partial class GameRoot
    {
        internal void RefreshTrialPreview(bool languageChanged) => _exploration?.RefreshTrialPreview(languageChanged);
    }
}

namespace Sf2.Remake.GodotAdapter.Exploration
{
    public sealed partial class ExplorationSessionView
    {
        private ChoiceWait? _presentedTrialChoice;

        internal void RefreshTrialPreview(bool languageChanged)
        {
            // Settings refresh battle labels but leave an open field window as drawn.
            if (languageChanged)
            {
                _presentedTrialChoice = null;
                Present(layoutOnly: true);
            }
            // Switching directly from the result (or translating the question) resets
            // pagination. Project focus once the new question has finished laying out.
            if (_session?.Current.Story.Wait is ChoiceWait choice && choice != _presentedTrialChoice &&
                TextRevealed && !_dialogueView.Panel.MoreBelow)
            {
                _presentedTrialChoice = choice;
                Present(layoutOnly: true);
            }
        }
    }
}
