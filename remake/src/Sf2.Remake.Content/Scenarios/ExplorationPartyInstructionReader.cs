using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

internal static class ExplorationPartyInstructionReader
{
    internal static StoryInstruction? Read(JsonElement row, string opcode)
    {
        switch (opcode)
        {
            case "clear-current-entities":
                Object(row, opcode, "op");
                return new ClearCurrentEntities();
            case "force-party-participation":
                Object(row, opcode, "op", "member");
                return new ForcePartyParticipation(Number(row, "member", 0, 29));
            case "branch-removed-party-member":
                Object(row, opcode, "op", "whenPresent", "target");
                return new BranchRemovedPartyMember(Boolean(row, "whenPresent"),
                    ExplorationContentReader.RequiredLocation(row.GetProperty("target")));
            case "join-player-party": Object(row, opcode, "op", "member"); return new JoinPartyMember(Number(row, "member", 0, 29), false);
            case "join-ai-party":
            case "join-party": Object(row, opcode, "op", "member"); return new JoinPartyMember(Number(row, "member", 0, 255), opcode == "join-ai-party" ? true : null);
            case "convert-battle-actor":
                Object(row, opcode, "op", "enemySlot", "allySlot");
                return new ConvertBattleActor(Number(row, "enemySlot", 128, 159), Number(row, "allySlot", 0, 29));
            case "join-force-ai":
                Object(row, opcode, "op", "allySlot", "value");
                return new JoinBattleForceAi(Number(row, "allySlot", 0, 29), (ushort)Number(row, "value", 0, 65535));
            case "clear-outcome-party-ai":
                Object(row, opcode, "op", "member"); return new ClearOutcomePartyAi(Number(row, "member", 0, 29));
            case "leave-outcome-battle-party":
                Object(row, opcode, "op", "member"); return new LeaveOutcomeBattleParty(Number(row, "member", 0, 29));
            case "reset-party-battle-stats": Object(row, opcode, "op"); return new ResetPartyBattleStats();
            case "restore-member-resource":
                Object(row, opcode, "op", "member", "hp");
                return new RestoreMemberResource(Number(row, "member", 0, 29), Boolean(row, "hp"));
            case "name-member": Object(row, opcode, "op", "member"); return new NamePartyMember(Number(row, "member", 0, 29));
            default: return null;
        }
    }
}
