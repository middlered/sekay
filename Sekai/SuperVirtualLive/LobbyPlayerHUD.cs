// Sekai.SuperVirtualLive.LobbyPlayerHUD
namespace Sekai.SuperVirtualLive;

class LobbyPlayerHUD
{
    public LobbyPlayerHUD()
    {
        TailCall(Sekai.Multiplay.VirtualLiveLobbyHUD..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        if (x20 != 0) goto B6;
        goto B20;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        if (x20 == 0) goto B20;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B20:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B22;
        TailCall(UnityEngine.Object.Destroy);

    B22:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B15:
        UnresolvedCall();
    }

    public void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.remove_OnUpdateFriend);

    B4:
        UnresolvedCall();
    }

    public void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.add_OnUpdateFriend);

    B4:
        UnresolvedCall();
    }

    public void Setup(string userId, string nickName, Transform followTarget, bool isMine, Camera lobbyCamera, Camera uiCamera, Func<bool> followTargetIsVisible, Func<float> targetHudScale)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerHUD.Destroy);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Multiplay.VirtualLiveLobbyHUD.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x22 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        Multiplay.VirtualLiveLobbyHUD.LobbyToUIPosition(/* … */);
        if (x22 == 0) goto B18;
        UnityEngine.Transform.set_position(/* … */);
        SuperVirtualLive.LobbyPlayerHUD.UpdatePlayerNameText(/* … */);
        SuperVirtualLive.LobbyPlayerHUD.UpdateColor(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B18;
        SuperVirtualLive.LobbyRoomBase.SendToActionPeer(/* … */);

    B16:
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
    }

    public void SetupBusy(PlayerPropertyConst.LobbyStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        VirtualLiveUtility.GetPlayerHUDIconStatus(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B12;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void UpdateColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        TMPro.TMP_Text.set_fontMaterial(/* … */);

    B8:
        return;

    B9:
        System.Int64.TryParse(/* … */);
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x10 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        TMPro.TMP_Text.set_fontMaterial(/* … */);
        goto B8;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        TMPro.TMP_Text.set_fontMaterial(/* … */);
        goto B8;

    B21:
        UnresolvedCall();
        goto B46;

    B22:
        UnresolvedCall();
        goto B46;

    B23:
        UnresolvedCall();
        goto B46;

    B24:
        UnresolvedCall();
        goto B46;

    B25:
        UnresolvedCall();
        goto B46;

    B26:
        UnresolvedCall();
        goto B46;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogException(/* … */);
        return;

    B45:
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateHud()
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();

    B38:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerHUD.Destroy);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        if (x8 != 0) goto B39;
        goto B12;

    B10:
        if (x8 == 0) goto B12;

    B39:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s8, s0
        if (x0 != 0) goto B17;
        goto B37;

    B16:
        if (x0 == 0) goto B37;

    B17:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (w20 == 0) goto B23;
        // cmp w9, #8
        if (ArmCondition.HS) goto B42;
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B23:
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);

    B25:
        return;

    B42:
        // cmp w8, #9

    B43:
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.position;
        Multiplay.VirtualLiveLobbyHUD.LobbyToUIPosition(/* … */);
        if (x20 == 0) goto B37;
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x20 == 0) goto B37;
        UnityEngine.Transform.set_localScale(/* … */);
        // cmp w8, #0xb
        if (ArmCondition.HI) goto B25;
        // tst w8, w9
        if (ArmCondition.EQ) goto B25;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.position;
        Multiplay.VirtualLiveLobbyHUD.LobbyToUIPosition(/* … */);
        if (x20 == 0) goto B37;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B37:
        UnresolvedCall();
    }

    public void UpdatePlayerNameText(string nickName)
    {
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B7:
        UnresolvedCall();
    }

    private Transform get_Transform()
    {
        return Result();
    }

    private void set_Transform(Transform value)
    {
        TailCall(Unresolved);
    }

}
