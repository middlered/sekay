// Sekai.CheerfulCarnival.MatchingScreenPartyMatching
namespace Sekai.CheerfulCarnival;

class MatchingScreenPartyMatching
{
    public MatchingScreenPartyMatching()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerator AnnounceDecidedMember()
    {
        // Generated implementations: 6, 860 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenPartyMatching.<AnnounceDecidedMember>d__32>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void CloseDialog()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void Destroy()
    {
        return;
    }

    public void ErrorExit()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    protected override void ExitProcess()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailCall(Unresolved);
    }

    public void In()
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

    B2:
        CheerfulCarnival.MatchingScreenPartyMatching.UpdateFriendInviteButtonView(/* … */);
        CheerfulCarnival.MatchingScreenPartyMatching.SetupPrivateRoom(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B28;

    B19:
        // cmp x21, x9
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B28;
        MultiLiveMatchingRoomPlayerCell.PlayScreenInTween(/* … */);
        if (x8 != 0) goto B19;

    B28:
        UnresolvedCall();

    B23:
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenPartyMatching.<StatusCheck>d__15>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.ContentSizeTo);
    }

    public override void InitComponent(MatchingController controller, MatchingRoomPartyView partyView, RectTransform animationRoot, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = CheerfulCarnival.CarnivalRoomBase.IsTeamOwner;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        goto B19;

    B18:

    B19:
        if (x22 == 0) goto B28;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (x22 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B28;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B28:
        UnresolvedCall();
    }

    private void OnClickFriendInvite()
    {
        // Generated implementations: 1, 12 bytes total.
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
        if (x0 == 0) goto B15;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserInvitationOptionMultiLive>(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        InvitationUtility.SerializeInviteOptionData<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.FriendInviteDialog.Setup);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnClickLiveSetting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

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
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.Scripts.UI.Dialog.PrivateRoomTotalPowerSettingDialog.Setup);

    B12:
        UnresolvedCall();
    }

    private void OnClickPublishRoom()
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenPartyMatching.<>c__DisplayClass21_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        Multiplay.MultiLiveUtility.DeterminePublishLobbyForCheerful(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OnFixedParty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.StopCoroutine(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B16;
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenPartyMatching.<AnnounceDecidedMember>d__32>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w9 == 0) goto B22;

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B11:
        return;

    B21:
        UnresolvedCall();
        if (w9 != 0) goto B20;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B14:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private void OnPlayerPartyMatchingStart(string userId)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.UpdatePlayerStatus);

    B5:
        UnresolvedCall();
    }

    private void OnTeamOwnerChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CheerfulCarnival.MatchingScreenPartyMatching.UpdatePublishRoomButton(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = CheerfulCarnival.CarnivalRoomBase.IsTeamOwner;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        goto B9;

    B8:

    B9:
        if (x20 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (x20 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    private void OnUpdateParty(List<PlayerInfo> partyMembers)
    {
        if (x0 == 0) goto B2;
        CheerfulCarnival.MatchingRoomPartyView.UpdateView(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingScreenPartyMatching.UpdateFriendInviteButtonView);

    B2:
        UnresolvedCall();
    }

    public void Out()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    private void PublishRoom(int lobbyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CheerfulCarnival.MatchingRoom.PublishRoom(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    public void Reset()
    {
        return;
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

    private void SetupPrivateRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = CheerfulCarnival.CarnivalRoomBase.IsTeamOwner;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if ((w0 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B16:
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        if (x20 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B23:
        // cmp w8, #0

    B24:
        if (x20 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private IEnumerator StatusCheck()
    {
        // Generated implementations: 6, 628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenPartyMatching.<StatusCheck>d__15>(/* … */);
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
        MultiLive.MultiLiveRoomBase.GetPartyMemberCount(/* … */);
        if (x19 == 0) goto B18;
        // cmp w0, #5
        TailCall(UnityEngine.Behaviour.set_enabled);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void UpdatePublishRoomButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = CheerfulCarnival.CarnivalRoomBase.IsTeamOwner;
        if (w0 == 0) goto B18;
        // cmp w8, #0
        goto B19;

    B18:

    B19:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
    }

}
