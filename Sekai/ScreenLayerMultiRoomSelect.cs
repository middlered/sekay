// Sekai.ScreenLayerMultiRoomSelect
namespace Sekai;

class ScreenLayerMultiRoomSelect
{
    public ScreenLayerMultiRoomSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void ChangeContent(ScreenLayerMultiRoomSelectBase.ContentType type, bool isAnim = true)
    {
        // Generated implementations: 4, 572 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (w1 == 0) goto B14;

    B7:
        // cmp w1, #2
        if (ArmCondition.NE) goto B12;
        ScreenLayerMultiRoomSelectBase.SetContentPanelActive(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 != 0) goto B26;
        goto B29;

    B12:
        if ((w21 & (1UL << 0)) == 0) goto B22;
        // cmp w1, #0
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerMultiRoomSelect.PlayStateAnimation);

    B14:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (w1 != 0) goto B7;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B28;
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.SetContentPanelActive);

    B22:
        ScreenLayerMultiRoomSelectBase.SetContentPanelActive(/* … */);
        if (w8 == 0) goto B27;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B29;

    B26:
        TailCall(Unresolved);

    B27:
        return;

    B28:
        goto B7;

    B29:
        UnresolvedCall();
    }

    private void CreatePrivateRoom(MasterMultiLiveLobby lobby, LiveRuleType liveRuleType = (LiveRuleType)0)
    {
        // Generated implementations: 4, 1280 bytes total.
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

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(Sekai.EventUtility.ShowStartCheerfulCarnivalAnnounceDialog);

    B12:
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B15:
        if (w8 == 0) goto B24;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.CreatePrivateRoom);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;
    }

    private void EnterPrivateRoom()
    {
        // Generated implementations: 4, 1280 bytes total.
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

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(Sekai.EventUtility.ShowStartCheerfulCarnivalAnnounceDialog);

    B12:
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B15:
        if (w8 == 0) goto B25;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x23 == 0) goto B27;
        TailCall(Sekai.RoomIdJoinContent.Setup);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B27:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerMultiRoomSelectBase.OnBoot(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MultiLive.MultiRoomMatchingOrganizer.ClearCallbacks);

    B2:
        UnresolvedCall();
    }

    private void OnClickCell(MasterMultiLiveLobby master)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x19 == 0) goto B17;
        if (w8 != 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B10;
        if (w8 == 0) goto B13;
        if (x19 == 0) goto B14;

    B9:
        TailCall(Sekai.EventUtility.ShowStartCheerfulCarnivalAnnounceDialog);

    B10:
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        TailCall(Sekai.ScreenLayerMultiRoomSelect.StartMatching);

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B9;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.EventUtility.ShowStartCheerfulCarnivalAnnounceDialog);

    B17:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B15;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B8:
        ScreenManager.GetNextUIScreenType(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x26
        if (ArmCondition.NE) goto B13;
        return;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.MultiLive.MultiRoomMatchingOrganizer.ClearCallbacks);

    B15:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(RoomSelectContent.Setup);

    B4:
        UnresolvedCall();
    }

    protected override void OnJoinRoom()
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B22;
        CallIndirect(x9);

    B10:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B17;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B18;

    B14:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        CheerfulCarnival.MultiplayControllerBase<object>.CancelCore(/* … */);
        return;

    B17:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B14;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    protected override void OnMatchingFailed(ErrorReason errorReason)
    {
        // Generated implementations: 1, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B4:
        if (w8 == 0) goto B20;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.WriteLog(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x0 == 0) goto B21;
        CallIndirect(x9);

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B20:
        UnresolvedCall();
        goto B5;

    B21:
        UnresolvedCall();
    }

    protected override void PlayExitAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #4
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerMultiRoomSelect.PlayStateAnimation);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.ScreenLayer.ExitAnimationDone);
    }

    protected override void PlayStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B27;

    B4:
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
        if (x0 == 0) goto B27;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x27
        if (ArmCondition.LE) goto B12;
        // cmp w0, #0x2a
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #0x2f
        if (ArmCondition.NE) goto B15;

    B9:
        if (x0 == 0) goto B27;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Animator.Update(/* … */);
        TailCall(Sekai.ScreenLayer.StartAnimationDone);

    B12:
        // cmp w0, #4
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerMultiRoomSelect.PlayStateAnimation);

    B14:
        // cmp w8, #0x26
        if (ArmCondition.EQ) goto B9;

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        ScreenLayer.StartAnimationDone(/* … */);
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();
    }

    private void PlayStateAnimation(string stateName, Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Animator.HasState(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B22;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Animator.Update(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B22;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);

    B9:
        return;

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    private void StartMatching(MasterMultiLiveLobby master)
    {
        // Generated implementations: 2, 440 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B6:
        if (w8 == 0) goto B20;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        CP.LogUtility.WriteLog(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerMultiRoomSelectBase.ShowMatchingDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B28;
        TailCall(Sekai.MultiLive.MultiRoomMatchingOrganizer.StartMatching);

    B12:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B14:
        if (w8 == 0) goto B25;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B16:
        if (w8 == 0) goto B27;

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        goto B9;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B27:
        UnresolvedCall();
        goto B17;

    B28:
        UnresolvedCall();
    }

    protected override RoomIdJoinContent.Type get_IdJoinContentType()
    {
        return Result();
    }

    protected override MultiliveLobbyType get_LobbyType()
    {
        return Result();
    }

    protected override IPrivateMatchOrganizer get_PrivateMatchOrganizerCreator()
    {
        return Result();
    }

}
