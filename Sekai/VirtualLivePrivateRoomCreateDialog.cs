// Sekai.VirtualLivePrivateRoomCreateDialog
namespace Sekai;

class VirtualLivePrivateRoomCreateDialog
{
    public VirtualLivePrivateRoomCreateDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        TailCall(Sekai.DialogBase.Close);
    }

    private void CloseConnectionDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B9:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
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

    public void DropdownValueChanged(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private void OnCancelConnectDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B11;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B4:
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B9;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B6:
        return;
    }

    protected override void OnClickCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.InterruptionLoading(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickCancel);
    }

    public void OnClickCopy()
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

    protected override void OnClickOK()
    {
        // Generated implementations: 1, 288 bytes total.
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
        if (x20 == 0) goto B26;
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
        goto B20;

    B9:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B20;

    B10:
        if (x21 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B19;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B20;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        TailJumpIndirect(x2);

    B19:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B15;

    B20:
        if (x8 == 0) goto B26;
        // cmp w8, #4
        if (ArmCondition.NE) goto B23;
        return;

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        VirtualLiveUtility.ShowTutorialStoryFromSelect(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B26:
        UnresolvedCall();
    }

    private void OnFinishGeneratedPrivateNumber(Nullable<int> virtualLiveId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B4:
        if (w8 == 0) goto B12;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B20;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B25:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B13:
        // cmp w8, #4
        if (ArmCondition.GE) goto B20;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        VirtualLive.MatchingOrganizer.Disconnect(/* … */);
        if (x0 == 0) goto B24;
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        UnresolvedCall();

    B19:
        Common2ButtonDialog.Open(/* … */);
        goto B23;

    B20:
        if (x0 == 0) goto B23;
        VirtualLive.MatchingOrganizer.Disconnect(/* … */);
        if (x0 == 0) goto B24;
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        TailCall(Unresolved);

    B23:
        return;

    B24:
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
        if (w0 != 0) goto B18;
        goto B10;

    B5:
        UnresolvedCall();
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

    B18:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B17;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        VirtualLive.MatchingOrganizer.Disconnect(/* … */);
        if (x0 == 0) goto B17;
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        TailCall(Unresolved);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.InterruptionLoading(/* … */);
        TailJumpIndirect(x2);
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

    public override void Open()
    {
        return;
    }

    public void Setup(MasterVirtualLive masterVirtualLive)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        if (x21 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.IsPassedCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B11:
        if (x22 == 0) goto B17;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.IsPassedCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B41;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        CallIndirect(x9);
        goto B33;

    B21:
        if (x20 == 0) goto B35;
        System.String.Format(/* … */);
        if (x23 == 0) goto B36;
        CallIndirect(x9);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B37;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<VirtualLive.MatchingOrganizer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B39;
        // cmp x22, #0
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B40;
        VirtualLive.MatchingOrganizer.GenerateReserveRoom(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
        goto B72;

    B35:
        UnresolvedCall();
        goto B72;

    B36:
        UnresolvedCall();
        goto B72;

    B37:
        UnresolvedCall();
        goto B72;

    B38:
        UnresolvedCall();
        goto B72;

    B39:
        UnresolvedCall();
        goto B72;

    B40:
        UnresolvedCall();
        goto B72;

    B41:
        UnresolvedCall();
        goto B72;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        CP.LogUtility.LogException(/* … */);
        TailJumpIndirect(x2);

    B71:
        UnresolvedCall();
        UnresolvedCall();

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
    }

}
