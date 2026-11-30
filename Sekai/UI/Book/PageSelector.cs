// Sekai.UI.Book.PageSelector
namespace Sekai.UI.Book;

class PageSelector
{
    public PageSelector()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Start()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B7;

    B4:
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B16;

    B7:
        // cmp x10, x9
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B9:
        if (x21 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B14;

    B12:
        // cmp x9, x8
        goto B15;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B14:

    B15:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);

    B16:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B35;
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.localToWorldMatrix;
        _ = UnityEngine.Matrix4x4.inverse;
        if (x22 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.localToWorldMatrix;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = UI.Book.BookView.Resolution;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.EventTrigger.Entry>(/* … */);
        if (x22 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B35;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x23 == 0) goto B35;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B20;

    B34:
        return;

    B35:
        UnresolvedCall();
    }

}
