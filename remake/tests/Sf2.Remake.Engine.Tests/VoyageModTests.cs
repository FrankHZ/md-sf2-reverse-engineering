using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class VoyageModTests
{
    [Fact]
    public void AllCampaignReadersKeepTheLaunchFailureAfterTheCallerChangesItsRequest()
    {
        string world = Path.Combine(Path.GetTempPath(), "gameplay", "world.json");
        string basis = Path.Combine(Path.GetTempPath(), "base", "world.json");
        FieldModRelease[] request = [new("continuous-voyage", 2)];
        var selection = new FrozenCampaignSelection(world, basis, "", "", "", request);
        request[0] = new("continuous-voyage", 1);

        IScenarioSource[] sources = [
            new OpeningRestoreReader(world, "", "", "", "", "", "", selection: selection),
            new OpeningNewGameReader(world, "", "", "", "", "", "", 42, 19, selection: selection),
            PrivateExplorationReader.CampaignStart(world, "", "", "", "", "", "", "", null, selection)
        ];
        foreach (var source in sources)
            Assert.Equal("unsupported-release", Assert.IsType<ScenarioReadRejected>(source.Read()).Failure.Code);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ItemDiscoveryAndTypedProgramsUseTheSameBodiesAndSettings(bool enabled)
    {
        var world = JsonElement.Parse("""
            {"programs":[
              {"id":"ms-map73-initfunction","instructions":[{"op":"end"}]},
              {"id":"map44-1fb-entityevent7","source":"dock","entitiesRunning":false,
               "instructions":[{"op":"receive-mandatory-item","item":7},{"op":"end"}]}
            ],"maps":[]}
            """);
        var rows = new EffectiveFieldRows(world);
        if (enabled)
            PrivateVoyageMod.Apply(rows, JsonElement.Parse("""
                {"replacePrograms":[
                  {"id":"map44-1fb-entityevent7","instructions":[{"op":"receive-mandatory-item","item":9},{"op":"end"}]},
                  {"id":"ms-map73-initfunction","instructions":[{"op":"end"}]}
                ],"addPrograms":[{"id":"grans-to-parmecia",
                    "instructions":[{"op":"receive-mandatory-item","item":13},{"op":"end"}]}],
                  "addMaps":[{"id":"voyage-sea","search":{"chests":[{"itemWord":260}],"otherItems":[]}}]}
                """));

        Assert.Equal<byte>(enabled ? [9, 13, 4] : [7], PrivateBattleContentReader.FieldItems(rows));
        var programs = rows.ReadPrograms(null, authored: false).ToDictionary(p => p.Id);
        var captain = programs["map44-1fb-entityevent7"];
        Assert.False(captain.EntitiesRunning);
        Assert.Equal(enabled ? null : "dock", captain.Source);
        Assert.Equal(new ReceiveMandatoryItem(enabled ? (byte)9 : (byte)7), captain.Instructions[0]);
        Assert.Equal(enabled, programs.ContainsKey("grans-to-parmecia"));
    }
}
