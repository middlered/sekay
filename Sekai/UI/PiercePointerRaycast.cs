// Sekai.UI.PiercePointerRaycast
namespace Sekai.UI;

class PiercePointerRaycast
{
    public PiercePointerRaycast()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnPointerClick(PointerEventData pointerData)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x21 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (x0 != 0) goto B13;
        goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B13;

    B12:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B13:
        UI.PierceRaycastExecutor.Execute<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B15;
        TailJumpIndirect(x2);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData pointerData)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x21 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (x0 != 0) goto B13;
        goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B13;

    B12:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B13:
        TailCall(Sekai.UI.PierceRaycastExecutor.Execute<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public void OnPointerEnter(PointerEventData pointerData)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x21 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (x0 != 0) goto B13;
        goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B13;

    B12:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B13:
        TailCall(Sekai.UI.PierceRaycastExecutor.Execute<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public void OnPointerExit(PointerEventData pointerData)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x21 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (x0 != 0) goto B13;
        goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B13;

    B12:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B13:
        TailCall(Sekai.UI.PierceRaycastExecutor.Execute<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData pointerData)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x21 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (x0 != 0) goto B13;
        goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B13;

    B12:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B13:
        TailCall(Sekai.UI.PierceRaycastExecutor.Execute<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

}
