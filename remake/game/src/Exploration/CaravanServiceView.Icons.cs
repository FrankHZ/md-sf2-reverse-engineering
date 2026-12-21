using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class CaravanServiceView
{
    private string? MemberIcon(PartyMemberDetails member)
    {
        var sprite = PartyStatusView.SpriteFor(_session, member);
        var portrait = MemberPortrait.ForSprite(_session.Definition.Exploration?.Visuals, sprite,
            _input.Settings.GraphicsMode == "hd");
        if (portrait is null) return null;

        string key = $"caravan.portrait.{portrait.Id}.{(portrait.Hd ? "hd" : "original")}";
        if (_icons.Local(key) is null)
            _icons.BindLocal(key, ExplorationRasterImages.Portrait(portrait.Visual, hd: portrait.Hd));
        return key;
    }
}
