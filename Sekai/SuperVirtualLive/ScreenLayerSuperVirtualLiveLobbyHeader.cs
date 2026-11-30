// Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader
namespace Sekai.SuperVirtualLive;

class ScreenLayerSuperVirtualLiveLobbyHeader
{
    public ScreenLayerSuperVirtualLiveLobbyHeader()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ChangeToAvatarHeader()
    {
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void ChangeToCollectionGachaResaleShopHeader()
    {
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public void ChangeToNormalHeader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x59
        if (ArmCondition.NE) goto B16;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToShopHeader(/* … */);
        _ = SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.IsCheerfulCarnivalAnnounceButtonVisible;
        if (w0 != 0) goto B18;

    B15:
        return;

    B16:
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.IsShowPrivateRoomContent(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.IsCheerfulCarnivalAnnounceButtonVisible;
        if (w0 == 0) goto B15;

    B18:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        UnresolvedCall();
    }

    public void ChangeToShopHeader()
    {
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void ChangeUseVirtualCoinHeader()
    {
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    private void InitializeEventName()
    {
        if (x0 == 0) goto B15;
        _ = SuperVirtualLive.LobbyControllerBase.LobbyRoomBase;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        _ = SuperVirtualLive.LobbyControllerBase.LobbyRoomBase;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        TweenBase.Refresh(/* … */);
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private bool IsShowPrivateRoomContent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B21:
        if (w8 == 0) goto B15;

    B22:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B12:

    B23:
        return Result();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B26:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B23;
        _ = SuperVirtualLive.RoomBase.MyPlayerIsPurePrivateRoomMember;
        if (w0 == 0) goto B23;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0xca
        if (ArmCondition.NE) goto B32;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        return Result();

    B32:
        // cmp w0, #0x5f
        if (ArmCondition.LE) goto B35;
        // cmn w8, #2
        return Result();

    B16:
        if (x19 == 0) goto B18;
        TailCall(Sekai.ScreenLayerCollectionGachaSpinAnimation.IsShowPrivateRoomContent);

    B35:
        // cmp w0, #0x59
        // ccmp w0, w8, #4, ne
        return Result();

    B18:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeAnnounceToggle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        // cmp w21, #0
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B14;
        // cmp w21, #0
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w21, #0
        TailCall(Sekai.ScreenLayerCheerfulCarnivalAnnounce.UpdateVisible);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnChangeUILayer(MenuScreenType screenType)
    {
        // cmp w1, #0x6e
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B8;

    B4:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #0x53
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.VisiblePanel);

    B8:
        // cmp w20, #0x59
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.VisiblePanel);

    B9:
        UnresolvedCall();
    }

    private void OnChangeUserAvatar()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B14;
        _ = CP.Realtime.Room.MyPlayer;
        SuperVirtualLive.LobbyRoomBase.UpdateAvatar(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnClickAvatarSettings()
    {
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
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus(/* … */);

    B13:
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
    }

    public void OnClickBack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x59
        if (ArmCondition.NE) goto B8;
        goto B9;

    B8:
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.IsShowPrivateRoomContent(/* … */);

    B9:
        if (x20 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(CP.SystemUtility.SafeCallback);

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.SuperVirtualLive.LobbyControllerBase.ExitLive);

    B14:
        UnresolvedCall();
    }

    private void OnClickFriendInvite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B21;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B39;
        // cmp w9, #4
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        CallConstructor<UserInvitationOptionVirtualLive>(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        if (x8 == 0) goto B39;
        SuperVirtualLive.RoomBase.GetPrivateRoomNumber(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        InvitationUtility.SerializeInviteOptionData<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B39;
        TailCall(Sekai.FriendInviteDialog.Setup);

    B21:
        return;

    B22:
        UnresolvedCall();
        CallConstructor<UserInvitationOptionVirtualLive>(/* … */);
        if (w22 == 0) goto B30;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        if (x8 == 0) goto B39;
        SuperVirtualLive.RoomBase.GetPrivateRoomNumber(/* … */);
        if (x8 != 0) goto B36;
        goto B39;

    B30:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        if (x8 == 0) goto B39;
        SuperVirtualLive.RoomBase.GetPrivateRoomNumber(/* … */);
        if (x8 == 0) goto B39;

    B36:
        if (x8 == 0) goto B39;
        InvitationUtility.SerializeInviteOptionData<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B39;
        TailCall(Sekai.FriendInviteDialog.Setup);

    B39:
        UnresolvedCall();
    }

    public void OnClickJewel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.PushUIScreen(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void OnClickMenuButton()
    {
        TailCall(Sekai.DialogUtility.ShowMenu);
    }

    private void OnClickPrivateRoomOpen()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnClickSettings()
    {
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.OpenVirtualLiveSettingsDialog);
    }

    protected override void OnExitScene()
    {
        return;
    }

    private void OnExitSetting()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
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
        if (x0 == 0) goto B13;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.UserDataManager.remove_OnUpdateUserInformation);

    B13:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.OnUpdateUserData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UserDataManager.add_OnUpdateUserInformation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B15;
        ScreenShotCameraController.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnUpdateUserData(UserInformationModel information)
    {
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = ChargedCurrency.Total;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B8;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B8;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void OpenVirtualLiveSettingsDialog()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.SuperVirtualLiveSettingsDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void PublishRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        SuperVirtualLive.LobbyRoomBase.PublishRoom(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetActivePrivateRoomContent(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(LobbyControllerBase controller)
    {
        UnresolvedCall();
        if (x20 == 0) goto B3;
        UnresolvedCall();
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.InitializeEventName(/* … */);
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.SetupRoomNameMask(/* … */);
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.SetupPrivateRoomInfo(/* … */);
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.SetupCheerfulCarnival(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenShotCameraController.Setup);

    B3:
        UnresolvedCall();
    }

    private void SetupCheerfulCarnival()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ValidConnection;
        if (w0 == 0) goto B14;
        _ = SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.IsCheerfulCarnivalAnnounceButtonVisible;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B27;
        // cmp w21, #0
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B22;

    B14:
        return;

    B15:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B19:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        // cmp w8, #0
        ScreenLayerCheerfulCarnivalAnnounce.UpdateVisible(/* … */);

    B22:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B27;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B27:
        UnresolvedCall();
    }

    public void SetupPrivateRoomInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ValidConnection;
        if (w0 == 0) goto B27;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.IsShowPrivateRoomContent(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        SuperVirtualLive.RoomBase.GetPrivateRoomNumber(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        VirtualLiveUtility.PrivateNumberToString(/* … */);
        if (x20 == 0) goto B36;
        CallIndirect(x9);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B36;
        if (w8 == 0) goto B21;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = SuperVirtualLive.RoomBase.IsPrivateRoomPublished;
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w8, #3
        if (ArmCondition.NE) goto B30;

    B21:
        if (x0 == 0) goto B36;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B36;

    B23:
        if (x0 == 0) goto B36;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B36;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B27:
        return;

    B28:
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.GameObject.SetActive);

    B30:
        if (x0 == 0) goto B36;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B36;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 != 0) goto B23;

    B36:
        UnresolvedCall();
    }

    private void SetupRoomNameMask()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B23;
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B24;
        if (x0 == 0) goto B23;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        // cmp w8, #2
        if (ArmCondition.LS) goto B24;
        if (x0 == 0) goto B23;
        ScreenManager.WorldToScreenPoint(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B24;
        if (x0 == 0) goto B23;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        // cmp w8, #2
        if (ArmCondition.LS) goto B24;
        if (x0 == 0) goto B23;
        ScreenManager.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.ScrollMask.SetMaskHorizontal);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private UniTask StartSecondTextAnimation(float textWidth)
    {
        // Async MoveNext: 1256 bytes, 77 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.TweenBase.Refresh x1
        // Async call: Sekai.UI.CustomTextMesh.SetActive x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateAnnounceIcon(bool isHide)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        // cmp w19, #0
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B4:
        UnresolvedCall();
    }

    private void VisiblePanel(bool visible, bool isActiveJuwelShopButton)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public bool get_EnableAvaterSettings()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B2:
        UnresolvedCall();
    }

    public bool get_EnableScreenShot()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenShotCameraController.get_EnableScreenShot);

    B2:
        UnresolvedCall();
    }

    private bool get_IsCheerfulCarnivalAnnounceButtonVisible()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B18;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B13:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B12;
        // cmp w8, #3
        if (ArmCondition.NE) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B11;

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B21:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B11;
        _ = SuperVirtualLive.RoomBase.MyPlayerIsPurePrivateRoomMember;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool get_IsPrivateRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B17;
        TailCall(Sekai.SuperVirtualLive.RoomBase.get_MyPlayerIsPurePrivateRoomMember);

    B17:
        return Result();

    B14:
        UnresolvedCall();
    }

    public Camera get_ScreenShotCamera()
    {
        return Result();
    }

    public bool get_ValidConnection()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(CP.Realtime.MultiplayCore<object>.get_InRoom);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public void set_EnableAvaterSettings(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void set_EnablePaidJewelIcon(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_EnableScreenShot(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenShotCameraController.set_EnableScreenShot);

    B2:
        UnresolvedCall();
    }

    public void set_ScreenShotCamera(Camera value)
    {
        TailCall(Unresolved);
    }

}
