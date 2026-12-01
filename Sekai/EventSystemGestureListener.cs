// Sekai.EventSystemGestureListener
namespace Sekai;

class EventSystemGestureListener
{
    public EventSystemGestureListener()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddGestureHandler(EventSystemGestureHandler handler)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B8:
        if (x0 == 0) goto B10;
        UnresolvedCall();
        EventSystemGestureListener.RegisterCallBack(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PointerGestureData>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        _ = UnityEngine.Screen.height;
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        EventSystemGestureListener.RegisterCallBack(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CleanUpGestureHandler()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B1:
        if (w8 == 0) goto B6;

    B2:
        if (x26 == 0) goto B7;

    B3:
        if (x25 != 0) goto B10;
        goto B15;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x26 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B15;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B14;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B1;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void ClearGestureHandler()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        EventSystemGestureListener.RemoveCallBack(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x19 == 0) goto B21;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PointerGestureData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.EventSystemGestureListener.Initialize);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B9;

    B7:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData eventData)
    {
        TailCall(Sekai.EventSystemGestureListener.UpdatePointerInfo);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.HI) goto B10;
        if (x1 == 0) goto B13;
        if (x0 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);

    B10:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        TailCall(Sekai.EventSystemGestureListener.UpdatePointerInfo);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B7:
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.GT) goto B11;
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void RegisterCallBack(EventSystemGestureHandler handler)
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
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B9:
        UnresolvedCall();
    }

    private void RemoveCallBack(EventSystemGestureHandler handler)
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
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener);

    B9:
        UnresolvedCall();
    }

    public void RemoveGestureHandler(EventSystemGestureHandler handler)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B8:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        EventSystemGestureListener.RemoveCallBack(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SetOnPinchScaleEnd(Action onPinchScaleEnd)
    {
        TailCall(Unresolved);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B56;
        if (x9 == 0) goto B56;
        // cmp w9, #2
        if (x8 == 0) goto B56;

    B6:
        // cmp x20, x9
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x22 == 0) goto B56;
        // cmp x20, x9
        if (ArmCondition.HS) goto B54;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x22 == 0) goto B56;
        // cmp x20, x9
        if (ArmCondition.HS) goto B54;
        if (x8 != 0) goto B6;

    B56:
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B56;
        // cmp w9, #1
        if (ArmCondition.LT) goto B27;
        if (ArmCondition.NE) goto B28;
        if (x8 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B59;
        if (w8 == 0) goto B38;

    B25:
        if (x0 != 0) goto B39;
        goto B56;

    B27:
        goto B64;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x1 == 0) goto B56;
        // cmp w8, #2
        if (ArmCondition.LT) goto B34;
        goto B35;

    B34:

    B35:
        if (x0 == 0) goto B64;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);
        goto B64;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B38:
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B39:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B64;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);

    B64:
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        if (x0 == 0) goto B51;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);

    B51:
        return;

    B54:
        UnresolvedCall();
    }

    private void UpdateDragGestureData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;

    B4:
        // cmp x20, x9
        if (ArmCondition.GE) goto B16;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x22 == 0) goto B15;
        // cmp x20, x9
        if (ArmCondition.HS) goto B17;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x22 == 0) goto B15;
        // cmp x20, x9
        if (ArmCondition.HS) goto B17;
        if (x8 != 0) goto B4;

    B15:
        UnresolvedCall();

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void UpdatePointerInfo(PointerEventData eventData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.GT) goto B6;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    public float get_FlickThresholdTime()
    {
        return Result();
    }

    public EventSystemGestureListener.GestureEvent get_OnDragEndEvent()
    {
        return Result();
    }

    public EventSystemGestureListener.GestureEvent get_OnFlick()
    {
        return Result();
    }

    public EventSystemGestureListener.GestureEvent get_OnPinchScale()
    {
        return Result();
    }

    public EventSystemGestureListener.GestureEvent get_OnSingleDrag()
    {
        return Result();
    }

    public int get_TouchCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public void set_FlickThresholdTime(float value)
    {
        return;
    }

}
