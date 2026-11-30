// Sekai.Core.Guesture.PinchGesture
namespace Sekai.Core.Guesture;

class PinchGesture
{
    public PinchGesture(PointerHandler pointerHandler)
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
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void Bind()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B8;

    B6:

    B7:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B11;

    B8:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B7;
        goto B19;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B17;

    B15:

    B16:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B20;

    B17:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 != 0) goto B16;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        goto B26;

    B24:

    B25:
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B29;

    B26:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 != 0) goto B25;
        UnresolvedCall();

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void OnBeginDragArea(PointerEventData data)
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
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #2
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B21;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        goto B17;

    B21:
        UnresolvedCall();
    }

    private void OnDragArea(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #2
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.NE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B18;
        if (w8 == 0) goto B19;

    B14:
        if (x8 == 0) goto B16;
        CallIndirect(x9);

    B16:

    B17:
        return;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B19:
        UnresolvedCall();
        goto B14;

    B20:
        UnresolvedCall();
    }

    private void OnEndDragArea(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SetEvent(Action<float> onPinchScale)
    {
        TailCall(Unresolved);
    }

    public override void Unbind()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B8;

    B6:

    B7:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B11;

    B8:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B7;
        goto B28;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B17;

    B15:

    B16:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B20;

    B17:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 != 0) goto B16;
        goto B28;

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        goto B26;

    B24:

    B25:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B29;

    B26:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 != 0) goto B25;

    B28:
        UnresolvedCall();

    B29:
        TailCall(Unresolved);

    B30:
        UnresolvedCall();
    }

}
