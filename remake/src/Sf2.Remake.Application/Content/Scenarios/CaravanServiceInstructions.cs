namespace Sf2.Remake.Application.Content.Scenarios;

public sealed record OpenCaravan : StoryInstruction;
// Service messages and the Moun picture use a portrait independent of the interacting NPC.
public sealed record OpenServicePortrait(int Portrait, byte Flags = 0) : StoryInstruction;
