// Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom
namespace Sekai.CheerfulCarnival;

class ScreenLayerCheerfulCarnivalMatchingRoom
{
    public ScreenLayerCheerfulCarnivalMatchingRoom()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public ScreenLayerCheerfulLiveCellPhone AddScreenCellPhone()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private void BootMatchingController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CheerfulCarnival.MatchingController.GetOrCreateInstance(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private void CloseOptionDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetActiveDialog(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (x19 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    private void CloseSpecifiedCommercialTransactionDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.CloseCommonWebviewDialog);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void DisconnectToRoomSelect(string messgeKey = "MSG_MULTIPLAY_ERROR_DISCONNECT", string headerKey = "WORD_DISCONNECT")
    {
        // Generated implementations: 1, 436 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.IsActiveDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (x0 == 0) goto B15;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B12:
        ScreenManager.CloseCommonWebviewDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog);

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B12;

    B15:
        UnresolvedCall();
    }

    public void ErrorDisconnect(bool report = true, ErrorReason errorReason = (ErrorReason)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if ((w21 & (1UL << 0)) != 0) goto B12;
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);

    B12:
        // cmp w20, #0x197
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.DisconnectToRoomSelect);
    }

    public void HideComponent()
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    private void InitComponent()
    {
        // Generated implementations: 1, 284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B21;
        CheerfulCarnival.MatchingRoomPartyView.UpdateView(/* … */);
        if (x0 == 0) goto B21;
        CheerfulCarnival.MatchingRoomPartyView.HideLiveBonus(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x20 == 0) goto B21;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        ScreenLayerHeader.set_EnableButton(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.ScreenLayerHeader.set_EnableLiveBoostButton);

    B19:
        CallIndirect(x8);
        if (w8 != 0) goto B15;
        goto B14;

    B21:
        UnresolvedCall();
    }

    private void OnBackProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B17;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.RemoveScreen(/* … */);

    B17:
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        Multiplay.MultiLiveUtility.RemoveLiveBoostPresent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B16;
        OutGameController.PlayBgm(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenLayerHeader.set_EnableButton);

    B16:
        UnresolvedCall();
    }

    private void OnBackUIScreenOverride(bool isWaitExitAnimation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.BackUIScreen(/* … */);
        if (x0 == 0) goto B9;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.OnBackProcess);

    B9:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B23;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;

    B6:
        ScreenManager.PlayArea(/* … */);
        _ = UnityEngine.Screen.sleepTimeout;
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        Multiplay.MultiLiveUtility.ShowStampScreen(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        CheerfulCarnival.MatchingRoomPartyView.Initialize(/* … */);
        if (x0 == 0) goto B23;
        CheerfulCarnival.MatchingRoomPartyView.SetupMoviePlayerContainer(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.BootMatchingController(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B9:
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        if (x22 == 0) goto B23;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B22;
        goto B23;

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B22:
        UnresolvedCall();
        if (x0 != 0) goto B9;

    B23:
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B44;
        MultiLive.MultiLiveRoomBase.GetMasterMultiLiveLobby(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;
        if (x0 == 0) goto B41;
        if (x22 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B37:
        if (w8 == 0) goto B46;
        UnresolvedCall();
        if (x20 == 0) goto B41;
        ScreenLayerHeader.SetScreenSubName(/* … */);

    B40:
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B41:
        UnresolvedCall();
        goto B62;

    B42:
        UnresolvedCall();
        goto B62;

    B43:
        UnresolvedCall();
        goto B62;

    B44:
        UnresolvedCall();
        goto B62;

    B45:
        UnresolvedCall();
        goto B62;

    B46:
        UnresolvedCall();
        goto B62;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        goto B62;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogException(/* … */);
        goto B40;

    B61:
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnDissolution()
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        return;

    B39:
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B21;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B16:
        if (x0 == 0) goto B38;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B26;

    B21:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.ErrorDisconnect);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B23:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        UnresolvedCall();

    B26:
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = CheerfulCarnival.CarnivalRoomBase.IsDissolutionToRestart;
        if ((w0 & (1UL << 0)) == 0) goto B30;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.RestartToMatching);

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B35;

    B32:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B36;
        goto B38;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B35:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;

    B36:
        ScreenManager.CloseCommonWebviewDialog(/* … */);
        if (x0 == 0) goto B38;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowDissolutionDialog);

    B38:
        UnresolvedCall();
    }

    private void OnErrorCleanup()
    {
        Multiplay.MultiLiveUtility.TransitionMultiRoomSelect(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.OnBackProcess(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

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

    private void OnErrorDisconnected()
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.ErrorDisconnect);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x7b
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B12:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B18;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B18;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnExpiredLimitedTimeMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B18:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B12:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.OnErrorCleanup);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B14:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.OnErrorCleanup);

    B17:
        UnresolvedCall();
    }

    private void OnFinishScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B65;
        if (w9 == 0) goto B66;

    B64:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;

    B41:
        return;

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B64;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B38;
        ScreenLayerInsertNoti.CancelLiveBonusNotice(/* … */);
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;

    B43:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B46;
        CheerfulCarnival.CarnivalRoomBase.GetMusicId(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B47;

    B46:

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if (w20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        MusicUtility.CheckLimitedTimeMusicExpiredAndShowDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;

    B9:
        if (x21 == 0) goto B38;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B58;

    B56:
        if (x19 == 0) goto B38;
        if (x9 == 0) goto B57;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B18;

    B57:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 != 0) goto B25;
        goto B38;

    B22:
        CallIndirect(x8);
        if (x0 != 0) goto B56;

    B58:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.ShowMultiLiveLoading(/* … */);
        return;

    B59:
        CallIndirect(x8);
        if (x19 == 0) goto B38;

    B25:
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        UnresolvedCall();
        if (x19 == 0) goto B38;
        if (x9 == 0) goto B60;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B34;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);
        return;

    B38:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishedError(bool showErrorDialog)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w20 == 0) goto B12;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B6:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B16;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (w20 != 0) goto B4;

    B12:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.OnErrorCleanup);

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B15:
        ScreenManager.CloseCommonWebviewDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog);

    B16:
        UnresolvedCall();
    }

    public void OnForceDissolution()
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

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        return;

    B29:
        if (w9 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B21;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B16:
        if (x0 == 0) goto B28;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B27;

    B21:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.ErrorDisconnect);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B23:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B27:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowDissolutionDialog);

    B28:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (x0 == 0) goto B25;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B20;

    B15:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.DisconnectToRoomSelect);

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if (x0 == 0) goto B25;
        ScreenLayerInsertNoti.CancelAll(/* … */);

    B20:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        CheerfulCarnival.MatchingRoom.ResetVsTeamId(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.InitComponent(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailCall(Sekai.CheerfulCarnival.MatchingRoom.MatchingLanded);

    B25:
        UnresolvedCall();
    }

    private void OnMoveFailed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        Multiplay.MultiLiveUtility.IsActiveDisconnectDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.ErrorDisconnect);
    }

    private void OnRestartMatchingScreen(bool isSuccess)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.Restart);

    B2:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.ErrorDisconnect);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 1932 bytes, 118 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoomPartyView.DetachAllMoviePlayers x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoomPartyView.ReturnAllMoviePlayers x1
        // Async call: Sekai.CheerfulCarnival.MatchingRoomPartyView.StopFinalConfirmMoviePlaybackAsync x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1944 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RemoveScreenCellPhone()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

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

    private void ResetScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B19;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B18:
        TailJumpIndirect(x2);

    B19:
        UnresolvedCall();
    }

    public void Restart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        Multiplay.MultiLiveUtility.RemoveMusicSelectBackground(/* … */);
        Multiplay.MultiLiveUtility.RemoveCheerfulCarnivalVersusMatchAnimation(/* … */);
        Multiplay.MultiLiveUtility.ShowStampScreen(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        CheerfulCarnival.MatchingRoomPartyView.SetupMoviePlayerContainer(/* … */);
        if (x21 == 0) goto B29;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.BootMatchingController(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.InitComponent(/* … */);
        if (x0 == 0) goto B29;
        ScreenLayerHeader.ShowScreen(/* … */);
        if (x0 == 0) goto B29;
        ScreenLayerHeader.set_EnableButton(/* … */);
        if (x0 == 0) goto B29;
        ScreenLayerHeader.set_EnableLiveBoostButton(/* … */);
        if (x0 == 0) goto B29;
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CheerfulCarnival.MatchingRoom.MatchingLandedRestart(/* … */);
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B18:
        if (w8 == 0) goto B27;

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B20:
        if (x0 == 0) goto B29;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.RemoveScreen);

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B23:
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B29;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void RestartToMatching(string messageKey = "MSG_MEMBER_OUT_RESTART_MATCHING")
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowDissolutionDialog);

    B7:
        UnresolvedCall();
    }

    public void RestartToMatchingYesNo(string messageKey = "MSG_MEMBER_OUT_RESTART_MATCHING", string headerKey = "WORD_DISSOLUSION")
    {
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowDissolutionDialogYesNo);

    B7:
        UnresolvedCall();
    }

    private void ShowComponent()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void ShowMultiLiveLoading()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public IMatchingScreen get_CurrentScreen()
    {
        return Result();
    }

    public void set_CurrentScreen(IMatchingScreen value)
    {
        TailCall(Unresolved);
    }

}
