using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Xunit;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Content.Scenarios;
using System.Text.Json;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class LocalizationDisplayTests
{
    [Theory]
    [InlineData(null, "本地名称")]
    [InlineData("Name", "Name")]
    [InlineData("WWWWWWW", "WWWWWWW")]
    public void DisplayNamesUseCapturedMemberIdentityAndKeepExplicitCustomValuesLiteral(string? custom, string expected)
    {
        var session = ExplorationTextWaitTests.StartFieldText("{NAME;1}{W1}", name: "Name");
        var before = session.Current;
        var captured = Assert.IsType<FieldTextWait>(before.Story.Wait);
        var wait = captured with { DisplayNames = captured.DisplayNames!.Select(binding => binding with { CustomName = custom }).ToArray() };
        var overlay = DisplayCatalogReader.Read(JsonSerializer.SerializeToUtf8Bytes(new
        {
            package = session.Definition.Package, locale = "zh-CN",
            texts = new[] { new { @namespace = "world.text", id = 100, text = "{NAME;1}{W1}" } },
            names = new[] { new { @namespace = "name.ally", index = 1, text = "本地名称" } },
        }), session.Definition).Catalog!;
        var display = overlay.Resolve(wait, session.Definition.Exploration!);
        Assert.Equal(expected, display.Text); Assert.Null(display.Reason); Assert.Null(display.NameDiagnostics);
        Assert.Equal("Name", DisplayCatalog.Canonical(captured, session.Definition.Exploration!).Text);
        Assert.Same(before, session.Current); Assert.Same(captured.Units, wait.Units);
    }

    [Fact]
    public void MissingNameKeepsCanonicalOperandAndReportsItsIdentitySeparatelyFromChineseBody()
    {
        var session = ExplorationTextWaitTests.StartFieldText("{NAME;1} waits.{W1}", name: "Name");
        var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        var overlay = DisplayCatalogReader.Read(JsonSerializer.SerializeToUtf8Bytes(new
        {
            package = session.Definition.Package, locale = "zh-CN",
            texts = new[] { new { @namespace = "world.text", id = 100, text = "{NAME;1}等待。{W1}" } },
        }), session.Definition).Catalog!;
        var display = overlay.Resolve(wait, session.Definition.Exploration!);
        Assert.Equal("Name等待。", display.Text); Assert.Equal("zh-CN", display.EffectiveLocale);
        Assert.Equal("missing-name-translation", display.Reason);
        Assert.Equal(new DisplayDiagnostic("missing-name-translation", "name.ally/1"), Assert.Single(display.NameDiagnostics!));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SourceLayoutIsOptionalAndCannotChangeTextWorkOrAppendBoundaries(bool chinese)
    {
        var session = ExplorationTextWaitTests.StartFieldText("First{N}line.\n\nParagraph.{N}{N}Blank.{W1} Appended.{W1}");
        var first = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        var before = session.Current;
        var canonical = DisplayCatalog.Canonical(first, session.Definition.Exploration!);
        var admission = DisplayCatalogReader.Read(JsonSerializer.SerializeToUtf8Bytes(new
        {
            package = session.Definition.Package, locale = "zh-CN",
            texts = new[] { new { @namespace = "world.text", id = 100,
                text = "第一{N}行。\n\n段落。{N}{N}空行。{W1}追加。{W1}" } }
        }), session.Definition);
        Assert.Null(admission.Error);
        DisplayResult Render(FieldTextWait span) => chinese ? admission.Catalog!.Resolve(span, session.Definition.Exploration!, reflow: true) :
            DisplayCatalog.Canonical(span, session.Definition.Exploration!, reflow: true);
        var display = Render(first);
        Assert.Equal(chinese ? "第一行。\n\n段落。\n\n空行。" : "First line.\n\nParagraph.\n\nBlank.", display.Text);
        Assert.Equal("First\nline.\n\nParagraph.\n\nBlank.", canonical.Text);
        Assert.Same(before, session.Current);
        Assert.Equal(canonical, DisplayCatalog.Canonical(first, session.Definition.Exploration!));
        ExplorationTextWaitTests.DrainTextWork(session);
        Accept(session, new CompleteTextReveal(first.Token));
        Accept(session, new Acknowledge(first.Token));
        var appended = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.StartsWith(display.Text, Render(appended).Text);
        Assert.Equal(first.DisplayStart, appended.DisplayStart);
        Assert.Equal(display, Render(first));
    }

    [Theory]
    [InlineData("Bowie", "Bowie joins Bowie")]
    [InlineData("a B-7", "a B-7 joins a B-7")]
    public void MixedLanguageBreaksUseResolvedNames(string name, string expected)
    {
        var session = ExplorationTextWaitTests.StartFieldText("{NAME;1}{N}joins{N}{NAME;1}{W1}", name: name);
        var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        var overlay = DisplayCatalogReader.Read(JsonSerializer.SerializeToUtf8Bytes(new
        {
            package = session.Definition.Package, locale = "zh-CN",
            texts = new[] { new { @namespace = "world.text", id = 100, text = "{NAME;1}{N}joins{N}{NAME;1}{W1}" } }
        }), session.Definition).Catalog!;
        Assert.Equal(expected, overlay.Resolve(wait, session.Definition.Exploration!, reflow: true).Text);
    }

    [Fact]
    public void LiteralParagraphsAndControlAdjacentBreaksRemainExplicit()
    {
        var session = ExplorationTextWaitTests.StartFieldText("First\nparagraph.{N}{D1}After.{W1}");
        var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.Equal(DisplayCatalog.Canonical(wait, session.Definition.Exploration!),
            DisplayCatalog.Canonical(wait, session.Definition.Exploration!, reflow: true));
        Assert.Equal("First line.\n\nSecond paragraph.", SourceTextLayout.EntryLines("First\nline.\n\nSecond paragraph.", "en"));
        Assert.Equal("第一行。\n\n第二段。", SourceTextLayout.EntryLines("第一\n行。\n\n第二段。", "zh-CN"));
    }

    [Theory]
    [InlineData(4113, "WWWWWWW First paragraph Signed.", "由WWWWWWW撰写第一段署名。")]
    [InlineData(4128, "WWWWWWW\nFirst paragraph Signed.", "由WWWWWWW撰写\n第一段署名。")]
    [InlineData(4134, "WWWWWWW\nFirst paragraph\nSigned.", "由WWWWWWW撰写\n第一段\n署名。")]
    [InlineData(4138, "WWWWWWW\nFirst paragraph Signed.", "由WWWWWWW撰写\n第一段署名。")]
    [InlineData(330, "WWWWWWW\nFirst\nparagraph\nSigned.", "由WWWWWWW撰写\n第一\n段\n署名。")]
    [InlineData(60000, "WWWWWWW\nFirst\nparagraph\nSigned.", "由WWWWWWW撰写\n第一\n段\n署名。")]
    public void WorldDisplayMapsReviewedNewlineOccurrencesThroughTranslatedTokenPositions(int id, string english, string chinese)
    {
        const string original = "{NAME;0}{N}First{N}paragraph{N}Signed.{W1}";
        const string target = "由{NAME;0}撰写{N}第一{N}段{N}署名。{W1}";
        var source = new ExplorationProvenance("https://github.com/ShiningForceCentral/SF2DISASM.git",
            "c834c652b6862bc5679fd7f69a38a7093206efc6", "9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9",
            [], "Synthetic display case with reviewed newline occurrences.");
        var tokens = ExplorationTextTokens.Read(original);
        var world = new ExplorationDefinition([], [], new Dictionary<int, string> { [id] = original }, source,
            textTokens: new Dictionary<int, IReadOnlyList<ExplorationTextToken>> { [id] = tokens });
        var scenario = new ScenarioDefinition("reviewed-layout", [], exploration: world);
        var admitted = DisplayCatalogReader.Read(JsonSerializer.SerializeToUtf8Bytes(new
        {
            package = scenario.Package, locale = "zh-CN",
            source = new { repository = source.Repository, commit = source.Commit, romSha256 = source.RomSha256 },
            texts = new[] { new { @namespace = "world.text", id, text = target } },
        }), scenario);
        Assert.Null(admitted.Error);
        DisplayNameBinding[] names = [new(0, 0, "Leader", "WWWWWWW")];
        Assert.Equal(english, DisplayCatalog.Canonical(id, world, names, reflow: true).Text);
        Assert.Equal(chinese, admitted.Catalog!.Resolve(id, world, names, reflow: true).Text);
        Assert.Equal(original, world.Texts[id]);
    }

    [Theory]
    [InlineData("Name", 0)]
    [InlineData("A B-7", 3)]
    public void FieldDisplayCapturesNamesAndSourceRangesWithoutChangingGlyphWork(string name, int speed)
    {
        var session = ExplorationTextWaitTests.StartFieldText("{NAME;1} waits.{W1}{CLEAR}{N}{NAME;1}{D1}{W2}{W1}", name: name, speed: speed);
        var first = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        var captured = Assert.Single(first.DisplayNames!, binding => binding.SourceToken == 0);
        Assert.Equal(1, captured.Member); Assert.Equal(name, captured.CanonicalName);
        Assert.Null(captured.ClassId);
        Assert.Equal(name + " waits.", first.Projection);
        Assert.Equal(name.Length, first.Units.Count(unit => unit.SourceToken == 0));
        Assert.Equal(0, first.DisplayStart); Assert.Equal(2, first.DisplayEnd);
        Assert.Equal(new[] { 0, 5 }, first.DisplayNames!.Select(binding => binding.SourceToken));
        ExplorationTextWaitTests.DrainTextWork(session);
        Assert.Equal(first.Units, Assert.IsType<FieldTextWait>(session.Current.Story.Wait).Units);
        Accept(session, new CompleteTextReveal(session.Current.Story.Wait!.Token));
        Accept(session, new WaitForText(session.Current.Story.Wait!.Token));
        Accept(session, new Acknowledge(session.Current.Story.Wait!.Token));
        ExplorationTextWaitTests.DrainTextWork(session);
        var cleared = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.Equal(4, cleared.DisplayStart); Assert.Equal(7, cleared.DisplayEnd);
        Assert.Equal("\n" + name, cleared.Projection);
        Assert.Same(first.DisplayNames, cleared.DisplayNames);
        Assert.True(cleared.Wait2);
        Accept(session, new CompleteTextReveal(cleared.Token)); Accept(session, new WaitForText(cleared.Token));
        Accept(session, new Acknowledge(cleared.Token));
        var empty = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.Equal(4, empty.DisplayStart); Assert.Equal(8, empty.DisplayEnd);
        Assert.NotEqual(cleared.Token, empty.Token);
    }

    [Theory]
    [InlineData("Leader")]
    [InlineData("a B-7")]
    public void CapturedCustomNameKeepsLiteralIdentityEvenWhenItMatchesTheDefault(string name)
    {
        var session = ExplorationTextWaitTests.StartFieldText("{NAME;0}{W1}");
        var definition = new Sf2.Remake.Application.Content.Scenarios.ScenarioDefinition("named-text",
            OpeningFixture.Create().Definition.Encounters.Values, exploration: session.Definition.Exploration);
        var current = session.Current;
        var named = current.WithStory(new StoryState(cursor: current.Story.Cursor, textSettings: current.Story.TextSettings,
            logicalText: current.Story.LogicalText, logicalView: current.Story.LogicalView, portraitWindow: current.Story.PortraitWindow,
            names: new Dictionary<string, string> { ["ally-0"] = name }));
        var story = ExplorationTextRunner.Begin(definition.Exploration!, named,
            new Sf2.Remake.Application.Content.Scenarios.ShowText(Sf2.Remake.Application.Content.Scenarios.TextDisplayMode.Single,
                new("ferryman"), TextId: 100), new(999), definition);
        var binding = Assert.Single(Assert.IsType<FieldTextWait>(story.Wait).DisplayNames!);
        Assert.Equal("Leader", binding.CanonicalName); Assert.Equal(name, binding.CustomName);
        Assert.Equal("ally-0", binding.Actor!.Value.Value);
        Assert.Equal(name, Assert.IsType<FieldTextWait>(story.Wait).Projection);
        Assert.Empty(current.Story.Names);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HealRetainsAcceptedDisplayOperandsUntilSingleRecoveryCompletes(bool other)
    {
        var session = Start("healing-rule-demo", document => document["start"]!["actors"]![1]!["hp"] = 30);
        var target = new Sf2.Remake.Domain.Battles.ActorRef(other ? "guard-a" : "medic-a");
        Accept(session, new Confirm()); Accept(session, new SelectSpell(new("mend", 1)));
        Accept(session, new SelectTarget(target)); Accept(session, new Confirm());
        var display = session.Current.BattleScene!.Healing!.Display;
        Assert.Equal(target, display.Target); Assert.Equal(new("medic-a"), display.Caster);
        Assert.Equal(new("mend", 1), display.Spell); Assert.Null(display.ActionSourceText); Assert.Null(display.RecoverySourceText);
        Assert.Equal(other ? "Guard A" : "Medic A", display.TargetName);
        Assert.Contains(target.Value, session.Current.BattleScene.Healing.RecoveryText);
        Assert.Contains(display.RecoveredHp.ToString(), session.Current.BattleScene.Healing.RecoveryText);
        for (int step = 0; step < 5000 && session.Current.BattleScene is { } scene; step++)
        {
            Assert.Same(display, scene.Healing!.Display);
            Accept(session, scene.Healing is { LogicalComplete: false, AtTimedInput: false } ? new AdvanceSimulation(scene.Token) :
                scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) : new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        Assert.Null(session.Current.BattleScene);
        Assert.Equal(5, session.Current.Battle.GetActor(new("medic-a")).Mp);
        Assert.Equal(30 + display.RecoveredHp, session.Current.Battle.GetActor(target).Hp);
    }
}
