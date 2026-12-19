using Godot;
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

    private string ServiceIcon(CaravanAction action)
    {
        string key = $"caravan.service.{action}";
        if (_icons.Local(key) is not null) return key;

        using var image = Image.CreateEmpty(16, 16, false, Image.Format.Rgba8);
        void Block(int x, int y, int width, int height, Color color) =>
            image.FillRect(new(x, y, width, height), color);

        var light = StoryTheme.SectionHeaderColor;
        var dark = new Color(StoryTheme.ActionNormal);
        var gold = StoryTheme.Selected;
        switch (action)
        {
            case CaravanAction.Join:
            case CaravanAction.Purge:
                // Bust with a plus or minus badge.
                Block(4, 1, 4, 6, light);
                Block(3, 2, 6, 4, Colors.White);
                Block(3, 8, 6, 6, light);
                Block(1, 10, 6, 4, light);
                Block(7, 9, 3, 5, dark);
                bool join = action == CaravanAction.Join;
                var badge = join ? new Color("76f5b2") : new Color("ff9783");
                Block(8, 10, 7, 2, badge);
                if (join) Block(10, 7, 2, 8, badge);
                break;
            case CaravanAction.Depot:
                // Banded chest with a central clasp.
                Block(2, 2, 12, 12, gold);
                Block(1, 3, 14, 10, gold);
                Block(4, 3, 8, 10, new Color("ce7547"));
                Block(1, 6, 14, 2, dark);
                Block(6, 5, 4, 5, gold);
                Block(7, 7, 2, 2, dark);
                break;
            case CaravanAction.Item:
                // Travel pack with a handle and front pocket.
                Block(5, 1, 6, 4, gold);
                Block(7, 2, 2, 2, dark);
                Block(3, 4, 10, 11, light);
                Block(2, 5, 12, 8, light);
                Block(4, 8, 8, 6, dark);
                Block(5, 10, 6, 3, new Color("54c7ca"));
                Block(7, 7, 2, 3, gold);
                break;
        }
        _icons.BindLocal(key, ImageTexture.CreateFromImage(image));
        return key;
    }
}
