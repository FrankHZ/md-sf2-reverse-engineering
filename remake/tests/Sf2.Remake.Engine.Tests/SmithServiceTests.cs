using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class SmithServiceTests
{
    private static readonly ActorRef Carrier = new("reserve"), Client = new("champion"), Receiver = new("receiver");
    private static readonly EntityRef Smith = new("smith");

    private static GameSession Visit(ushort[]? orders = null, ushort[]? pack = null, ushort[]? recipient = null,
        uint gold = 5000, bool ready = true, bool empty = false, bool unknown = false,
        BattleClassRule client = BattleClassRule.Hero, bool failedReturn = false, bool cursed = false)
    {
        var read = Admitted("battle-give");
        var original = read.Definition.Encounters.Values.Single();
        var battle = original.WithDeployments(original.Deployments.Select(d =>
        {
            int index = d.Actor == Client ? 0 : d.Actor == Carrier ? 1 : 2;
            var role = index == 0 ? client : index == 1 ? BattleClassRule.UnpromotedKnight : BattleClassRule.Hero;
            var equipment = new BattleEquipmentDefinition(10, [
                new(50, "Old sword", 1 << 12, 4, 1, 1, DamageOnUse: true, Cursed: cursed),
                new(69, "New sword", 1 << 12, 20, 1, 1)]);
            return d with
            {
                Faction = BattleFaction.Ally, Control = BattleControl.Player, AiStrategy = null,
                Definition = new(d.Actor, role, 10, 40, 0, 10, 8, 8, false, 5, [], equipment: equipment),
                Initialization = new(null, 0, 0, 0, 0, AllyPartyMember: index),
            };
        }));
        var map = new ExplorationMapDefinition(new("forge"), new(new ushort[WorkingMapLayout.WordCount]),
            new([new(0, 0, 63, 63)]), [new(Smith, new(2, 1), 3, 32)],
            [new(ExplorationEventKind.Interact, null, null, Smith, new("service", 0))]);
        var world = new ExplorationDefinition([map], [new("service", [new OpenSmith(),
            new WriteFlag(999, true), failedReturn ? new UnsupportedInstruction("stop", "caller") : new EndProgram()])],
            partyFlags: new(3, 0, 32, 3));
        var actors = read.Start.Actors.Select(a => a with
        {
            Hp = (ushort)(a.Actor == Carrier ? 0 : 40),
            SourceLoadout = new(a.Actor == Carrier ? pack ?? [123, 127, 127, 127]
                : a.Actor == Receiver && recipient is not null ? recipient : [127, 127, 127, 127], []),
        });
        var party = new BattleStartInput(read.Start.Encounter, actors, 0xBEEF, 0xCAFE, gold,
            activeAllies: [Client], itemCustody: unknown ? null : new([], new Dictionary<byte, byte>(),
                mithrilOrders: orders is null ? null : new(orders)));
        int[] flags = empty ? [] : ready ? [0, 1, 2, 32, 80] : [0, 1, 2, 32];
        var session = Assert.IsType<SessionStarted>(GameSession.Start(new ScenarioDefinition("smith-test",
            [battle], exploration: world), new ExplorationStartInput(map.Map, new("player"), new(2, 2), 1, 32, flags, party))).Session;
        if (empty || unknown)
            Assert.Equal(empty ? "smith-empty-party" : "smith-custody-unavailable", Send(session, new Interact(Smith)).Failure!.Code);
        else Accept(session, new Interact(Smith));
        return session;
    }

    private static BattleStartInput Party(GameSession s) => s.Current.Exploration!.Party;
    private static MithrilOrders Orders(GameSession s) => Party(s).ItemCustody!.MithrilOrders;
    private static BattleActorStartInput Actor(GameSession s, ActorRef id) => Party(s).Actors.Single(a => a.Actor == id);
    private static SmithWait At(GameSession s, SmithPhase phase)
    {
        var wait = Assert.IsType<SmithWait>(s.Current.Story.Wait);
        Assert.Equal(phase, wait.Phase);
        return wait;
    }
    private static void Next(GameSession s, SmithPhase phase) => Accept(s, new ContinueSmith(At(s, phase).Token));
    private static void Back(GameSession s, SmithPhase phase) => Accept(s, new BackSmith(At(s, phase).Token));
    private static void Choose(GameSession s, SmithPhase phase, ActorRef actor)
    {
        var wait = At(s, phase);
        Accept(s, new SelectSmithMember(wait.Token, wait.Offer, actor));
    }
    private static void Answer(GameSession s, SmithPhase phase, bool yes)
    {
        var wait = At(s, phase);
        Accept(s, new AnswerSmith(wait.Token, wait.Offer, yes));
    }
    private static void Material(GameSession s, int slot = 0, ushort word = 123)
    {
        Choose(s, SmithPhase.Holder, Carrier);
        Accept(s, new SelectSmithMaterial(At(s, SmithPhase.Material).Token, slot, word));
    }
    private static void Order(GameSession s)
    {
        Material(s);
        Choose(s, SmithPhase.Customer, Client);
        Answer(s, SmithPhase.Confirm, true);
    }
    private static void Reject(GameSession s, SessionCommand command)
    {
        var before = s.Current;
        Assert.NotNull(Send(s, command).Failure);
        Assert.Same(before, s.Current);
    }

    [Fact]
    public void CancellationWrongMaterialAndClassRetryDoNotDrawOrCharge()
    {
        var s = Visit(pack: [0, 379, 123, 127], client: BattleClassRule.Phoenix);
        var before = Party(s);
        Next(s, SmithPhase.Introduction);
        Assert.Equal(new[] { Carrier }, At(s, SmithPhase.Holder).Members);
        Reject(s, new Move(ExplorationDirection.West));
        Reject(s, new BackShop(At(s, SmithPhase.Holder).Token));
        Reject(s, new OpenAdventureDepot());
        Reject(s, new FieldDrop(Carrier, 2, 123));
        Choose(s, SmithPhase.Holder, Carrier);
        var token = At(s, SmithPhase.Material).Token;
        Reject(s, new SelectSmithMaterial(token, 0, 123));
        Reject(s, new SelectSmithMaterial(token, 3, 127));
        Back(s, SmithPhase.Material);
        Material(s, 1, 379);
        Next(s, SmithPhase.WrongMaterial);
        Material(s, 2);
        Assert.Equal(new[] { Client, Carrier, Receiver }, At(s, SmithPhase.Customer).Members);
        Choose(s, SmithPhase.Customer, Carrier);
        Next(s, SmithPhase.Unpromoted);
        Choose(s, SmithPhase.Customer, Client);
        Next(s, SmithPhase.Ineligible);
        Choose(s, SmithPhase.Customer, Receiver);
        Answer(s, SmithPhase.Confirm, false);
        Next(s, SmithPhase.Declined);
        Choose(s, SmithPhase.Customer, Receiver);
        Back(s, SmithPhase.Confirm);
        Next(s, SmithPhase.Declined);
        Back(s, SmithPhase.Customer);
        Back(s, SmithPhase.Holder);
        Assert.Contains(999, s.Current.Story.Flags);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(before.MainSeed, Party(s).MainSeed);
        Assert.Equal(before.Gold, Party(s).Gold);
        Assert.Equal(before.Actors, Party(s).Actors);
        Assert.True(Orders(s).IsEmpty);
        Assert.Contains(80, s.Current.Story.Flags);
    }

    [Fact]
    public void UnknownCustodyEmptyMembershipAndInsufficientFundsCannotPay()
    {
        Assert.Null(Party(Visit(unknown: true)).ItemCustody);
        Assert.True(Orders(Visit(empty: true)).IsEmpty);
        var s = Visit(gold: 4999);
        var before = Party(s);
        Next(s, SmithPhase.Introduction);
        Order(s);
        Next(s, SmithPhase.InsufficientGold);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(before.Actors, Party(s).Actors);
        Assert.Equal(4999u, Party(s).Gold);
        Assert.Equal(before.MainSeed, Party(s).MainSeed);
        Assert.True(Orders(s).IsEmpty);
    }

    [Fact]
    public void IdenticalMaterialAndConfirmationStillRequireTheirOwnSessionRevisionAndWait()
    {
        var s = Visit(pack: [123, 123, 127, 127], gold: 10000);
        Next(s, SmithPhase.Introduction);
        Material(s);
        Choose(s, SmithPhase.Customer, Client);
        var first = At(s, SmithPhase.Confirm);
        var command = new AnswerSmith(first.Token, first.Offer, true);
        var before = s.Current;
        Reject(s, new AnswerSmith(first.Token, first.Offer with { MaterialSlot = 1 }, true));
        Reject(s, new AnswerSmith(first.Token, first.Offer with { ClassId = 16 }, true));
        Assert.Equal("stale-input", s.Submit(new(Guid.NewGuid(), before.Revision, null, command)).Failure!.Code);
        Accept(s, command);
        Assert.Equal(before.Revision + 1, s.Current.Revision);
        Assert.Equal(0x0007BEEFu, Party(s).MainSeed);
        Assert.Equal(0xCAFEu, Party(s).ThinkingSeed);
        Assert.Equal(5000u, Party(s).Gold);
        Assert.Equal(new ushort[] { 69, 0, 0, 0 }, Orders(s));
        Assert.DoesNotContain(80, s.Current.Story.Flags);
        Next(s, SmithPhase.Paid);
        Answer(s, SmithPhase.Another, true);
        Material(s);
        Choose(s, SmithPhase.Customer, Client);
        var second = At(s, SmithPhase.Confirm);
        Assert.Equal(first.Offer, second.Offer);
        Assert.NotEqual(first.Token, second.Token);
        Reject(s, command);
        Assert.Equal("stale-input", s.Submit(new(before.SessionId, before.Revision, null,
            new AnswerSmith(second.Token, second.Offer, true))).Failure!.Code);
        Answer(s, SmithPhase.Confirm, false);
        Next(s, SmithPhase.Declined);
        Back(s, SmithPhase.Customer);
        Back(s, SmithPhase.Holder);
        Assert.Equal(5000u, Party(s).Gold);
        Assert.Equal(123, Actor(s, Carrier).SourceLoadout!.Items[0]);
        Assert.Equal(new ushort[] { 69, 0, 0, 0 }, Orders(s));
    }

    [Fact]
    public void DeclineZeroTakeTwoPayIntoOneAndReopenWithBothOrdersPending()
    {
        var s = Visit([69, 0, 69, 0]);
        var first = At(s, SmithPhase.Recipient);
        Assert.Equal(0, first.Offer.OrderSlot);
        Back(s, SmithPhase.Recipient);
        Next(s, SmithPhase.Declined);
        var second = At(s, SmithPhase.Recipient);
        Assert.Equal(2, second.Offer.OrderSlot);
        Reject(s, new SelectSmithMember(second.Token, first.Offer, Receiver));
        Choose(s, SmithPhase.Recipient, Receiver);
        Assert.Equal(new ushort[] { 69, 0, 0, 0 }, Orders(s));
        Back(s, SmithPhase.Equip);
        Next(s, SmithPhase.Carried);
        Next(s, SmithPhase.MoreWork);
        Assert.Contains(80, s.Current.Story.Flags);
        Order(s);
        Assert.Equal(new ushort[] { 69, 69, 0, 0 }, Orders(s));
        Next(s, SmithPhase.Paid);
        Back(s, SmithPhase.Another);
        Next(s, SmithPhase.Declined);
        Accept(s, new Interact(Smith));
        Assert.Null(At(s, SmithPhase.Pending).Offer.Weapon);
        Next(s, SmithPhase.Pending);
        Next(s, SmithPhase.MoreWork);
        Back(s, SmithPhase.Holder);
        Assert.Equal(new ushort[] { 69, 69, 0, 0 }, Orders(s));
        Assert.Equal(new ushort[] { 69, 127, 127, 127 }, Actor(s, Receiver).SourceLoadout!.Items);
    }

    [Fact]
    public void FourthPaymentEndsPlacementAndFullRevisitCannotOrder()
    {
        var s = Visit([43, 0, 43, 43], ready: false);
        Next(s, SmithPhase.Pending);
        Next(s, SmithPhase.MoreWork);
        Order(s);
        Next(s, SmithPhase.Paid);
        Next(s, SmithPhase.Limit);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(new ushort[] { 43, 69, 43, 43 }, Orders(s));
        Accept(s, new Interact(Smith));
        Next(s, SmithPhase.Pending);
        Assert.True(s.Current.CanWaitAtInput);
        s = Visit([43, 69, 43, 43]);
        for (int i = 0; i < 4; i++)
        {
            Assert.Equal(i, At(s, SmithPhase.Recipient).Offer.OrderSlot);
            Back(s, SmithPhase.Recipient);
            Next(s, SmithPhase.Declined);
        }
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal(new ushort[] { 43, 69, 43, 43 }, Orders(s));
    }

    [Fact]
    public void FullPackPreservesOrderAndIncompatibleRecipientMayReselectOrCarry()
    {
        var s = Visit([69, 69, 0, 0], recipient: [0, 0, 0, 0]);
        Choose(s, SmithPhase.Recipient, Receiver);
        Answer(s, SmithPhase.Full, false);
        Next(s, SmithPhase.Declined);
        Choose(s, SmithPhase.Recipient, Receiver);
        Answer(s, SmithPhase.Full, true);
        Assert.Equal(166, Assert.Single(At(s, SmithPhase.Recipient).Messages).Text);
        Choose(s, SmithPhase.Recipient, Carrier);
        Answer(s, SmithPhase.Carry, false);
        Assert.Equal(new ushort[] { 69, 69, 0, 0 }, Orders(s));
        Choose(s, SmithPhase.Recipient, Carrier);
        Answer(s, SmithPhase.Carry, true);
        Assert.Equal(new ushort[] { 123, 69, 127, 127 }, Actor(s, Carrier).SourceLoadout!.Items);
        Assert.Equal(new ushort[] { 0, 0, 0, 0 }, Actor(s, Receiver).SourceLoadout!.Items);
        Assert.Equal(new ushort[] { 69, 0, 0, 0 }, Orders(s));
        Next(s, SmithPhase.Carried);
        Next(s, SmithPhase.MoreWork);
        Back(s, SmithPhase.Holder);
        Accept(s, new Interact(Smith));
        Assert.Equal(0, At(s, SmithPhase.Recipient).Offer.OrderSlot);
        Choose(s, SmithPhase.Recipient, Client);
        Assert.True(Orders(s).IsEmpty);
        Answer(s, SmithPhase.Equip, false);
        Next(s, SmithPhase.Carried);
        Assert.Equal(69, Actor(s, Client).SourceLoadout!.Items[0]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OptionalEquipmentRechecksActualHolePreservesDamageAndRefreshesAttackAndCurse(bool cursed)
    {
        var s = Visit([0, 69, 0, 0], recipient: [434, 127, 0, 127], cursed: cursed, failedReturn: true);
        var before = s.Current.Revision;
        Choose(s, SmithPhase.Recipient, Receiver);
        Assert.Equal(before + 1, s.Current.Revision);
        var equip = At(s, SmithPhase.Equip);
        Assert.Equal(1, equip.Offer.ItemSlot);
        Assert.True(Orders(s).IsEmpty);
        Reject(s, new AnswerSmith(equip.Token, equip.Offer with { ItemSlot = 2 }, true));
        Assert.Equal(new ushort[] { 434, 69, 0, 127 }, Actor(s, Receiver).SourceLoadout!.Items);
        Answer(s, SmithPhase.Equip, true);
        Next(s, cursed ? SmithPhase.Blocked : SmithPhase.Equipped);
        Next(s, SmithPhase.MoreWork);
        Assert.Equal("program-opcode", Send(s, new BackSmith(At(s, SmithPhase.Holder).Token)).Failure!.Code);
        Assert.Equal(cursed, CurseRules.Present(Actor(s, Receiver).Status));
        Assert.Equal(cursed ? new ushort[] { 434, 69, 0, 127 } : [306, 197, 0, 127],
            Actor(s, Receiver).SourceLoadout!.Items);
        Assert.Equal((byte)(cursed ? 14 : 30), s.QueryPartyDetails()!.Members.Single(m => m.Carried.Actor == Receiver).Attack);
        Assert.True(Orders(s).IsEmpty);
        Assert.Contains(80, s.Current.Story.Flags);
        Assert.Equal(0xBEEFu, Party(s).MainSeed);
    }
}
