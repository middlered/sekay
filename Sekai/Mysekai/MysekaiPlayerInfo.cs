// Sekai.Mysekai.MysekaiPlayerInfo
namespace Sekai.Mysekai;

class MysekaiPlayerInfo
{
    public MysekaiPlayerInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRoomKickoutService>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
        return;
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

    private Vector3 LobbyToUIPosition(Vector3 worldPosition)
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
        ScreenManager.GetUICamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Camera.ScreenToWorldPoint);

    B11:
        UnresolvedCall();
    }

    public void OnClickMute()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B6:
        // cmp w20, #0
        AtlasImage.set_SpriteName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiMultiplayPlayerController.SetMuteUserId);

    B8:
        UnresolvedCall();
    }

    public void OnClickPlayerDetail()
    {
        // Generated implementations: 1, 56 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        System.Int64.Parse(/* … */);
        if (w8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B27:
        if (w8 == 0) goto B31;

    B8:
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B31:
        UnresolvedCall();
        goto B8;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B32:
        return;

    B19:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B12;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B17;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B17:
        UnresolvedCall();
        goto B18;

    B12:
        return;

    B13:

    B18:
        TailJumpIndirect(x5);

    B15:
        UnresolvedCall();
    }

    public void Open(PlayerAvatarView player, PlayerAvatarPresenter playerPresenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.LO) goto B21;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B24;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B25;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiPlayerInfo.UpdatePosition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B52;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B52:
        UnresolvedCall();
        goto B53;

    B19:

    B53:
        CallIndirect(x9);
        Mysekai.MysekaiPlayerInfo.Setup(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B48;

    B23:
        UnresolvedCall();
        goto B48;

    B24:
        UnresolvedCall();
        goto B48;

    B25:
        UnresolvedCall();
        goto B48;

    B26:
        UnresolvedCall();
        goto B48;

    B27:
        UnresolvedCall();
        goto B48;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        TailCall(CP.LogUtility.LogException);

    B47:
        UnresolvedCall();
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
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

    public void Setup(PlayerAvatarPresenter player, PlayerInfoData data)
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
        if ((w0 & (1UL << 0)) == 0) goto B154;
        if (x0 == 0) goto B93;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B154:
        if (x21 == 0) goto B80;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        CP.TextUtility.StringToLong(/* … */);
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        WordingManager.Get(/* … */);
        goto B40;

    B38:
        if (x0 == 0) goto B94;
        _ = Avatar.AvatarInfoBase.NickName;

    B40:
        if (x24 == 0) goto B158;
        CallIndirect(x9);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B46;
        // cmp w11, w9
        if (ArmCondition.HS) goto B47;
        // cmp w11, w9
        if (ArmCondition.LO) goto B48;

    B45:
        // cmp x9, x8
        goto B49;

    B46:
        goto B49;

    B47:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B45;

    B48:

    B49:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x24 == 0) goto B82;
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B83;
        UnresolvedCall();
        if (x0 == 0) goto B158;
        // cmp w10, #0
        UnresolvedCall();
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B85;
        CallIndirect(x9);
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        CardMemorialUtility.CanShowSyncedMemorialEffect(/* … */);
        if (x25 == 0) goto B86;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x0 == 0) goto B87;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (x0 == 0) goto B95;
        UIPartsThumbnail.SetSize(/* … */);

    B62:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B88;
        CallIndirect(x9);
        if ((w23 & (1UL << 0)) == 0) goto B65;
        Mysekai.MysekaiPlayerInfo.SetupDefaultHonor(/* … */);
        goto B66;

    B65:
        Mysekai.MysekaiPlayerInfo.SetupHonor(/* … */);

    B66:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B71;
        if (x0 == 0) goto B96;
        _ = UnityEngine.RectTransform.sizeDelta;
        goto B73;

    B71:
        if (x0 == 0) goto B97;
        _ = UnityEngine.RectTransform.sizeDelta;

    B73:
        if (x20 == 0) goto B158;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        Mysekai.MysekaiMultiplayPlayerController.IsMutedUserId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();

    B77:
        if (x0 == 0) goto B92;
        // cmp w20, #0
        AtlasImage.set_SpriteName(/* … */);

    B157:
        return;

    B158:
        UnresolvedCall();
        goto B151;

    B80:
        UnresolvedCall();
        goto B151;

    B81:
        UnresolvedCall();
        goto B151;

    B82:
        UnresolvedCall();
        goto B151;

    B83:
        UnresolvedCall();
        goto B151;

    B84:
        UnresolvedCall();
        goto B151;

    B85:
        UnresolvedCall();
        goto B151;

    B86:
        UnresolvedCall();
        goto B151;

    B87:
        UnresolvedCall();
        goto B151;

    B88:
        UnresolvedCall();
        goto B151;

    B89:
        UnresolvedCall();
        goto B151;

    B90:
        UnresolvedCall();
        goto B151;

    B91:
        UnresolvedCall();
        goto B151;

    B92:
        UnresolvedCall();
        goto B151;

    B93:
        UnresolvedCall();
        goto B151;

    B94:
        UnresolvedCall();
        goto B151;

    B95:
        UnresolvedCall();
        goto B151;

    B96:
        UnresolvedCall();
        goto B151;

    B97:
        UnresolvedCall();
        goto B151;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;
        goto B145;

    B145:
        // cmp w1, #1
        if (ArmCondition.NE) goto B152;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B150;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B149;
        UnresolvedCall();

    B149:
        CP.LogUtility.LogException(/* … */);
        goto B157;

    B150:
        UnresolvedCall();
        UnresolvedCall();

    B151:
        UnresolvedCall();

    B152:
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
        TailCall(Sekai.Mysekai.MysekaiPlayerInfo.UpdatePosition);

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
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B11:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        Mysekai.MysekaiPlayerInfo.LobbyToUIPosition(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B18:
        UnresolvedCall();
    }

    public Action<long> get_OnUpdateBlockList()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public void set_OnUpdateBlockList(Action<long> value)
    {
        TailCall(Unresolved);
    }

}
