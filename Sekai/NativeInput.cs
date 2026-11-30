// Sekai.NativeInput
namespace Sekai;

class NativeInput
{
    static NativeInput()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (w9 == 0) goto B6;
        TailCall(UnityEngine.Touch.set_fingerId);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public static void Disable()
    {
        TailCall(UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Disable);
    }

    public static void Enable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable(/* … */);
        UnityEngine.Input.ResetInputAxes(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.InputSystem.InputSystem.devices;
        UnityEngine.InputSystem.Utilities.ReadOnlyArray<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.InputSystem.InputSystem.ResetDevice(/* … */);

    B6:
        UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B9:
        UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B10:
        return;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ReadOnlyArray<Touch> get_ActiveTouches()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.InputSystem.EnhancedTouch.Touch.get_activeTouches);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.InputSystem.EnhancedTouch.Touch.get_activeTouches);
    }

    public static ReadOnlyArray<Finger> get_Fingers()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.InputSystem.EnhancedTouch.Touch.get_fingers);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.InputSystem.EnhancedTouch.Touch.get_fingers);
    }

    public static Touch[] get_Touches()
    {
        TailCall(UnityEngine.Input.get_touches);
    }

}
