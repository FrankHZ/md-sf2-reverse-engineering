using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.GodotAdapter;

internal sealed partial class PreviewAssetPreloader
{
    internal async Task<ScenarioReadResult> GetSmithSceneAsync(bool useCampaign, bool pickup)
    {
        if (!useCampaign || _campaignBaseTask is null)
            return new ScenarioReadRejected(new(SessionFailureKind.ContentError, "smith-preview-config",
                "SF2_PRIVATE_EXPLORATION_CONTENT", "Load the registered campaign media selection for Dwarven Smith."));
        var campaign = await _campaignBaseTask;
        if (campaign is not ExplorationReadAccepted world) return campaign;
        return await Task.Run(() => PrepareSmith(world, pickup));
    }

    private static ScenarioReadResult PrepareSmith(ExplorationReadAccepted world, bool pickup)
    {
        try
        {
            // MithrilVillageTests.StartVisit flags plus F518 for the two Hassan searches.
            // Carry only the resulting party and pickup flags between these controlled starts.
            int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 156, 399, 440, 442, 443, 484, 485,
                486, 487, 508, 518, 532, 533, 534, 535, 536, 537, 611, 830, 833, 836, 900, 910, 999];
            var initial = world.Start.Party;
            var party = new BattleStartInput(initial.Encounter, initial.Actors, initial.MainSeed, initial.ThinkingSeed,
                10_000, initial.NewBattle, initial.ActiveAllies, initial.ItemCustody);
            foreach (var (x, y, facing) in new[] { (15, 39, (byte)3), (2, 11, (byte)2) })
            {
                var search = Start(DeriveCampaignStart(world, "map-9", x, y, facing, flags, party));
                Submit(search, new Search());
                if (search.Current.Story.Wait is not FieldSearchWait
                    { Result: { Kind: FieldSearchKind.Item, ItemWord: 123, Receipt: { } receipt } })
                    throw new InvalidOperationException("Expected Mithril at the Hassan search point.");
                flags = [.. flags, receipt.Flag];
                party = search.Current.Exploration!.Party;
            }

            // Carry the paid party into a fresh Map29 start with F80 set. SmithService
            // still owns the roll, price, order and eligibility at the next Talk.
            ExplorationReadAccepted Workshop() => DeriveCampaignStart(world, "map-29", 38, 5, 0, flags, party);
            if (!pickup) return Workshop();

            var order = Start(Workshop());
            Submit(order, new Interact(order.QueryExplorationInteraction()
                ?? throw new InvalidOperationException("No interaction at the workshop.")));
            Advance(order, state => state.Story.Wait is SmithWait);
            SmithWait At(SmithPhase phase) => order.Current.Story.Wait is SmithWait wait && wait.Phase == phase
                ? wait : throw new InvalidOperationException($"Expected smith phase {phase}.");
            Submit(order, new ContinueSmith(At(SmithPhase.Introduction).Token));
            var holder = At(SmithPhase.Holder);
            Submit(order, new SelectSmithMember(holder.Token, holder.Offer, new("ally-0")));
            var material = At(SmithPhase.Material);
            Submit(order, new SelectSmithMaterial(material.Token, 2, material.MaterialPack[2]));
            var customer = At(SmithPhase.Customer);
            Submit(order, new SelectSmithMember(customer.Token, customer.Offer, new("ally-24")));
            var quote = At(SmithPhase.Confirm);
            Submit(order, new AnswerSmith(quote.Token, quote.Offer, true));
            At(SmithPhase.Paid);
            party = order.Current.Exploration!.Party;
            return Workshop();
        }
        catch (Exception error) when (error is InvalidOperationException or KeyNotFoundException)
        {
            return new ScenarioReadRejected(new(SessionFailureKind.ContentError, "smith-preview-start",
                "preview", error.Message));
        }
    }

    private static GameSession Start(ExplorationReadAccepted input)
    {
        var outcome = GameSession.Start(input.Definition, input.Start);
        if (outcome is SessionStartFailed failed) throw new InvalidOperationException(failed.Failure.Code);
        var session = ((SessionStarted)outcome).Session;
        Advance(session, state => state.CanWaitAtInput);
        return session;
    }

    private static void Submit(GameSession session, SessionCommand command)
    {
        var state = session.Current;
        if (session.Submit(new(state.SessionId, state.Revision, null, command)).Failure is { } failure)
            throw new InvalidOperationException(failure.Code);
    }

    private static void Advance(GameSession session, Func<SessionSnapshot, bool> done)
    {
        for (int step = 0; step < 2000; step++)
        {
            var state = session.Current;
            if (done(state)) return;
            var sprite = state.Exploration!.AllEntities.FirstOrDefault(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest);
            Submit(session, sprite is not null ? new EntitySpriteReady(sprite.Slot, sprite.SpriteRequest) : state.Story.Wait switch
            {
                FieldTextWait { LogicalDone: true, Revealed: false } text => new CompleteTextReveal(text.Token),
                FieldTextWait text when state.CanWaitForText => new Acknowledge(text.Token),
                FullFadeWait { ActualDone: false } fade => new CompletePresentation(fade.Token, fade.Kind),
                PresentationWait cue => new CompletePresentation(cue.Token, cue.Cue.Kind),
                var wait => new AdvanceSimulation(wait?.Token),
            });
        }
        throw new InvalidOperationException($"Smith preview stalled at {session.Current.Story.Wait?.GetType().Name}.");
    }
}
