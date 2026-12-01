// Sekai.ColorFader.AreaSpriteRendererMultiplicationColor
namespace Sekai;

class ColorFader.AreaSpriteRendererMultiplicationColor
{
    public AreaSpriteRendererMultiplicationColor()
    {
        TailCall(System.Object..ctor);
    }

    private void CollectTargets(Transform targetTrans)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B15:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        goto B13;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B8:
        if (x0 == 0) goto B14;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B10:
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B13;

    B12:
        UnityEngine.Transform.GetChild(/* … */);
        ColorFader.AreaSpriteRendererMultiplicationColor.CollectTargets(/* … */);
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.LT) goto B12;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Init(GameObject targetObj, bool containChildren)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.ColorFader.AreaSpriteRendererMultiplicationColor.CollectTargets);

    B4:
        UnresolvedCall();
    }

    public Color get_TargetColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_TargetColor(Color value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        AreaSpriteRenderer.set_MultiplicationColor(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

}
