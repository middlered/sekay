// Sekai.ScreenLayerMultiLiveMatchingRoom
namespace Sekai;

class ScreenLayerMultiLiveMatchingRoom
{
    public ScreenLayerMultiLiveMatchingRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void AddCellPhoneForAbortedShuffle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.AddScreen);

    B10:
        UnresolvedCall();
    }

    private IEnumerator AnnounceDecidedMember()
    {
        // Generated implementations: 6, 656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void CloseDecideCurrentMemeberConfirmDialog()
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

    private void CloseDialog(string dialogName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.IsActiveDialog(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetActiveDialog(/* … */);
        if (x0 == 0) goto B13;
        TailJumpIndirect(x2);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void CloseDialogs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        System.Enum.ToString(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        return;
    }

    private MusicViewDataBase GetRandomReleasedMusic(IEnumerable<MusicDifficulty> musicDifficultyTypes)
    {
        // Generated implementations: 3, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B37;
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

    B37:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x1 != 0) goto B35;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B16;
        if (x19 == 0) goto B18;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B17;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private PlayerStatus GetSelfPlayerStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiLive.MatchingRoom.get_CurrentMyStatus);

    B5:
        UnresolvedCall();
    }

    private IEnumerator HandleMusicSelection()
    {
        // Generated implementations: 6, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnBackUIScreenOverride(bool isWaitExitAnimation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.BackUIScreen(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B15;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        TailCall(Unresolved);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B84;
        goto B94;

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
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B94;

    B84:
        ScreenManager.PlayArea(/* … */);
        _ = UnityEngine.Screen.sleepTimeout;
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        ScreenLayerMultiLiveMatchingRoom.ResetViewState(/* … */);
        ScreenLayerMultiLiveMatchingRoom.SetupMatchingController(/* … */);
        if (w8 == 0) goto B86;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B87;

    B86:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B87;

    B16:
        if (x0 == 0) goto B94;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B87;
        ScreenLayerMultiLiveMatchingRoom.SetupStampScreen(/* … */);
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B94;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B58;
        UnresolvedCall();
        if (x22 == 0) goto B59;
        if (x0 == 0) goto B55;
        if (x22 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B30:
        if (w8 == 0) goto B60;
        UnresolvedCall();
        if (x20 == 0) goto B55;
        ScreenLayerHeader.SetScreenSubName(/* … */);
        if (x8 == 0) goto B94;

    B33:
        if (x0 == 0) goto B94;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B94;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B94;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        ScreenLayerMultiLiveMatchingRoom.StartUpdateDecideCurrentMemberButtonCoroutine(/* … */);
        goto B93;

    B87:
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B39:
        if (w8 == 0) goto B49;

    B88:
        if ((w8 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();

    B90:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B51;
        goto B92;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B88;

    B49:
        UnresolvedCall();
        goto B88;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B92;

    B51:
        if (x0 == 0) goto B94;
        CallIndirect(x9);

    B92:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode(/* … */);

    B93:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B55:
        UnresolvedCall();
        goto B76;

    B56:
        UnresolvedCall();
        goto B76;

    B57:
        UnresolvedCall();
        goto B76;

    B58:
        UnresolvedCall();
        goto B76;

    B59:
        UnresolvedCall();
        goto B76;

    B60:
        UnresolvedCall();
        goto B76;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        goto B76;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        CP.LogUtility.LogException(/* … */);
        if (x8 != 0) goto B33;

    B94:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickCancelDecideCurrentMemeberConfirmDialog()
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

    public void OnClickDecideCurrentMember()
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

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B16;
        // cmp w24, #5
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.ScreenLayerMultiLiveMatchingRoom.OnClickOKDecideCurrentMemeberConfirmDialog);

    B7:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B16;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B13:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (x19 == 0) goto B16;
        Common2ButtonDialog.SetWordingText(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickFriendInvite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.Object.set_name(/* … */);
        UnresolvedCall();
        CallConstructor<UserInvitationOptionMultiLive>(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);
        if (x21 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        InvitationUtility.SerializeInviteOptionData<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.FriendInviteDialog.Setup);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnClickLiveSetting()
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

    B2:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w8 == 0) goto B16;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MultiLive.MultiLiveRoomBase.GetCustomRoomSettingData(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        Dialog.CustomRoomRuleSettingDialog.Setup(/* … */);
        return;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        TailCall(Sekai.Scripts.UI.Dialog.PrivateRoomTotalPowerSettingDialog.Setup);

    B25:
        UnresolvedCall();
    }

    private void OnClickLiveSettingCheck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B16;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MultiLive.MultiLiveRoomBase.GetCustomRoomSettingData(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if (x20 == 0) goto B17;
        CustomRoomRuleSettingCheckDialog.Setup(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnClickOKDecideCurrentMemeberConfirmDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.LT) goto B13;
        ScreenLayerMultiLiveMatchingRoom.OnFixedParty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w9 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B17:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
        if (w9 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void OnClickPublishRoom()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        Multiplay.MultiLiveUtility.DeterminePublishLobbyForNormal(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Object.set_name);

    B10:
        UnresolvedCall();
    }

    private void OnDisconnect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        if (x1 == 0) goto B5;

    B4:
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w9 == 0) goto B27;

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;
        goto B20;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (x1 != 0) goto B4;
        goto B5;

    B26:
        UnresolvedCall();
        if (w9 != 0) goto B25;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B28:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        System.Enum.ToString(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void OnDissolutionParty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B4:
        if (x1 == 0) goto B22;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B22:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B14;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B21:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowDissolutionPartyDialog(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x0 == 0) goto B20;
        TailJumpIndirect(x2);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void OnErrorDisconnected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B4:
        if (x1 == 0) goto B30;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B30:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B25:
        if (w9 == 0) goto B28;

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B21;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B13:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B27:
        UnresolvedCall();
        if (w9 != 0) goto B26;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B29:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        System.Enum.ToString(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        return;

    B24:
        UnresolvedCall();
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
        goto B29;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x27
        if (ArmCondition.EQ) goto B30;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        ScreenLayerHeader.set_EnableButton(/* … */);

    B30:
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B14:
        if (w8 == 0) goto B20;

    B15:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B21;
        goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B18:
        if (x0 == 0) goto B29;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (w8 != 0) goto B15;

    B20:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;

    B21:
        ScreenManager.GetNextUIScreenType(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B28;
        // cmp w19, #0x2a
        if (ArmCondition.EQ) goto B28;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x1 == 0) goto B9;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B9:
        if (x1 == 0) goto B11;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x27
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x2a
        if (ArmCondition.EQ) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B24;
        OutGameController.PlayBgm(/* … */);

    B23:
        TailCall(UnityEngine.Screen.set_sleepTimeout);

    B24:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B6:
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B13;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x0 == 0) goto B14;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToMatching(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MultiLive.MultiLiveRoomBase.CurrentRoomStep;
        // cmp w0, #2
        if (ArmCondition.NE) goto B13;
        TailCall(Sekai.ScreenLayerMultiLiveMatchingRoom.OnReceiveFixedPartyCommand);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnFixedParty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MultiLive.MatchingRoom.FixedParty(/* … */);
        if (x1 == 0) goto B17;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B59;
        ScreenLayerMultiLiveMatchingRoom.SetupView(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B57;
        goto B55;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMultiLiveMatchingRoom.SetupView(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B55;

    B57:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B55;
        ScreenLayerHeader.set_EnableButton(/* … */);
        if (x0 == 0) goto B55;
        ScreenLayerHeader.set_EnableLiveBoostButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomMatchingController.MyPlayerStatusHandler;
        if (x0 == 0) goto B55;
        MultiLive.MyPlayerStatusHandler.SetPlayerStatusToMatching(/* … */);
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MultiLive.MatchingRoom.MoveToMatchingRoomStep(/* … */);

    B16:
        if (x8 == 0) goto B55;
        if (x9 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (x20 == 0) goto B55;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        goto B27;

    B26:

    B27:
        if (x20 == 0) goto B55;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B43;

    B34:
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B41;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (x0 != 0) goto B44;
        goto B55;

    B41:
        if (x0 != 0) goto B44;
        goto B55;

    B43:
        if (x0 == 0) goto B55;

    B44:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if ((w0 & (1UL << 0)) == 0) goto B50;
        goto B53;

    B50:
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;

    B53:
        if (x20 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MusicCollaborationUtility.DownloadCollaborationToggleAssetBundleAsync);

    B55:
        UnresolvedCall();
    }

    private void OnMatchingRoomStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveMatchingRoom.UpdateDecideCurrentMemberButton);

    B5:
        UnresolvedCall();
    }

    private void OnReceiveFixedPartyCommand()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B8;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B16;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B28;
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (w8 == 0) goto B42;

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        System.Enum.ToString(/* … */);
        ScreenLayerMultiLiveMatchingRoom.CloseDialog(/* … */);
        return;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B31:
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B28:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.PlayScreenInTween(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    private void OnSwitchMasterClient(Player _)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        MultiLive.MatchingRoom.MoveToMatchingRoomStep(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        ScreenLayerMultiLiveMatchingRoom.UpdateDecideCurrentMemberButton(/* … */);
        ScreenLayerMultiLiveMatchingRoom.StartUpdateDecideCurrentMemberButtonCoroutine(/* … */);
        ScreenLayerMultiLiveMatchingRoom.UpdatePublishRoomButton(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        goto B13;

    B12:

    B13:
        if (x20 == 0) goto B45;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B29;

    B20:
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (x0 != 0) goto B30;
        goto B45;

    B27:
        if (x0 != 0) goto B30;
        goto B45;

    B29:
        if (x0 == 0) goto B45;

    B30:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B38;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        goto B39;

    B38:

    B39:
        if (x20 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        if (x0 == 0) goto B45;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (x19 == 0) goto B45;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B45:
        UnresolvedCall();
    }

    private void OnUpdateParty(List<PlayerInfo> partyMembers)
    {
        ScreenLayerMultiLiveMatchingRoom.SetPartyInfo(/* … */);
        ScreenLayerMultiLiveMatchingRoom.UpdateStampPoint(/* … */);
        ScreenLayerMultiLiveMatchingRoom.UpdatePublishRoomButton(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveMatchingRoom.UpdateFriendInviteButtonView);
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 1872 bytes, 115 blocks, 45 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.ReturnAll x1
        // Async call: Sekai.MultiLiveMatchingRoomPlayerCell.DetachMoviePlayer x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.MonoBehaviour.StopCoroutine x1
        // Generated implementations: 2, 1884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PublishRoom(int lobbyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MultiLive.MatchingRoom.PublishRoom(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void ResetViewState()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        ImageCoverMoviePlayerContainer.Setup(/* … */);
        if (x8 == 0) goto B5;

    B10:
        // cmp w20, w9
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayer(/* … */);
        if (x8 == 0) goto B5;
        // cmp w20, w9
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x8 != 0) goto B10;

    B5:
        UnresolvedCall();

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetPartyInfo(List<PlayerInfo> partyMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        if (x8 == 0) goto B17;
        // cmp w21, w9
        if (ArmCondition.HS) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B17;
        MultiLiveMatchingRoomPlayerCell.Setup(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;
        if (x8 != 0) goto B12;
        goto B17;

    B11:
        if (x8 == 0) goto B17;

    B12:

    B13:
        // cmp w21, w9
        if (ArmCondition.GE) goto B21;
        // cmp w21, w9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B17;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x8 != 0) goto B13;

    B17:
        UnresolvedCall();

    B21:
        ScreenLayerMultiLiveMatchingRoom.UpdateMoviePlayers(/* … */);
        ScreenLayerMultiLiveMatchingRoom.UpdateDecideCurrentMemberButton(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void SettingCustomRoomRule(CustomRoomSettingData customRoomSettingData, Nullable<int> upper, Nullable<int> lower)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x25 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        LiveSettingData.SaveToStorage(/* … */);

    B10:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MultiLive.MultiLiveRoomBase.SendCustomRoomRule(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void SettingRoomTotalPower(Nullable<int> upper, Nullable<int> lower)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        LiveSettingData.SaveToStorage(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.SetTotalPowerLimit);

    B6:
        UnresolvedCall();
    }

    private void SetupCustomRoom()
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B13;
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        goto B16;

    B11:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MultiLive.MultiLiveRoomBase.GetShowsRoomId(/* … */);

    B16:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerMultiLiveMatchingRoom.ToggleRoomIdVisibility(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B19;
        TailCall(Sekai.UI.UIPartsCommonButton.RemoveAllAndAddListener);

    B19:
        UnresolvedCall();
    }

    private void SetupMatchingController()
    {
        // Generated implementations: 1, 128 bytes total.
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
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    private void SetupPrivateRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if ((w0 & (1UL << 0)) == 0) goto B24;
        ScreenLayerMultiLiveMatchingRoom.UpdatePublishRoomButton(/* … */);
        return;

    B24:
        if (x0 == 0) goto B21;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private UniTaskVoid SetupShuffleAndFixMusicAsync()
    {
        // Async MoveNext: 1336 bytes, 86 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.get_DefaultMusicType x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_MusicDifficultyTypes x1
        // Async call: Sekai.MultiLive.MultiLiveRoomMatchingController.get_MyPlayerStatusHandler x1
        // Async call: Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatusToFixedMusic x1
        // Async call: Sekai.MusicViewDataBase.get_MusicId x1
        // Async call: Sekai.MusicViewDataCache.UpdateTypes x1
        // Async call: Sekai.MusicViewDataCache.WaitForCacheComplete x1
        // Async call: Sekai.ScreenLayerMultiLiveMatchingRoom.GetRandomReleasedMusic x1
        // Async call: Sekai.ScreenLayerMultiLiveMatchingRoom.SetupShuffleScreenAsync x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask<bool> SetupShuffleScreenAsync()
    {
        // Async MoveNext: 2540 bytes, 166 blocks, 61 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.get_InRoom x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.GetLiveType x1
        // Async call: Sekai.ScreenLayerMultiLiveCellPhone.InitializeJacketLiveType x1
        // Async call: Sekai.ScreenLayerMultiLiveMatchingRoom.AddCellPhoneForAbortedShuffle x2
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 2760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupStampScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerStamp.SetStampSize(/* … */);
        if (x8 == 0) goto B11;
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (x20 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        // cmp w0, #0
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsCommonButton.SetText(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        ScreenLayerMultiLiveMatchingRoom.SetPartyInfo(/* … */);
        ScreenLayerMultiLiveMatchingRoom.UpdateStampPoint(/* … */);
        ScreenLayerMultiLiveMatchingRoom.UpdateFriendInviteButtonView(/* … */);
        ScreenLayerMultiLiveMatchingRoom.SetupPrivateRoom(/* … */);
        TailCall(Sekai.ScreenLayerMultiLiveMatchingRoom.SetupCustomRoom);

    B16:
        UnresolvedCall();
    }

    private bool ShouldNavigateToMusicSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        MusicSelectionTypeExtensions.IsEach(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:

    B9:
        return Result();

    B10:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = MultiLive.MultiLiveRoomBase.MusicSelectionType;
        MusicSelectionTypeExtensions.IsHost(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.get_IsMasterClient);

    B16:
        UnresolvedCall();
    }

    private void StartUpdateDecideCurrentMemberButtonCoroutine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if (w0 == 0) goto B10;
        if (x1 == 0) goto B7;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<ScreenLayerMultiLiveMatchingRoom.<UpdateDecideCurrentMemberButtonCoroutine>d__53>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void StopUpdateDecideCurrentMemberButtonCoroutine()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    private void ToggleRoomIdVisibility(bool showsRoomId)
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
        if ((w20 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w24, #0
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UI.UIPartsCommonButton.SetText(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateDecideCurrentMemberButton(List<PlayerInfo> partyMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = MultiLive.MultiLiveRoomBase.CurrentRoomStep;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MultiLive.MatchingRoom.CheckAllPlayerMatchingState(/* … */);
        // cmp w20, #1
        // cmp w21, #4
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w9 == 0) goto B32;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B30:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        TailCall(Unresolved);

    B20:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.GameObject.SetActive);

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private IEnumerator UpdateDecideCurrentMemberButtonCoroutine()
    {
        // Generated implementations: 6, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenLayerMultiLiveMatchingRoom.<UpdateDecideCurrentMemberButtonCoroutine>d__53>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void UpdateFriendInviteButtonView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B6:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;

    B9:
        if (x20 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MultiLive.MatchingRoom.IsRoomFull;
        if (x19 == 0) goto B18;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void UpdateMoviePlayers(List<PlayerInfo> partyMembers)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B29;
        // cmp w8, #1
        if (x21 == 0) goto B9;
        if (ArmCondition.LT) goto B13;
        goto B7;

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B9:
        if (ArmCondition.LT) goto B13;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        // cmp w22, w8
        if (ArmCondition.LT) goto B11;

    B13:
        if (x8 == 0) goto B29;
        goto B17;

    B15:
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayer(/* … */);

    B16:
        if (x8 == 0) goto B29;

    B17:
        // cmp w22, w9
        if (ArmCondition.GE) goto B30;
        if (x8 == 0) goto B29;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        // cmp w22, w8
        if (ArmCondition.GE) goto B25;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Inequality(/* … */);
        if (w8 != 0) goto B26;
        goto B16;

    B23:
        if (x21 == 0) goto B29;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B21;

    B25:
        if (w8 == 0) goto B16;

    B26:
        if (x8 == 0) goto B29;
        // cmp w22, w9
        if (ArmCondition.HS) goto B68;
        if (x0 != 0) goto B15;

    B29:
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B29;
        ImageCoverMoviePlayerContainer.ReturnInactive(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        goto B35;

    B33:
        _ = MultiLiveMatchingRoomPlayerCell.MoviePlayerData;
        MultiLiveMatchingRoomPlayerCell.PlayMemorialMovie(/* … */);

    B34:
        // cmp x9, x8
        if (ArmCondition.GE) goto B63;

    B35:
        if (x8 == 0) goto B29;
        // cmp x21, x8
        if (ArmCondition.GE) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (x8 == 0) goto B29;
        // cmp x21, x9
        if (ArmCondition.HS) goto B68;
        if (x0 == 0) goto B29;
        _ = MultiLiveMatchingRoomPlayerCell.ShouldPlayMemorialAnimation;
        if ((w0 & (1UL << 0)) == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        // cmp x21, x9
        if (ArmCondition.HS) goto B68;
        if (x0 == 0) goto B29;
        _ = MultiLiveMatchingRoomPlayerCell.CardImage;
        if (x22 == 0) goto B29;
        ImageCoverMoviePlayerContainer.RentCoverPlayer(/* … */);
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B29;
        // cmp x21, x9
        if (ArmCondition.HS) goto B68;
        if (x21 != 0) goto B33;
        goto B29;

    B51:
        if (x8 == 0) goto B29;
        // cmp x21, x9
        if (ArmCondition.HS) goto B68;
        if (x0 == 0) goto B29;
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayerAndRestoreCover(/* … */);
        goto B34;

    B55:
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B57:
        if (w8 == 0) goto B66;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        CP.LogUtility.LogError(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B58;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B68:
        UnresolvedCall();

    B69:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void UpdatePublishRoomButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsMasterClient;
        // cmp w8, #1
        // ccmp w0, #0, #4, eq
        if (ArmCondition.NE) goto B16;
        goto B17;

    B16:
        // cmp w8, #0

    B17:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        UnresolvedCall();
    }

    private void UpdateStampPoint(List<PlayerInfo> partyMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B18;
        // cmp w24, w9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B19;
        ScreenLayerStamp.RegisterRect(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
