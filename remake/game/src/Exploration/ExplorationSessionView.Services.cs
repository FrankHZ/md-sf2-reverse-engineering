using Godot;

namespace Sf2.Remake.GodotAdapter.Exploration;

public sealed partial class ExplorationSessionView
{
    private ChurchServiceView _church = null!;
    private ShopServiceView _shop = null!;
    private CaravanServiceView _caravan = null!;
    private MandatoryItemReceiptView _mandatory = null!;
    private bool _churchSaveRequested;

    private void MountServices(Control ui)
    {
        _church = new ChurchServiceView { Name = "ChurchService" }; ui.AddChild(_church);
        _shop = new ShopServiceView { Name = "ShopService" }; ui.AddChild(_shop);
        _caravan = new CaravanServiceView { Name = "CaravanService" }; ui.AddChild(_caravan);
        _mandatory = new MandatoryItemReceiptView { Name = "MandatoryItemReceipt" }; ui.AddChild(_mandatory);
    }

    private void SuspendServices()
    {
        _church?.Suspend(); _shop?.Suspend(); _caravan?.Suspend(); _mandatory?.Suspend();
    }

    private void HideServices()
    {
        _church?.Hide(); _shop?.Hide(); _caravan?.Hide(); _mandatory?.Hide();
        SuspendServices(); _churchSaveRequested = false;
    }

    private void PresentServices(bool layoutOnly = false)
    {
        if (PresentationFailure is not null) { HideServices(); return; }
        _church.Present(_session!, _input, (command, revision) => Send(command, revision, recoverable: true));
        if (PresentationFailure is not null) { HideServices(); return; }
        _shop.Present(_session!, _input, (command, revision) => Send(command, revision, recoverable: true));
        _caravan.Present(_session!, _input, (command, revision) => Send(command, revision, recoverable: true));
        _mandatory.Present(_session!, _input, (command, revision) => Send(command, revision, recoverable: true));
        if (!layoutOnly && _churchSaveRequested && _session!.Current.CanWaitAtInput)
        { _churchSaveRequested = false; RequestServiceSave?.Invoke(); }
    }
}
