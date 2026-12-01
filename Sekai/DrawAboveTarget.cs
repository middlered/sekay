// Sekai.DrawAboveTarget
namespace Sekai;

class DrawAboveTarget
{
    public DrawAboveTarget()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.offsetMin;
        _ = UnityEngine.RectTransform.offsetMax;
        return;

    B8:
        UnresolvedCall();
    }

    private void FixedUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B13;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B3;

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        // cmp x9, x8
        if (ArmCondition.NE) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.parent;
        if (x20 == 0) goto B11;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private Transform get_TargetTransform()
    {
        return Result();
    }

    private void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

}
