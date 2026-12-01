// Sekai.VirtualLiveRoomIdCreateContent
namespace Sekai;

class VirtualLiveRoomIdCreateContent
{
    public VirtualLiveRoomIdCreateContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Cancel()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void CloseConnectionDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void CloseMatchingSubWindow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.VirtualLiveUtility.InterruptionLoading);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.InterruptionLoading);
    }

    private void DestroyOrganizer()
    {
        if (x0 == 0) goto B3;
        VirtualLive.MatchingOrganizer.Disconnect(/* … */);
        if (x0 == 0) goto B4;
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnCancelConnectDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B13;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B12:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B11;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;
    }

    private void OnClickCancel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        VirtualLiveUtility.InterruptionLoading(/* … */);
        if (x8 == 0) goto B6;

    B3:
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        VirtualLiveUtility.InterruptionLoading(/* … */);
        if (x8 != 0) goto B3;

    B6:
        return;
    }

    private void OnClickCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        RoomIDCopyCompleteSubWindowDialog.Create(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        TailCall(Sekai.RoomIDCopyCompleteSubWindowDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickCreate()
    {
        // Generated implementations: 1, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        UnresolvedCall();
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B9;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B10;
        goto B31;

    B9:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B31;

    B10:
        if (x21 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B30;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B31;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (w8 == 0) goto B26;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B22:
        if (x20 != 0) goto B28;
        goto B37;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B27:
        UnresolvedCall();
        if (x20 == 0) goto B37;

    B28:
        Common1ButtonDialog.SetWordingText(/* … */);
        if (x8 == 0) goto B33;
        TailJumpIndirect(x2);

    B30:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B15;

    B31:
        if (x8 == 0) goto B37;
        // cmp w8, #4
        if (ArmCondition.NE) goto B34;

    B33:
        return;

    B34:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TailCall(Sekai.VirtualLiveUtility.ShowTutorialStoryFromSelect);

    B37:
        UnresolvedCall();
    }

    private void OnFinishGeneratedPrivateNumber(Nullable<int> virtualLiveId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B14;
        CallIndirect(x9);

    B14:
        if (x0 == 0) goto B17;
        VirtualLive.MatchingOrganizer.Disconnect(/* … */);
        if (x0 == 0) goto B18;
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnGeneratePrivateNumberFailed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B27;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B15:
        if (w8 == 0) goto B21;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B17:
        if (x20 != 0) goto B23;
        goto B27;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B22:
        UnresolvedCall();
        if (x20 == 0) goto B27;

    B23:
        Common1ButtonDialog.SetWordingText(/* … */);
        if (x0 == 0) goto B26;
        VirtualLive.MatchingOrganizer.Disconnect(/* … */);
        if (x0 == 0) goto B27;
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        TailCall(Unresolved);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private void OnJoinRoom(Nullable<int> virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.VirtualLiveUtility.TransitionLobby);
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterVirtualLive masterVirtualLive, Action onSuccessReserveRoomAction, Action onReserveCancelAction, Action onClickCancelAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B34;
        if (x0 == 0) goto B32;
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B9:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        if (x23 == 0) goto B32;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B36;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x22 == 0) goto B37;
        Common1ButtonDialog.SetWordingText(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        UnresolvedCall();
        CallConstructor<VirtualLive.MatchingOrganizer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x25 != 0) goto B29;
        if (x24 == 0) goto B41;

    B29:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B39;
        VirtualLive.MatchingOrganizer.GenerateReserveRoom(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B70;

    B33:
        UnresolvedCall();
        goto B70;

    B34:
        UnresolvedCall();
        goto B70;

    B35:
        UnresolvedCall();
        goto B70;

    B36:
        UnresolvedCall();
        goto B70;

    B37:
        UnresolvedCall();
        goto B70;

    B38:
        UnresolvedCall();
        goto B70;

    B39:
        UnresolvedCall();
        goto B70;

    B40:
        UnresolvedCall();
        UnresolvedCall();
        goto B70;

    B41:
        UnresolvedCall();
        goto B70;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.LogUtility.LogException(/* … */);
        if (x8 == 0) goto B31;
        TailJumpIndirect(x2);

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
    }

}
