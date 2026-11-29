using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class CreedRestorationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    public void SpecialResidentDoesNotConsumeTheNextOrdinarySlotOrChangeFollowerIdentities(int followerCount)
    {
        var followers = Enumerable.Range(0, followerCount).Select(i => new MapFollowerSpawn(i + 7, i + 7)).ToArray();
        var allocation = MapEntityAllocator.Allocate([212, 219, 252, 222, 200, 63, 63], followers, 30, 128, 0);
        Assert.Equal(47, allocation.Aliases[130]);
        Assert.Equal(followerCount + 3, allocation.Aliases[131]);
        Assert.Equal(followerCount + 6, allocation.Aliases[134]);
        Assert.Equal(252, allocation.Slots.Single(row => row.Slot == 47).Sprite);
        for (int i = 0; i < followerCount; i++) Assert.Equal(i + 1, allocation.Aliases[i + 7]);
        Assert.Equal(0, allocation.Aliases[0]);
    }
}
