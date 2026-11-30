// Sekai.VirtualLiveSettingPage
namespace Sekai;

class VirtualLiveSettingPage
{
    public VirtualLiveSettingPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CollectCurrentSettings(ApplicationLocalSettings settings)
    {
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x19 == 0) goto B15;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveGyro(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveOtherPlayerItem(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveItemSE(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveOtherPlayerStamp(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveAutoAction(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveOtherRoomItem(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveOtherPlayerName(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveOtherPlayerMessage(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveOtherRoomMessage(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_StreamingLiveCameraShake(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        ApplicationLocalSettings.set_VirtualLiveActionButton(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        ApplicationLocalSettings.set_VirtualLiveVisibleAvatar(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        TailCall(Sekai.ApplicationLocalSettings.set_StreamingLiveEnableSe);

    B15:
        UnresolvedCall();
    }

    public void Initialize(ApplicationLocalSettings settings)
    {
        if (x1 == 0) goto B15;
        _ = ApplicationLocalSettings.VirtualLiveGyro;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerItem;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveItemSE;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerStamp;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveAutoAction;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveOtherRoomItem;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerName;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerMessage;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveOtherRoomMessage;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.StreamingLiveCameraShake;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveActionButton;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveVisibleAvatar;
        if (x21 == 0) goto B15;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        _ = ApplicationLocalSettings.StreamingLiveEnableSe;
        if (x20 == 0) goto B15;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B15:
        UnresolvedCall();
    }

}
