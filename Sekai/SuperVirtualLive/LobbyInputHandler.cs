// Sekai.SuperVirtualLive.LobbyInputHandler
namespace Sekai.SuperVirtualLive;

class LobbyInputHandler
{
    public LobbyInputHandler()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CleanUpListener()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventSystemGestureListener.CleanUpGestureHandler);

    B5:
        UnresolvedCall();
    }

    public void Initialize(VirtualLiveLobbyCamera camera, FixedFloatingJoystick joyStick)
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        UnresolvedCall();
        if (w8 == 0) goto B26;

    B23:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;
        goto B20;

    B25:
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
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    private void OnDrag(PointerGestureData gesture)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        return;

    B3:
        UnresolvedCall();
    }

    private void OnDragGround(PointerEventData eventData)
    {
        return;
    }

    private void OnEndDrag(PointerGestureData gesture)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        return;

    B3:
        UnresolvedCall();
    }

    private void OnPinchScale(PointerGestureData gesture)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B6;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnPointerDownGround(PointerEventData eventData)
    {
        if (x0 == 0) goto B9;
        _ = Multiplay.ScreenLayerVirtualLiveLobbyHUD.IsShowPlayerInfo;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B9;
        Multiplay.ScreenLayerVirtualLiveLobbyHUD.HidePlayerInfo(/* … */);

    B4:
        if (x0 == 0) goto B9;
        _ = EventSystemGestureListener.TouchCount;
        // cmp w0, #1
        if (ArmCondition.NE) goto B12;
        if (x20 == 0) goto B9;

    B12:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnPointerUpGround(PointerEventData eventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (x9 == 0) goto B12;
        CallIndirect(x10);

    B12:

    B13:
        return;
    }

    private void OnTapPlayer(PlayerView player)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD.ShowPlayerInfo);

    B5:
        UnresolvedCall();
    }

    public void RegisterHandler(EventSystemGestureHandler handler)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventSystemGestureListener.AddGestureHandler);

    B5:
        UnresolvedCall();
    }

    public void RegisterPlayerHandler(PlayerView player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        EventSystemGestureListener.AddGestureHandler(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void TapGround(Vector3 tapPosition)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void UnRegisterHandler(EventSystemGestureHandler handler)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventSystemGestureListener.RemoveGestureHandler);

    B5:
        UnresolvedCall();
    }

    public void UnregisterPlayerHandler(PlayerView player)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        EventSystemGestureListener.RemoveGestureHandler(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    public bool get_Enabled()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public Action<Vector3> get_OnTapGround()
    {
        return Result();
    }

    public void set_Enabled(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x20 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void set_OnTapGround(Action<Vector3> value)
    {
        TailCall(Unresolved);
    }

}
