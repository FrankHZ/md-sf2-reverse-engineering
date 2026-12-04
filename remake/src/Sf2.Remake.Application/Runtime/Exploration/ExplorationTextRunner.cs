using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class ExplorationTextRunner
{
    internal static ShowText BindRemovedMember(StoryState story, ShowText text)
    {
        if (!text.UseRemovedPartyMember) return text;
        if (!text.ExplicitWindows || story.TextSettings is null || text.UseItemReceipt || text.NameMember is not null ||
            story.RemovedPartyMember is not { } member)
            throw new BattleRuleException("removed-party-text", "program.text", true);
        return text with { NameMember = member, UseRemovedPartyMember = false };
    }

    internal static bool MemberDefeated(ScenarioDefinition? definition, SessionSnapshot current, int? member) =>
        definition is not null && member is { } id && current.Exploration?.Party.Actors
            .Any(actor => actor.Actor == CharacterNames.Binding(definition, id) && actor.Hp == 0) == true;

    internal static StoryState Initialize(ExplorationState world, StoryState story, bool allowFirstAreaFallback = false)
    {
        if (story.TextSettings is not { } settings) return story;
        if (settings.MessageSpeed > 3 || settings.ViewSpeed != 0)
            throw new BattleRuleException("field-text-settings", "start.textSettings", true);
        return story.Copy(story.Cursor, story.Wait, portraitWindow: new ClosedPortraitWindow(),
            logicalText: new(), logicalView: ExplorationViewRunner.Initialize(world, allowFirstAreaFallback),
            clearEntityServices: true, typewriting: false);
    }

    internal static StoryState AfterEntities(ExplorationState world, StoryState story)
    {
        if (story.TextSettings is null) return story;
        var view = story.LogicalView is { } currentView ? ExplorationViewRunner.Tick(world, currentView, story.TextSettings) : null;
        var window = ServiceWindow(story.LogicalText);
        story = ExplorationChoiceRunner.Windows(story.Copy(story.Cursor, story.Wait, logicalText: window, logicalView: view));
        story = ExplorationPortraitRunner.Windows(story);
        bool present = window is { Open: true } || story.PortraitWindow is OpenPortraitWindow { Work: not null } ||
            story.Wait is ChoiceWait { Work.Visible: true };
        if (!present) return story;
        if (view is { HideWindows: true })
            return story.Copy(story.Cursor, story.Wait, windowFixPending: true);
        if (!story.WindowFixPending) return story;
        // Source fixes settled geometry after computing this pass's moving bits.
        // Reset counters without recomputing Moving, including zero-displacement refreshes.
        if (window is { Open: true } && window.WindowY == window.DestinationY)
            story = story.Copy(story.Cursor, story.Wait, logicalText: Refresh(window, 1));
        story = ExplorationChoiceRunner.FixPosition(story);
        story = ExplorationPortraitRunner.FixPosition(story);
        return story.Copy(story.Cursor, story.Wait, windowFixPending: false);
    }

    internal static LogicalTextWindow? ServiceWindow(LogicalTextWindow? window)
    {
        if (window is { Open: true })
        {
            bool moving = window.AnimationCounter < window.AnimationLength;
            window = window with { Moving = moving, AnimationCounter = moving ? window.AnimationCounter + 1 : window.AnimationCounter };
        }
        return window;
    }

    internal static bool WindowsMoving(StoryState story) => story.LogicalText is { Open: true, Moving: true } ||
        story.PortraitWindow is OpenPortraitWindow { Work.Moving: true } || story.Wait is ChoiceWait { Work: { Visible: true, Moving: true } };

    internal static LogicalTextWindow Refresh(LogicalTextWindow window, int length) => window with
    { OriginY = window.WindowY, DestinationY = window.WindowY, AnimationLength = length, AnimationCounter = 0 };

    internal static LogicalTextWindow Close(LogicalTextWindow window) => window with
    { OriginY = window.WindowY, DestinationY = 29, AnimationLength = 8, AnimationCounter = 0, Moving = true };

    internal static int TypewriteDelay(ExplorationTextSettings settings, byte logicalInput) =>
        settings.MouthControl == 0 && logicalInput != 0 ? 0 : settings.MessageSpeed switch
        { 0 => 4, 1 => 2, 2 => 1, 3 => 0, _ => throw new BattleRuleException("field-text-speed", "story.textSettings", true) };

    // Map initialization retains its real continuation and call stack until OnLoad
    // returns. Its explicit windows share the field services without an event wrapper.
    internal static bool MapInitialization(StoryState story) => story is
        { Continuation: ProgramContinuation.MapLoaded, EnteringBattle: null, EventCaller: null, Cursor: not null,
            TextSettings: not null, LogicalText: not null, LogicalView: not null };

    internal static bool BeforeBattle(StoryState story) => story is
        { EnteringBattle: not null, EventCaller: null, Cursor: not null,
            TextSettings: not null, LogicalText: not null, LogicalView: not null } &&
        (story.Continuation == ProgramContinuation.BeforeBattleFinished ||
            story is { Continuation: ProgramContinuation.BattleStartFinished, EntryScene: not null });

    internal static bool BattleReturn(StoryState story) => story is
        { Continuation: ProgramContinuation.VictoryProgramFinished or ProgramContinuation.DefeatProgramFinished or ProgramContinuation.OutcomeMapLoaded or ProgramContinuation.DefeatedProgramFinished,
            EnteringBattle.Outcome: not null, OutcomeReturn: not null, EventCaller: null, Cursor: not null,
            TextSettings: not null, LogicalText: not null, LogicalView: not null };

    internal static void ValidateContext(SessionSnapshot current)
    {
        if (current.Active is ActiveBattle && current.Story is { ReturningFromBonus: true,
            TextSettings: not null, LogicalText: not null, PortraitWindow: ClosedPortraitWindow }) return;
        if (current.Story is { Ending.Mounted: true, Continuation: ProgramContinuation.Ending,
            TextSettings: not null, LogicalText: not null, PortraitWindow: ClosedPortraitWindow }) return;
        if (current.Story is not { TextSettings: not null, LogicalText: not null, LogicalView: not null } ||
            !(current.Story is { Continuation: ProgramContinuation.FieldInput, EnteringBattle: null } ||
                MapInitialization(current.Story) || BeforeBattle(current.Story) || BattleReturn(current.Story)) ||
            current.Exploration is null ||
            !ExplorationPortraitRunner.Admitted(current.Story))
            throw new BattleRuleException("field-text-context", "story.text", true);
    }

    internal static StoryState Begin(ExplorationDefinition definition, SessionSnapshot current, ShowText text, WaitToken token,
        ScenarioDefinition? scenario = null)
    {
        ValidateContext(current);
        if (text.Narration && (text.UseEventSpeaker || text.Speaker is not null))
            throw new BattleRuleException("narration-speaker", "program.text");
        var speaker = text.UseEventSpeaker ? current.Story.EntityEvent?.Entity : text.Speaker;
        // Raw DisplayText and explicit source FF lookup-skip can have no speaker. A failed event lookup or
        // an explicitly supplied invalid speaker must still fail ordinary validation.
        bool speakerless = !text.UseEventSpeaker && text.Speaker is null &&
            (current.Story.ReturningFromBonus || current.Story.Ending is { Mounted: true } || text.Narration || !text.WaitForAcknowledgement || text.SpeakerFlags == 255);
        if (!speakerless && (speaker is not { } actor || !current.Exploration!.TryResolveEntity(actor, out var entity) || entity.Sprite is not { } sprite ||
            definition.Visuals is not { } visuals || !visuals.Sprites.TryGetValue(sprite, out var visual) ||
            visual.Portrait is not null && current.Story.PortraitWindow is not OpenPortraitWindow { Work: not null }))
            throw new BattleRuleException("field-text-speaker", "program.text", true);
        int textId = text.TextId ?? current.Story.TextCursor;
        if (definition.TextFont is not { } font || !definition.TextTokens.TryGetValue(textId, out var tokens))
            throw new BattleRuleException("field-text-font", "world.textFont", true);
        var units = new List<FieldTextUnit>();
        var partyLists = current.Story.PartyLists;
        var names = new List<DisplayNameBinding>();
        var receipt = text.UseItemReceipt ? current.Story.ItemReceipt
            ?? throw new BattleRuleException("field-item-receipt", "program.text", true) : null;
        var itemId = receipt?.Item ?? current.Story.DialogueItem;
        for (int sourceToken = 0; sourceToken < tokens.Count; sourceToken++)
        {
            var part = tokens[sourceToken];
            if (part.Kind is ExplorationTextTokenKind.Wait1 or ExplorationTextTokenKind.Wait2 or ExplorationTextTokenKind.Newline or ExplorationTextTokenKind.Delay1 or ExplorationTextTokenKind.Delay2 or ExplorationTextTokenKind.Delay3 or ExplorationTextTokenKind.Clear)
            { units.Add(new(part.Kind, part.Kind == ExplorationTextTokenKind.Newline ? "\n" : "", SourceToken: sourceToken)); continue; }
            int? member = part.Member;
            if (part.Kind == ExplorationTextTokenKind.ClassName) member = receipt?.Member ?? text.NameMember;
            if (part.Kind == ExplorationTextTokenKind.MemberName && part.Value == "{NAME}") member = receipt?.Member ?? text.NameMember;
            if (part.Kind == ExplorationTextTokenKind.MemberName && part.Value == "{LEADER}" && definition.PartyFlags is { } partyFlags)
            {
                // symbol_leader calls UpdateForce before choosing the first active member.
                partyLists = MapPartyMembership.Rebuild(current.Story.Flags, partyFlags);
                member = partyLists.Active.Count > 0 ? partyLists.Active[0] : null;
            }
            (byte Id, string Name)? role = part.Kind == ExplorationTextTokenKind.ClassName ? JoinedClass(scenario, current, member) : null;
            var item = part.Kind == ExplorationTextTokenKind.ItemName && itemId is { } id
                ? scenario?.FieldPreparation?.Items.GetValueOrDefault(id) : null;
            string value = part.Kind switch
            {
                ExplorationTextTokenKind.Literal => part.Value,
                ExplorationTextTokenKind.MemberName when member is >= 0 && member < definition.MemberNames.Count => scenario is null
                    ? definition.MemberNames[member.Value] : CharacterNames.Member(scenario, current.Story, member.Value),
                ExplorationTextTokenKind.ClassName => role!.Value.Name,
                ExplorationTextTokenKind.ItemName when item is not null => item.Name,
                _ => throw new BattleRuleException("field-text-token", "program.text", true),
            };
            if (part.Kind == ExplorationTextTokenKind.ItemName)
                names.Add(new(sourceToken, null, value, null, ItemId: itemId));
            if (part.Kind is ExplorationTextTokenKind.MemberName or ExplorationTextTokenKind.ClassName)
            {
                ActorRef? namedActor = scenario is not null
                    ? scenario.Encounters.Values.SelectMany(encounter => encounter.Deployments).FirstOrDefault(row =>
                        row.Faction == BattleFaction.Ally && row.Initialization?.AllyPartyMember == member)?.Actor : null;
                string canonical = part.Kind == ExplorationTextTokenKind.MemberName && scenario is not null && member is { } number
                    ? CharacterNames.Member(scenario, new Dictionary<string, string>(), number) : value;
                string? custom = part.Kind == ExplorationTextTokenKind.MemberName && namedActor is { } identity
                    ? current.Story.Names.GetValueOrDefault(identity.Value) : null;
                names.Add(new(sourceToken, member, canonical, custom, namedActor, role?.Id));
            }
            foreach (char character in value)
            {
                if (character > 255 || font.AsciiToSymbol[character] is not (> 0 and <= 80))
                    throw new BattleRuleException("field-text-symbol", "program.text", true);
                byte symbol = font.AsciiToSymbol[character];
                units.Add(new(ExplorationTextTokenKind.Literal, character.ToString(), symbol, font.Advances[symbol - 1], sourceToken));
            }
        }
        var wait = Span(token, textId, units.AsReadOnly(), 0,
            current.Story.LogicalText!.Open ? FieldTextPhase.Tokens : FieldTextPhase.ClearFirst) with
            { SourceTokenCount = tokens.Count, DisplayNames = names.AsReadOnly() };
        var story = current.Story.Copy(current.Story.Cursor, wait,
            textCursor: text.TextId is null ? checked(current.Story.TextCursor + 1) : current.Story.TextCursor, partyLists: partyLists,
            textWindow: new OpenTextWindow(textId, text.Mode, speaker, text.SpeakerFlags, text.DisplayMemberName,
                MemberDefeated(scenario, current, text.DisplayMemberName)),
            typewriting: current.Story.LogicalText.Open ? true : null);
        return Normalize(story);
    }

    private static (byte Id, string Name) JoinedClass(ScenarioDefinition? scenario, SessionSnapshot current, int? member)
    {
        if (member is null || scenario?.PrivateDefinitions is not { } source)
            throw new BattleRuleException("join-text-class", "program.nameMember", true);
        var bindings = scenario.Encounters.Values.SelectMany(battle => battle.Deployments)
            .Where(actor => actor.Faction == BattleFaction.Ally && actor.Initialization?.AllyPartyMember == member)
            .ToArray();
        if (bindings.Length == 0 || bindings[0].Definition.Growth is not { } growth ||
            bindings.Any(actor => actor.Actor != bindings[0].Actor || actor.Definition.Growth?.ClassId != growth.ClassId) ||
            current.Exploration!.Party.Actors.FirstOrDefault(actor => actor.Actor == bindings[0].Actor) is not { } carried ||
            !source.Classes.TryGetValue(carried.Progress?.ClassId ?? growth.ClassId, out var role) ||
            !System.Text.RegularExpressions.Regex.IsMatch(role.NameExpression, "^\"[A-Z0-9 ]+\"$"))
            throw new BattleRuleException("join-text-class", "program.nameMember", true);
        return (role.Id, role.NameExpression[1..^1]);
    }

    private static FieldTextWait Span(WaitToken token, int text, IReadOnlyList<FieldTextUnit> units, int start,
        FieldTextPhase phase, bool firstGlyph = true)
    {
        int end = start;
        while (end < units.Count && units[end].Kind is not (ExplorationTextTokenKind.Wait1 or ExplorationTextTokenKind.Wait2)) end++;
        return new(token, text, units, start, end, string.Concat(units.Take(end).Select(unit => unit.Text)), phase, FirstGlyph: firstGlyph);
    }

    // Consume only zero-opportunity source operations until the next actual wait/input boundary.
    internal static StoryState Normalize(StoryState story)
    {
        var wait = (FieldTextWait)story.Wait!;
        var window = story.LogicalText!;
        while (wait.Phase == FieldTextPhase.Tokens)
        {
            if (wait.Index == wait.End)
            {
                wait = wait with { Phase = wait.End == wait.Units.Count ? FieldTextPhase.End : FieldTextPhase.Input };
                if (wait.Wait2) window = window with { Indicator = 20, IndicatorVisible = false };
                break;
            }
            var unit = wait.Units[wait.Index];
            if (unit.Kind == ExplorationTextTokenKind.Clear)
            {
                // symbol_clear rebuilds the existing window/cursor and owns one VInt.
                // It does not close/reopen the window or consume the following input.
                window = window with { X = 2, Y = 0, Row = 0 };
                int following = wait.Index + 1;
                wait = wait with { Index = following, Phase = FieldTextPhase.ClearToken, Revealed = false,
                    DisplayStart = unit.SourceToken + 1,
                    Projection = string.Concat(wait.Units.Skip(following).Take(wait.End - following).Select(part => part.Text)) };
                break;
            }
            if (unit.Kind is ExplorationTextTokenKind.Delay1 or ExplorationTextTokenKind.Delay2 or ExplorationTextTokenKind.Delay3)
            {
                wait = wait with { Index = wait.Index + 1 };
                if (unit.Kind != ExplorationTextTokenKind.Delay2 && story.TextSettings!.MouthControl != 0) continue;
                // D2 calls Sleep(119), independently of mouth/input control. D1/D3 use DBF.
                int ticks = unit.Kind switch
                {
                    ExplorationTextTokenKind.Delay2 => 119,
                    ExplorationTextTokenKind.Delay3 => 120,
                    _ => 22,
                };
                wait = wait with { Phase = FieldTextPhase.TextPause, Remaining = ticks, SavedTypewriting = story.Typewriting };
                story = story.Copy(story.Cursor, wait, typewriting: false);
                break;
            }
            bool newline = unit.Kind == ExplorationTextTokenKind.Newline;
            bool wrap = newline || window.X > 204 || wait.FirstGlyph && window.X != 2;
            if (!newline) wait = wait with { FirstGlyph = false };
            if (wrap)
            {
                window = window with { X = 2, Y = unchecked((byte)(window.Y + 16)) };
                if (newline) wait = wait with { Index = wait.Index + 1 };
                if (window.Y >= 48)
                { wait = wait with { Phase = FieldTextPhase.Scroll, Remaining = 3 }; break; }
                if (newline) continue;
            }
            window = window with { X = unchecked((byte)(window.X + unit.Advance)) };
            wait = wait with { Index = wait.Index + 1, Phase = FieldTextPhase.GlyphCursor };
        }
        // DisplayText sets CURRENTLY_TYPEWRITING only after CreateDialogueWindow returns.
        // Its creation waits preserve the incoming byte while portrait service remains active.
        story = story.Copy(story.Cursor, wait, logicalText: window,
            typewriting: wait.Phase is FieldTextPhase.Input or FieldTextPhase.End ? false : story.Typewriting);
        return FinishDelivery(story);
    }

    internal static StoryState FinishDelivery(StoryState story) => story.Wait is FieldTextWait { Phase: FieldTextPhase.End, Revealed: true }
        ? story.Copy(story.Cursor is { } cursor ? ProgramRunner.Next(cursor) : null) : story;

    internal static StoryState BeforeService(StoryState story)
    {
        if (story.Wait is FieldTextWait { Phase: FieldTextPhase.Scroll, Remaining: > 1 })
            return story.Copy(story.Cursor, story.Wait, logicalText: story.LogicalText! with { Row = (story.LogicalText.Row + 1) % 6 });
        return story;
    }

    internal static StoryState AfterService(StoryState story)
    {
        if (story.Wait is ViewWait view)
        {
            if (view.FinalService) return view.ScriptReturn ? ProgramRunner.ReturnFromScript(story) : story.Copy(ProgramRunner.Next(story.Cursor!.Value));
            return story.Copy(story.Cursor, view.Recheck
                ? view with { FinalService = !story.LogicalView!.Scrolling, Recheck = false }
                : view with { Recheck = !story.LogicalView!.Scrolling });
        }
        if (story.Wait is TextCloseWait)
            return WindowsMoving(story) ? story : story.Copy(story.Cursor is { } closeCursor ? ProgramRunner.Next(closeCursor) : null,
                textWindow: new ClosedTextWindow(), logicalText: story.LogicalText! with { Open = false, Indicator = 0, IndicatorVisible = false });
        var wait = (FieldTextWait)story.Wait!;
        var window = story.LogicalText!;
        switch (wait.Phase)
        {
            case FieldTextPhase.ClearToken: wait = wait with { Phase = FieldTextPhase.Tokens }; break;
            case FieldTextPhase.ClearFirst: wait = wait with { Phase = FieldTextPhase.ClearSecond }; break;
            case FieldTextPhase.ClearSecond:
                window = new(Open: true, AnimationLength: 8, OriginY: 29, DestinationY: 19);
                wait = wait with { Phase = FieldTextPhase.Opening, Remaining = 8 }; break;
            case FieldTextPhase.Opening:
                if (wait.Remaining == 1) story = story.Copy(story.Cursor, story.Wait, typewriting: true);
                wait = wait with { Remaining = wait.Remaining - 1, Phase = wait.Remaining == 1 ? FieldTextPhase.Tokens : wait.Phase }; break;
            case FieldTextPhase.TextPause:
                if (wait.Remaining == 1) story = story.Copy(story.Cursor, story.Wait, typewriting: wait.SavedTypewriting);
                wait = wait with { Remaining = wait.Remaining - 1, Phase = wait.Remaining == 1 ? FieldTextPhase.Tokens : wait.Phase }; break;
            case FieldTextPhase.GlyphCursor:
                int delay = TypewriteDelay(story.TextSettings!, 0);
                wait = wait with { Phase = delay == 0 ? FieldTextPhase.Tokens : FieldTextPhase.GlyphDelay, Remaining = delay }; break;
            case FieldTextPhase.GlyphDelay:
                wait = wait with { Remaining = wait.Remaining - 1, Phase = wait.Remaining == 1 ? FieldTextPhase.Tokens : wait.Phase }; break;
            case FieldTextPhase.Scroll:
                if (wait.Remaining == 1) window = window with { Y = unchecked((byte)(window.Y - 16)) };
                wait = wait with { Remaining = wait.Remaining - 1, Phase = wait.Remaining == 1 ? FieldTextPhase.Tokens : wait.Phase }; break;
            default: throw new BattleRuleException("field-text-not-mandatory", "story.text");
        }
        return Normalize(story.Copy(story.Cursor, wait, logicalText: window));
    }

    internal static StoryState Accepted(StoryState story, WaitToken nextToken)
    {
        var wait = (FieldTextWait)story.Wait!;
        int next = wait.End + 1;
        story = story.Copy(story.Cursor, logicalText: story.LogicalText! with { Indicator = 0, IndicatorVisible = false }, typewriting: true);
        if (next == wait.Units.Count) return story.Copy(ProgramRunner.Next(story.Cursor!.Value), typewriting: false);
        return Normalize(story.Copy(story.Cursor, Span(nextToken, wait.Text, wait.Units, next, FieldTextPhase.Tokens, wait.FirstGlyph) with
            { DisplayStart = wait.DisplayStart, SourceTokenCount = wait.SourceTokenCount, DisplayNames = wait.DisplayNames }));
    }
}
