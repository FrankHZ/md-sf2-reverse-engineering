using System.Security.Cryptography;
using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Content.Scenarios;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class BattleSceneHdRasterReaderTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("sf2-scene-hd-").FullName;
    private const string Bank = "battle-scenes.hd.json";

    [Fact]
    public void LegacySceneDoesNotReadUndeclaredBank()
    {
        File.WriteAllText(Path.Combine(_directory, Bank), "unrelated file");
        Assert.Null(Read(new { encounter = "battle-36" }));
        Assert.Single(Read(new { encounter = "battle-36", hdRasters = new { body = Raster(2) } })!);
    }

    [Fact]
    public void SupplementJoinsInlineVariants()
    {
        WriteBank(new { encounter = "battle-36", hdRasters = new { weapon = Raster(4) } });
        var variants = Read(new
        {
            encounter = "battle-36", hdRasterFile = Bank, hdRasters = new { body = Raster(2) },
        })!;
        Assert.Equal(2, variants.Count);
        Assert.Equal(2, variants["body"].Width);
        Assert.Equal(4, variants["weapon"].Width);
    }

    [Theory]
    [InlineData("battle-35", "weapon", 4, "scene-hd-raster-encounter")]
    [InlineData("battle-36", "body", 2, "scene-duplicate-resource")]
    [InlineData("battle-36", "unexpected", 2, "scene-hd-original")]
    [InlineData("battle-36", "weapon", 3, "scene-hd-raster-shape")]
    public void RejectsInvalidSupplement(string encounter, string key, int width, string code)
    {
        WriteBank(new { encounter, hdRasters = new Dictionary<string, object> { [key] = Raster(width) } });
        var error = Assert.Throws<ScenarioJson.AdmissionIssue>(() => Read(new
        {
            encounter = "battle-36", hdRasterFile = Bank, hdRasters = new { body = Raster(2) },
        }));
        Assert.Equal(code, error.Failure.Code);
    }

    [Fact]
    public void RejectsMissingOrMisnamedBank()
    {
        Assert.Equal("scene-hd-raster-path",
            Assert.Throws<ScenarioJson.AdmissionIssue>(() =>
                Read(new { encounter = "battle-36", hdRasterFile = "../" + Bank })).Failure.Code);
        Assert.Equal("scene-hd-raster-read",
            Assert.Throws<ScenarioJson.AdmissionIssue>(() =>
                Read(new { encounter = "battle-36", hdRasterFile = Bank })).Failure.Code);
    }

    private void WriteBank(object bank) =>
        File.WriteAllBytes(Path.Combine(_directory, Bank), JsonSerializer.SerializeToUtf8Bytes(bank));

    private IReadOnlyDictionary<string, ExplorationRaster>? Read(object scene)
    {
        var pixel = ExplorationAssetReader.Raster(JsonSerializer.SerializeToElement(Raster(1)));
        return BattleSceneHdRasterReader.Read(Path.Combine(_directory, "battle-scenes.json"),
            JsonSerializer.SerializeToElement(scene), new Dictionary<string, ExplorationRaster>
            {
                ["body"] = pixel,
                ["weapon"] = pixel,
            });
    }

    private static object Raster(int size)
    {
        var bytes = new byte[size * size * 4];
        return new
        {
            width = size, height = size, format = "rgba8",
            data = Convert.ToBase64String(bytes), sha256 = Convert.ToHexString(SHA256.HashData(bytes)),
        };
    }

    public void Dispose() => Directory.Delete(_directory, recursive: true);
}
