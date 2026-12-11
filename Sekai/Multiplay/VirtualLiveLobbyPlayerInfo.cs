// Sekai.Multiplay.VirtualLiveLobbyPlayerInfo
namespace Sekai.Multiplay;

class VirtualLiveLobbyPlayerInfo
{
    public VirtualLiveLobbyPlayerInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x0 == 0) goto B6;

    B4:
        _ = UnityEngine.RectTransform.anchoredPosition;
        return;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B4;

    B6:
        UnresolvedCall();
    }

    public void Close()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void OnClickMute()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B6:
        // cmp w19, #0
        AtlasImage.set_SpriteName(/* … */);
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B15;

    B12:

    B15:
        TailJumpIndirect(x4);

    B14:
        UnresolvedCall();
    }

    public void OnClickPlayerDetail()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        System.Int64.Parse(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B18:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnCompleteOpen()
    {
        return;
    }

    private void OnFriendRequested(FriendUtility.ApprovalStatusType statusType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.SendToActionPeer);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Open(PlayerView player, PlayerInfoData infoData, Camera lobbyCamera, Camera uiCamera, IPlayerManager playerManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LO) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        Multiplay.VirtualLiveLobbyPlayerInfo.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B17;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        Multiplay.VirtualLiveLobbyPlayerInfo.UpdatePosition(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B36;

    B15:
        UnresolvedCall();
        goto B36;

    B16:
        UnresolvedCall();
        goto B36;

    B17:
        UnresolvedCall();
        goto B36;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TailCall(CP.LogUtility.LogException);

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetMute(bool isMute)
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

    public void Setup(PlayerView player, PlayerInfoData data)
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

    B2:
        if (x23 == 0) goto B10;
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

    B10:
        if (x23 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        UnresolvedCall();

    B18:
        if (x23 == 0) goto B26;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x0 == 0) goto B93;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B33:
        if (x20 == 0) goto B163;
        if (x8 == 0) goto B80;
        CP.TextUtility.StringToLong(/* … */);
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B150;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        WordingManager.Get(/* … */);
        goto B41;

    B150:
        if (x25 == 0) goto B94;
        if ((w8 & (1UL << 0)) != 0) goto B153;
        UnresolvedCall();
        UnresolvedCall();

    B153:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B157;
        if (w8 != 0) goto B156;
        UnresolvedCall();

    B156:
        WordingManager.Get(/* … */);
        goto B41;

    B157:

    B41:
        if (x24 == 0) goto B162;
        CallIndirect(x9);
        if (x21 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B47;
        // cmp w11, w9
        if (ArmCondition.HS) goto B48;
        // cmp w11, w9
        if (ArmCondition.LO) goto B49;

    B46:
        // cmp x9, x8
        goto B158;

    B47:
        goto B158;

    B48:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B46;

    B49:

    B158:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x24 == 0) goto B82;
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B83;
        UnresolvedCall();
        if (x0 == 0) goto B162;
        // cmp w10, #0
        UnresolvedCall();
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B85;
        CallIndirect(x9);
        if (x8 == 0) goto B86;
        CardMemorialUtility.CanShowSyncedMemorialEffect(/* … */);
        if (x25 == 0) goto B87;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x0 == 0) goto B88;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (x0 == 0) goto B95;
        UIPartsThumbnail.SetSize(/* … */);

    B63:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B89;
        CallIndirect(x9);
        if ((w23 & (1UL << 0)) == 0) goto B66;
        Multiplay.VirtualLiveLobbyPlayerInfo.SetupDefaultHonor(/* … */);
        goto B67;

    B66:
        Multiplay.VirtualLiveLobbyPlayerInfo.SetupHonor(/* … */);

    B67:
        if (x8 == 0) goto B90;
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();

    B77:
        if (x0 == 0) goto B92;
        // cmp w20, #0
        AtlasImage.set_SpriteName(/* … */);

    B79:
        return;

    B162:
        UnresolvedCall();
        goto B138;

    B163:
        UnresolvedCall();
        goto B138;

    B80:
        UnresolvedCall();
        goto B138;

    B81:
        UnresolvedCall();
        goto B138;

    B82:
        UnresolvedCall();
        goto B138;

    B83:
        UnresolvedCall();
        goto B138;

    B84:
        UnresolvedCall();
        goto B138;

    B85:
        UnresolvedCall();
        goto B138;

    B86:
        UnresolvedCall();
        goto B138;

    B87:
        UnresolvedCall();
        goto B138;

    B88:
        UnresolvedCall();
        goto B138;

    B89:
        UnresolvedCall();
        goto B138;

    B90:
        UnresolvedCall();
        goto B138;

    B91:
        UnresolvedCall();
        goto B138;

    B92:
        UnresolvedCall();
        goto B138;

    B93:
        UnresolvedCall();
        goto B138;

    B94:
        UnresolvedCall();
        goto B138;

    B95:
        UnresolvedCall();
        goto B138;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;

    B132:
        // cmp w1, #1
        if (ArmCondition.NE) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B136;
        UnresolvedCall();

    B136:
        CP.LogUtility.LogException(/* … */);
        goto B79;

    B137:
        UnresolvedCall();
        UnresolvedCall();

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupDefaultHonor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        HonorUtility.InstantiateEmpty(/* … */);
        TailCall(Unresolved);
    }

    private void SetupHonor(PlayerInfoData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        if (x22 == 0) goto B39;
        if (w8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B39;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;

    B13:
        if (w9 == 0) goto B40;
        if (x22 == 0) goto B39;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B40;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B26;
        goto B39;

    B23:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;

    B26:
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B40;
        if (x22 == 0) goto B39;
        if (w8 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B39;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B40;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        HonorUtility.Instantiate(/* … */);
        goto B38;

    B35:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        HonorUtility.InstantiateEmpty(/* … */);

    B38:
        TailCall(Unresolved);

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.HI) goto B2;
        TailCall(Sekai.Multiplay.VirtualLiveLobbyPlayerInfo.UpdatePosition);

    B2:
        return;
    }

    private void UpdatePosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B3:
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B11:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B20:
        UnresolvedCall();
    }

    public Action<long> get_OnUpdateBlockList()
    {
        return Result();
    }

    public void set_OnUpdateBlockList(Action<long> value)
    {
        TailCall(Unresolved);
    }

}
