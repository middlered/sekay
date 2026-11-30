// Sekai.CharacterFilterEventStoryArchiveDialog
namespace Sekai;

class CharacterFilterEventStoryArchiveDialog
{
    public CharacterFilterEventStoryArchiveDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    public ScreenLayerArchiveEventSelect.EventStoryReadStatusFilterType GetCurrentSelectEventStoryReadStatusFilterType()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.get_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    public ScreenLayerArchiveEventSelect.EventStoryFilterType GetCurrentSelectFilterType()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.get_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    public ScreenLayerArchiveEventSelect.JoinVirtualLiveStatusFilterType GetCurrentSelectVirtualLiveJoinStatusFilterType()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.get_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    public void SetCurrentSelectFilterType(ScreenLayerArchiveEventSelect.EventStoryFilterType filterType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    public void SetCurrentSelectStoryReadStatusFilterType(ScreenLayerArchiveEventSelect.EventStoryReadStatusFilterType filterType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    public void SetCurrentSelectVirtualLiveJoinedStatusFilterType(ScreenLayerArchiveEventSelect.JoinVirtualLiveStatusFilterType filterType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B2:
        UnresolvedCall();
    }

}
