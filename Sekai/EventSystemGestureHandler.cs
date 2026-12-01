// Sekai.EventSystemGestureHandler
namespace Sekai;

class EventSystemGestureHandler
{
    public EventSystemGestureHandler()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        UnresolvedCall();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        UnresolvedCall();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x19 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B19;

    B13:
        return;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B8;

    B7:
        UnityEngine.Events.UnityEvent.Invoke(/* … */);

    B8:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B10:
        // cmp w8, #1
        if (ArmCondition.GT) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B13;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 != 0) goto B7;
        goto B8;

    B16:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        UnresolvedCall();
    }

    public EventSystemGestureHandler.GestureEvent get_OnBeginDragEvent()
    {
        return Result();
    }

    public EventSystemGestureHandler.GestureEvent get_OnClickDetailEvent()
    {
        return Result();
    }

    public UnityEvent get_OnClickEvent()
    {
        return Result();
    }

    public EventSystemGestureHandler.GestureEvent get_OnDragEvent()
    {
        return Result();
    }

    public EventSystemGestureHandler.GestureEvent get_OnEndDragEvent()
    {
        return Result();
    }

    public EventSystemGestureHandler.GestureEvent get_OnPointerDownEvent()
    {
        return Result();
    }

    public EventSystemGestureHandler.GestureEvent get_OnPointerUpEvent()
    {
        return Result();
    }

    public float get_PressTime()
    {
        return Result();
    }

}
