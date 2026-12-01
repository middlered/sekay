// Sekai.UI.PierceDragRaycast
namespace Sekai.UI;

class PierceDragRaycast
{
    public PierceDragRaycast()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnBeginDrag(PointerEventData pointerData)
    {
        // Generated implementations: 1, 256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B14:
        if (w8 == 0) goto B15;

    B8:
        TailCall(UnityEngine.EventSystems.ExecuteEvents.Execute<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;
    }

    public void OnDrag(PointerEventData pointerData)
    {
        // Generated implementations: 1, 256 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x21 == 0) goto B8;

    B12:
        if (w8 == 0) goto B13;

    B5:
        TailCall(UnityEngine.EventSystems.ExecuteEvents.Execute<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        goto B5;
    }

    public void OnEndDrag(PointerEventData pointerData)
    {
        // Generated implementations: 1, 256 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x21 == 0) goto B9;

    B14:
        if (w8 == 0) goto B15;

    B5:
        UnityEngine.EventSystems.ExecuteEvents.Execute<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.ExecuteEvents.EventFunction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        goto B5;

    B13:
        return;
    }

    public void OnInitializePotentialDrag(PointerEventData pointerData)
    {
        // Generated implementations: 1, 256 bytes total.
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
        UI.PierceRaycastExecutor.Execute<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

}
