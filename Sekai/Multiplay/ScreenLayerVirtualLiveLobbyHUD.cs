// Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD
namespace Sekai.Multiplay;

class ScreenLayerVirtualLiveLobbyHUD
{
    public ScreenLayerVirtualLiveLobbyHUD()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void HidePlayerInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B22:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B24;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B24:
        if (x0 == 0) goto B26;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B26:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Initialize(VirtualLiveLobbyCamera lobbyCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        ScreenManager.GetUICamera(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnExitScene()
    {
        return;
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

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public VirtualLiveLobbyIconView SetupIconView(VirtualLiveLobbyIcon icon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.Enum.ToString(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        Multiplay.VirtualLiveLobbyIconView.CreateIcon(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public LobbyPlayerHUD SetupPlayerName(PlayerView player)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B19;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B9:
        if (x8 == 0) goto B20;
        if (x23 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();

    B42:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B46;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        WordingManager.Get(/* … */);
        goto B47;

    B46:

    B47:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B20;
        SuperVirtualLive.LobbyPlayerHUD.Setup(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.LobbyPlayerHUD.SetupBusy(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public VirtualLiveLobbyChatBalloon ShowChatBalloon(PlayerView player, string message)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B37;

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B39;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B6:
        if (x21 == 0) goto B35;
        if (x8 == 0) goto B35;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B39:
        goto B34;

    B9:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;
        goto B22;

    B17:
        goto B22;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B19:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;
        goto B30;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B26:
        if (x8 == 0) goto B35;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B30:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x22 == 0) goto B35;
        Multiplay.VirtualLiveLobbyChatBalloon.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    public VirtualLiveLobbyPlayerInfo ShowPlayerInfo(PlayerView player)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B37:
        if (w9 == 0) goto B40;

    B38:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;
        goto B30;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B37;

    B9:
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B38;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x0 == 0) goto B34;
        CP.Realtime.Room.GetPlayer(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        SuperVirtualLive.RoomBase.GetPlayerInfo(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (w8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B27:
        if (w8 == 0) goto B33;

    B28:
        if (x22 == 0) goto B34;

    B51:
        Multiplay.VirtualLiveLobbyPlayerInfo.Open(/* … */);

    B30:
        return Result();

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B33:
        UnresolvedCall();
        if (x22 != 0) goto B51;

    B34:
        UnresolvedCall();
    }

    public VirtualLiveLobbyStamp ShowStamp(PlayerView player, int stampId)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B32;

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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B6:
        if (x21 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        goto B20;

    B15:
        goto B20;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B17:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B24;
        goto B28;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B24:
        if (x8 == 0) goto B33;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B28:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x22 == 0) goto B33;
        Multiplay.VirtualLiveLobbyStamp.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

    public bool get_IsShowPlayerInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B9:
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
