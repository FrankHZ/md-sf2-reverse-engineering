namespace Sf2.Remake.Application.Runtime.Exploration;

// Only a fresh Battle44 (or its timed save) owns a clock. Legacy attempts stay unranked.
public readonly record struct FairyWoodsTrial(int? Steps = null, int? BestSeconds = null,
    int? ResultSeconds = null, bool NewBest = false)
{
    internal const string Encounter = "battle-44";
    internal const int StepsPerSecond = 60;
    public int? Seconds => Steps / StepsPerSecond;

    internal FairyWoodsTrial Start() => new(0, BestSeconds);
    internal FairyWoodsTrial Finish(bool victory)
    {
        if (!victory || Steps is not > 0) return new(null, BestSeconds);
        int seconds = Steps.Value / StepsPerSecond;
        bool improved = BestSeconds is null || seconds < BestSeconds;
        return new(null, improved ? seconds : BestSeconds, seconds, improved);
    }
}
