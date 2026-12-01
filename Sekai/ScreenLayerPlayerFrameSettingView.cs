// Sekai.ScreenLayerPlayerFrameSettingView
namespace Sekai;

class ScreenLayerPlayerFrameSettingView
{
    public ScreenLayerPlayerFrameSettingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MultiLivePlayerCellBase.Dispose);

    B3:
        UnresolvedCall();
    }

    public void EnabledSettingButton(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void OnLongTap(int playerFrameId)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void OnSelectFrame(int playerFrameId)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        FixedSizeReuseScroller.Refresh(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void RefreshPlayerCellFrame(PlayerInfo playerCellData)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        TailCall(Sekai.MultiLivePlayerCellBase.RefreshPlayerFrame);

    B3:
        if (x0 != 0) goto B2;

    B4:
        UnresolvedCall();
    }

    public void RefreshView(ScreenLayerPlayerFrameSettingModel model)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B13;
        if (x0 != 0) goto B14;
        goto B8;

    B13:
        if (x0 == 0) goto B8;

    B14:
        MultiLivePlayerCellBase.RefreshPlayerFrame(/* … */);
        if (x0 == 0) goto B8;
        FixedSizeReuseScroller.Refresh(/* … */);
        ScreenLayerPlayerFrameSettingModel.HasPlayerFrame(/* … */);
        if (w0 == 0) goto B5;
        ScreenLayerPlayerFrameSettingModel.GetSettingPlayerFrameModel(/* … */);
        if (x0 == 0) goto B8;
        _ = PlayerFrameModel.PlayerFrameId;
        // cmp w21, w0
        goto B6;

    B5:

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void Setup(Action onSetting, Action listPreview, Action<int> onSelectFrame, Action<int> onPlayerFrameLongTap, ScreenLayerPlayerFrameSettingModel model)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x19 == 0) goto B6;
        ScreenLayerPlayerFrameSettingView.SetupPlayerCell(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        ScreenLayerPlayerFrameSettingModel.HasPlayerFrame(/* … */);
        TailCall(Sekai.ScreenLayerPlayerFrameSettingView.SetupScroller);

    B6:
        UnresolvedCall();
    }

    private void SetupPlayerCell(PlayerInfo playerCellData)
    {
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.Setup(/* … */);
        if (x0 == 0) goto B5;
        MultiLivePlayerCellBase.HideSelectDifficulty(/* … */);
        if (x0 == 0) goto B5;
        MultiLivePlayerCellBase.HideReady(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupScroller(bool hasPlayerFrame, ScreenLayerPlayerFrameSettingModel model)
    {
        // Generated implementations: 1, 424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B10:
        UnresolvedCall();
    }

}
