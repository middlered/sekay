// Sekai.Mysekai.GestureLayer
namespace Sekai.Mysekai;

class GestureLayer
{
    public GestureLayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void BeginGesture(GestureType gesture)
    {
        if (w1 == 0) goto B8;
        // cmp w8, w1
        if (ArmCondition.NE) goto B3;

    B8:
        return;

    B3:
        if (w8 == 0) goto B10;
        Mysekai.GestureLayer.OnGestureCancel(/* … */);

    B10:
        TailCall(Sekai.Mysekai.GestureLayer.OnGestureBegan);
    }

    private void CanselGesture()
    {
        if (w8 == 0) goto B5;
        Mysekai.GestureLayer.OnGestureCancel(/* … */);

    B5:
        return;
    }

    private void ClearGestureParams()
    {
        return;
    }

    private void ClearTracking()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private GestureEventData CreateGestureData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        UnresolvedCall();
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B5;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;

    B5:
        if (x0 == 0) goto B35;
        // cmp w8, #2
        if (ArmCondition.NE) goto B21;
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B35;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B40;
        // cmp w8, #0x40
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w9 == 0) goto B50;

    B38:
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B11:
        if (w8 == 0) goto B52;

    B39:
        goto B21;

    B40:

    B21:
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        // cmp w8, #0x40
        if (ArmCondition.NE) goto B34;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w9 == 0) goto B46;

    B43:
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B44:
        if (w8 == 0) goto B48;

    B33:

    B34:
        return Result();

    B45:
        UnresolvedCall();
        if (w9 != 0) goto B43;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B48:
        UnresolvedCall();
        goto B33;

    B49:
        UnresolvedCall();
        if (w9 != 0) goto B38;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B52:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
    }

    private GestureType DetectLongTouchGesture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B37:

    B38:
        if (w8 == 0) goto B17;

    B5:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B22;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        goto B37;

    B17:
        UnresolvedCall();
        goto B5;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (x0 == 0) goto B30;
        // cmp w8, #0
        // ccmp w8, #2, #0, ne
        if (ArmCondition.LT) goto B23;

    B21:
        goto B28;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B28;

    B23:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B30;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B26;
        _ = UnityEngine.Time.deltaTime;

    B26:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        // fcmp s0, s1

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GestureType DetectMotionGesture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B53;
        // cmp w8, #2
        if (ArmCondition.NE) goto B40;
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B53;
        if (x20 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B60;
        goto B22;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B65;
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B50;

    B65:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 == 0) goto B67;
        goto B35;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B39;
        goto B47;

    B39:
        if (x0 == 0) goto B53;

    B40:
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B46;
        goto B47;

    B46:

    B47:
        return Result();

    B50:
        goto B47;

    B53:
        UnresolvedCall();
    }

    private GestureType DetectTapGesture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B41:

    B42:
        if (w8 == 0) goto B16;

    B4:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B29;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        goto B41;

    B16:
        UnresolvedCall();
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B48;
        // cmp w8, #0x80
        if (ArmCondition.EQ) goto B48;
        if (x8 == 0) goto B33;
        // cmp w9, #0
        // ccmp w9, #1, #0, ne
        if (ArmCondition.GT) goto B30;
        if (x8 == 0) goto B33;
        // cmp w10, w9
        if (ArmCondition.HS) goto B34;
        if (x9 == 0) goto B33;
        // cmp w10, w11
        if (ArmCondition.HS) goto B34;
        // cmp w8, w0
        if (ArmCondition.NE) goto B48;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.PL) goto B48;
        goto B48;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:

    B48:
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void EnableGesture(bool enable)
    {
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    private void EndGesture()
    {
        if (w8 == 0) goto B5;
        Mysekai.GestureLayer.OnGestureEnd(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;

    B5:
        return;
    }

    private TouchData GetTrackingTouchData(int id)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void MoveGesture()
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.Mysekai.GestureLayer.OnGestureMoved);

    B2:
        return;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B5;
        if (x20 == 0) goto B12;
        Mysekai.GestureLayer.GetTrackingTouchData(/* … */);
        if (x0 == 0) goto B6;

    B5:
        return;

    B6:
        if (w8 == 0) goto B13;
        Mysekai.GestureLayer.OnGestureCancel(/* … */);

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData eventData)
    {
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B11;
        if (x20 == 0) goto B12;
        Mysekai.GestureLayer.GetTrackingTouchData(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.GestureLayer.DetectMotionGesture(/* … */);
        if (w0 == 0) goto B9;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B8;
        if (w8 == 0) goto B7;
        Mysekai.GestureLayer.OnGestureCancel(/* … */);

    B7:
        Mysekai.GestureLayer.OnGestureBegan(/* … */);

    B8:

    B9:
        if (w8 == 0) goto B11;
        TailCall(Sekai.Mysekai.GestureLayer.OnGestureMoved);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        TailCall(Sekai.Mysekai.GestureLayer.OnPointerUpInternal);
    }

    private void OnGestureBegan()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        Mysekai.GestureLayer.CreateGestureData(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #0x10
        if (ArmCondition.LE) goto B8;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #0x80
        if (ArmCondition.EQ) goto B11;

    B7:
        return;

    B8:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B7;

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        goto B18;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void OnGestureCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        Mysekai.GestureLayer.CreateGestureData(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B12;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        goto B10;

    B7:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.EventDispatcher.Publish(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnGestureEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        Mysekai.GestureLayer.CreateGestureData(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #0x10
        if (ArmCondition.LE) goto B23;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #0x80
        if (ArmCondition.EQ) goto B10;

    B7:
        return;

    B23:
        // cmp w8, #3
        if (ArmCondition.GT) goto B26;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B26:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B7;

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;
        goto B17;

    B14:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void OnGestureMoved()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        Mysekai.GestureLayer.CreateGestureData(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B9;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.EventDispatcher.Publish(/* … */);

    B9:
        return;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B12:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B22;
        if (x20 == 0) goto B23;
        Mysekai.GestureLayer.GetTrackingTouchData(/* … */);
        if (x0 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B24;
        System.Array.Clear(/* … */);
        goto B24;

    B11:

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B23;
        UnresolvedCall();
        Mysekai.GestureLayer.DetectTapGesture(/* … */);
        if (w0 == 0) goto B20;
        // cmp w8, w0
        if (ArmCondition.EQ) goto B22;
        if (w8 == 0) goto B19;
        Mysekai.GestureLayer.OnGestureCancel(/* … */);

    B19:
        TailCall(Sekai.Mysekai.GestureLayer.OnGestureBegan);

    B20:
        if (w8 == 0) goto B22;
        Mysekai.GestureLayer.OnGestureCancel(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.Mysekai.GestureLayer.OnPointerUpInternal);

    B5:
        UnresolvedCall();
    }

    private void OnPointerUpInternal(PointerEventData eventData, bool dragging)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) != 0) goto B9;
        if (x21 == 0) goto B10;
        Mysekai.GestureLayer.GetTrackingTouchData(/* … */);
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B7;
        Mysekai.GestureLayer.OnGestureEnd(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;

    B7:
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Capacity(/* … */);
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.width;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.height;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void Update()
    {
        Mysekai.GestureLayer.DetectLongTouchGesture(/* … */);
        if (w0 == 0) goto B2;
        // cmp w8, w0
        if (ArmCondition.NE) goto B3;

    B2:
        return;

    B3:
        if (w8 == 0) goto B5;
        Mysekai.GestureLayer.OnGestureCancel(/* … */);

    B5:
        TailCall(Sekai.Mysekai.GestureLayer.OnGestureBegan);
    }

    public float get_ConsecutiveTapThreshold()
    {
        return Result();
    }

    public float get_LongTouchThreshold()
    {
        return Result();
    }

    public void set_ConsecutiveTapThreshold(float value)
    {
        return;
    }

}
