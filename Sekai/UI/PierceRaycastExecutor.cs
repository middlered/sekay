// Sekai.UI.PierceRaycastExecutor
namespace Sekai.UI;

class PierceRaycastExecutor
{
    public PierceRaycastExecutor(GameObject executor)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public GameObject Execute<T>(PointerEventData pointerData, ExecuteEvents.EventFunction<T> functor)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UI.PierceRaycastExecutor.<>c__DisplayClass4_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B18;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B11:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 == 0) goto B21;
        UnityEngine.EventSystems.EventSystem.RaycastAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.EventSystems.ExecuteEvents.Execute<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B21:
        UnresolvedCall();
    }

    private bool RaycastResultPredicate<T>(RaycastResult raycastResult, GameObject executor, PointerEventData pointerData)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UI.PierceRaycastExecutor.<>c__DisplayClass5_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B14:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B16:
        return Result();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.EventSystems.ExecuteEvents.CanHandleEvent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B28;
        System.Object.GetType(/* … */);
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Object.GetType(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Type.op_Inequality(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B28:
        UnresolvedCall();
    }

    public void SetIgnores(GameObject[] ignores)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
