// Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobby
namespace Sekai.SuperVirtualLive;

class ScreenLayerSuperVirtualLiveLobby
{
    public ScreenLayerSuperVirtualLiveLobby()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B9:
        UnresolvedCall();
    }

    private void OnClickAction()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B8:
        UnresolvedCall();
    }

    private void OnClickAfterEvent()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnClickLive()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnClickStamp()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B8:
        UnresolvedCall();
    }

    private void OnClickTalk()
    {
        if (x8 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.InputField.ActivateInputField);

    B3:
        UnresolvedCall();
    }

    private void OnCloseSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.VirtualLiveStampSelector.Finish);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    public void OnFinishTransitionEvent()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B141:
        return;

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B141;

    B6:
        if (x8 == 0) goto B89;
        if (x8 == 0) goto B90;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x20 == 0) goto B91;
        // cmp w8, #4
        if (ArmCondition.NE) goto B143;
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        goto B144;

    B143:
        UnityEngine.Resources.Load<object>(/* … */);

    B144:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B92;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B97;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);

    B25:
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B94;
        if ((w9 & (1UL << 0)) == 0) goto B149;
        if (x20 == 0) goto B98;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B150;

    B149:
        if (x20 == 0) goto B99;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B158;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B159;

    B40:

    B150:
        CallIndirect(x8);
        if (x20 == 0) goto B62;
        if (x8 == 0) goto B100;
        if (x8 == 0) goto B102;
        if (x9 == 0) goto B157;

    B155:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B155;

    B157:
        UnresolvedCall();
        goto B50;

    B158:

    B159:
        CallIndirect(x8);
        if (x20 == 0) goto B62;
        if (x8 == 0) goto B101;
        if (x8 == 0) goto B103;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B61;

    B49:

    B50:
        CallIndirect(x8);
        goto B62;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B95;
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);

    B70:
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobby.SetupAvatarMotionSelector(/* … */);
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobby.SetupStampSelector(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B88;
        Multiplay.VirtualLiveLobbyChatWindow.Initialize(/* … */);
        if (x0 == 0) goto B88;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x0 == 0) goto B88;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B88;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B162;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B141;
        goto B135;

    B162:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B141;

    B135:
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B88;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B88;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B88;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToNormalHeader(/* … */);
        return;

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        goto B133;

    B90:
        UnresolvedCall();
        goto B133;

    B91:
        UnresolvedCall();
        goto B133;

    B92:
        UnresolvedCall();
        goto B133;

    B93:
        UnresolvedCall();
        goto B133;

    B94:
        UnresolvedCall();
        goto B133;

    B95:
        UnresolvedCall();
        goto B133;

    B96:
        UnresolvedCall();
        goto B133;

    B97:
        UnresolvedCall();
        goto B133;

    B98:
        UnresolvedCall();
        goto B133;

    B99:
        UnresolvedCall();
        goto B133;

    B100:
        UnresolvedCall();
        goto B133;

    B101:
        UnresolvedCall();
        goto B133;

    B102:
        UnresolvedCall();
        goto B133;

    B103:
        UnresolvedCall();
        goto B133;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;

    B127:
        // cmp w1, #1
        if (ArmCondition.NE) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B131;
        UnresolvedCall();

    B131:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        goto B70;

    B132:
        UnresolvedCall();
        UnresolvedCall();

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnJoyStickPointerUp(PointerEventData data)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnScreenStart()
    {
        // Generated implementations: 1, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnShowedAllRewardDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void OnSubmitTalk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.String.Trim(/* … */);
        if (x0 == 0) goto B13;
        System.String.Replace(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B9;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        goto B11;

    B9:
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.UI.InputField.set_text);

    B13:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    public void Setup(PlayerManager playerManager, LobbyMultiplayControllerBase multiplayController)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    private void SetupAvatarMotionSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

    private void SetupStampSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

    private void ShowCurrentLiveRewardDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x1 == 0) goto B5;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobby.ShowVirtualLiveRewardsDialog);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void ShowPrivateMemberCountRewardsDialog(VirtualLiveRewardData reward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void ShowVirtualLiveRewardsDialog(VirtualLiveRewardData reward)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x1 == 0) goto B8;
        if (x9 == 0) goto B8;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;

    B8:
        if (x1 == 0) goto B22;
        if (x8 == 0) goto B22;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B22:
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B16:
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobby.ShowPrivateMemberCountRewardsDialog);

    B17:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = Joystick.Direction;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B9;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B18;
        _ = Joystick.Direction;
        CallIndirect(x8);

    B9:
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (x19 == 0) goto B18;
        SuperVirtualLive.MultiplayControllerBase.ShowOfflineDialog(/* … */);

    B25:
        return;

    B18:
        UnresolvedCall();
    }

    private bool ValidateMessage(string message)
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public VirtualLiveLobbyChatWindow get_ChatWindow()
    {
        return Result();
    }

    public FixedFloatingJoystick get_JoyStick()
    {
        return Result();
    }

    public Action<Vector2> get_OnDragEvent()
    {
        return Result();
    }

    public Action<int> get_OnEmoteAction()
    {
        return Result();
    }

    public Action get_OnGotoAfterEvent()
    {
        return Result();
    }

    public Action get_OnGotoLive()
    {
        return Result();
    }

    public Action<string> get_OnSpeak()
    {
        return Result();
    }

    public Action<int> get_OnStampAction()
    {
        return Result();
    }

    public Action get_OnVirtualPadUp()
    {
        return Result();
    }

    public void set_OnDragEvent(Action<Vector2> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnEmoteAction(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnGotoAfterEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnGotoLive(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSpeak(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStampAction(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnVirtualPadUp(Action value)
    {
        TailCall(Unresolved);
    }

}
